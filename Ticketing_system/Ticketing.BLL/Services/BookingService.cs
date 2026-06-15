using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using Ticketing.BLL.Interfaces;
using Ticketing.DAL.Interfaces;
using Ticketing.Entities;

namespace Ticketing.BLL.Services
{
    public class BookingService : IBookingService
    {
        private const decimal BookingFeePerSeat = 1.50m;
        private const decimal VatRate = 0.10m;

        private readonly IBookingRepository _bookings;
        private readonly IShowtimeRepository _showtimes;
        private readonly ICinemaHallRepository _halls;

        public BookingService(IBookingRepository bookings, IShowtimeRepository showtimes,
                              ICinemaHallRepository halls)
        {
            _bookings = bookings;
            _showtimes = showtimes;
            _halls = halls;
        }

        public Showtime GetShowtime(int showtimeId)
        {
            var st = _showtimes.GetById(showtimeId);
            if (st == null) throw new BusinessException("The selected showtime no longer exists.");
            return st;
        }

        public List<Showtime> GetShowtimes(int movieId)
        {
            return _showtimes.GetByMovie(movieId);
        }

        public List<Seat> GetSeatsForShowtime(int showtimeId)
        {
            var st = GetShowtime(showtimeId);
            return _halls.GetSeatsByHall(st.HallId);
        }

        public List<int> GetTakenSeatIds(int showtimeId)
        {
            return _bookings.GetBookedSeatIds(showtimeId);
        }

        public Payment Quote(int showtimeId, List<int> seatIds)
        {
            if (seatIds == null || seatIds.Count == 0)
                throw new BusinessException("Please select at least one seat.");

            var st = GetShowtime(showtimeId);
            var seats = _halls.GetSeatsByIds(seatIds);
            if (seats.Count != seatIds.Count)
                throw new BusinessException("One or more selected seats are invalid.");

            return BuildQuote(st, seats);
        }

        public Booking CreateBooking(int userId, int showtimeId, List<int> seatIds, CardInfo card)
        {
            if (userId <= 0)
                throw new BusinessException("You must be signed in to book.");
            if (seatIds == null || seatIds.Count == 0)
                throw new BusinessException("Please select at least one seat.");

            ValidateCard(card);

            var st = GetShowtime(showtimeId);
            if (ShowStart(st.ShowDate, st.ShowTime) <= DateTime.Now)
                throw new BusinessException("This showtime has already started and can no longer be booked.");

            var seats = _halls.GetSeatsByIds(seatIds);
            if (seats.Count != seatIds.Count)
                throw new BusinessException("One or more selected seats are invalid.");

            // Pre-check availability (the DB UNIQUE constraint is the real guarantee).
            var taken = new HashSet<int>(_bookings.GetBookedSeatIds(showtimeId));
            if (seatIds.Any(taken.Contains))
                throw new BusinessException("One or more selected seats were just taken. Please pick again.");

            var quote = BuildQuote(st, seats);

            string digits = DigitsOnly(card.CardNumber);
            var booking = new Booking
            {
                BookingReference = GenerateReference(),
                UserId = userId,
                ShowtimeId = showtimeId,
                Status = "Upcoming",
                TotalAmount = quote.Total
            };
            var payment = new Payment
            {
                CardholderName = card.CardholderName.Trim(),
                CardLast4 = digits.Substring(digits.Length - 4),
                Subtotal = quote.Subtotal,
                BookingFee = quote.BookingFee,
                Vat = quote.Vat,
                Total = quote.Total,
                PaymentStatus = "Paid"
            };

            try
            {
                booking.BookingId = _bookings.CreateBooking(booking, seatIds, payment);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // Unique-constraint violation — almost certainly the per-show seat guard.
                throw new BusinessException("One or more of those seats are no longer available.");
            }

            // Surface the breakdown to the caller for the ticket display.
            booking.MovieTitle = st.MovieTitle;
            booking.HallName = st.HallName;
            booking.ShowDate = st.ShowDate;
            booking.ShowTime = st.ShowTime;
            booking.Format = st.Format;
            booking.SeatLabels = seats.Select(s => s.Label).ToList();
            return booking;
        }

        public List<Booking> GetUserBookings(int userId)
        {
            var bookings = _bookings.GetByUser(userId);
            // A still-"Upcoming" booking whose show has already started is really "Watched".
            foreach (var b in bookings)
            {
                if (string.Equals(b.Status, "Upcoming", StringComparison.OrdinalIgnoreCase) &&
                    ShowStart(b.ShowDate, b.ShowTime) <= DateTime.Now)
                    b.Status = "Watched";
            }
            return bookings;
        }

        public void CancelBooking(int bookingId)
        {
            if (bookingId <= 0)
                throw new BusinessException("Invalid booking selected.");

            var booking = _bookings.GetById(bookingId);
            if (booking == null)
                throw new BusinessException("That booking could not be found.");
            if (string.Equals(booking.Status, "Cancelled", StringComparison.OrdinalIgnoreCase))
                throw new BusinessException("This booking has already been cancelled.");
            if (ShowStart(booking.ShowDate, booking.ShowTime) <= DateTime.Now)
                throw new BusinessException("This show has already taken place and can no longer be cancelled.");

            _bookings.Cancel(bookingId);
        }

        private static DateTime ShowStart(DateTime showDate, TimeSpan showTime)
        {
            return showDate.Date.Add(showTime);
        }

        private static Payment BuildQuote(Showtime st, List<Seat> seats)
        {
            decimal subtotal = seats.Sum(s =>
                string.Equals(s.SeatType, "VIP", StringComparison.OrdinalIgnoreCase)
                    ? st.VipPrice : st.BasePrice);
            decimal fee = BookingFeePerSeat * seats.Count;
            decimal vat = Math.Round((subtotal + fee) * VatRate, 2);
            return new Payment
            {
                Subtotal = subtotal,
                BookingFee = fee,
                Vat = vat,
                Total = subtotal + fee + vat
            };
        }

        private static void ValidateCard(CardInfo card)
        {
            if (card == null || string.IsNullOrWhiteSpace(card.CardholderName))
                throw new BusinessException("Cardholder name is required.");
            string digits = DigitsOnly(card.CardNumber);
            if (digits.Length < 13 || digits.Length > 19)
                throw new BusinessException("Please enter a valid card number.");
            string cvv = DigitsOnly(card.Cvv);
            if (cvv.Length < 3 || cvv.Length > 4)
                throw new BusinessException("Please enter a valid CVV.");
            ValidateExpiry(card.Expiry);
        }

        private static void ValidateExpiry(string expiry)
        {
            if (string.IsNullOrWhiteSpace(expiry))
                throw new BusinessException("Please enter the card expiry date.");

            var parts = expiry.Trim().Split('/');
            if (parts.Length != 2 ||
                !int.TryParse(parts[0].Trim(), out int month) ||
                !int.TryParse(parts[1].Trim(), out int year))
                throw new BusinessException("Card expiry must be in MM/YY format.");

            if (month < 1 || month > 12)
                throw new BusinessException("Card expiry month must be between 01 and 12.");

            if (year < 100) year += 2000;   // "27" -> 2027

            DateTime endOfExpiryMonth;
            try
            {
                // A card is valid through the last day of its printed expiry month.
                endOfExpiryMonth = new DateTime(year, month, 1).AddMonths(1).AddDays(-1);
            }
            catch (ArgumentOutOfRangeException)
            {
                throw new BusinessException("Please enter a valid card expiry date.");
            }

            if (endOfExpiryMonth < DateTime.Today)
                throw new BusinessException("This card has expired. Please use a valid card.");
        }

        private static string DigitsOnly(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            return new string(s.Where(char.IsDigit).ToArray());
        }

        private static string GenerateReference()
        {
            var rnd = new Random();
            return "CPX-" + DateTime.Now.ToString("HHmmss") + "-" + rnd.Next(100, 999);
        }
    }
}
