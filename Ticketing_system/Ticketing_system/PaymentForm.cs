using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Ticketing.BLL;
using Ticketing.Entities;

namespace Ticketing_system
{
    public partial class PaymentForm : Form
    {
        private int _showtimeId;
        private List<int> _seatIds;
        private Showtime _showtime;
        private List<string> _seatLabels = new List<string>();
        private bool _completed;

        public PaymentForm()
        {
            InitializeComponent();
            btnPayConfirm.Click += btnPayConfirm_Click;
            btnDownloadPdf.Click += (s, e) => DemoNotice();
            btnPrint.Click += (s, e) => DemoNotice();
            this.FormClosing += (s, e) => { if (_completed) this.DialogResult = DialogResult.OK; };
            HeaderNav.Wire(this, lblNavBrowse, lblNavMyBookings);
        }

        public PaymentForm(int showtimeId, List<int> seatIds) : this()
        {
            _showtimeId = showtimeId;
            _seatIds = seatIds;
            LoadSummary();
        }

        private void LoadSummary()
        {
            try
            {
                var booking = ServiceFactory.Bookings();
                _showtime = booking.GetShowtime(_showtimeId);

                var seats = booking.GetSeatsForShowtime(_showtimeId);
                _seatLabels = seats.Where(s => _seatIds.Contains(s.SeatId))
                                   .OrderBy(s => s.RowLabel).ThenBy(s => s.SeatNumber)
                                   .Select(s => s.Label).ToList();

                var quote = booking.Quote(_showtimeId, _seatIds);

                lblMovieName.Text = (_showtime.MovieTitle ?? "Movie").ToUpper();
                lblFormat1.Text = string.IsNullOrEmpty(_showtime.Format) ? "Standard" : _showtime.Format;
                lblDateValue.Text = _showtime.ShowDate.ToString("MMM d, yyyy") + " • " +
                                    DateTime.Today.Add(_showtime.ShowTime).ToString("h:mm tt");
                lblHallValue.Text = _showtime.HallName;
                lblSeatsValue.Text = string.Join(", ", _seatLabels);

                lblSubtotal.Text = Money(quote.Subtotal);
                lblTicketAmount.Text = Money(quote.Subtotal);
                lblBookingFeeAmount.Text = Money(quote.BookingFee);
                lblVatAmount.Text = Money(quote.Vat);
                lblTotalAmount.Text = Money(quote.Total);

                lblConfirmedBadge.Visible = false;
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load the payment summary. Please verify the database connection.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPayConfirm_Click(object sender, EventArgs e)
        {
            if (_completed)   // button now acts as "Close"
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
                return;
            }

            if (!AppSession.IsAuthenticated)
            {
                MessageBox.Show("Your session has expired. Please sign in again.", "Payment",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var card = new CardInfo
                {
                    CardholderName = txtCardholderName.Text,
                    CardNumber = txtCardNumber.Text,
                    Expiry = txtExpiryDate.Text,
                    Cvv = txtCvv.Text
                };

                var bookingResult = ServiceFactory.Bookings()
                    .CreateBooking(AppSession.CurrentUser.UserId, _showtimeId, _seatIds, card);

                ShowTicket(bookingResult);
                _completed = true;
                btnPayConfirm.Text = "CLOSE";

                MessageBox.Show("Booking confirmed!\nReference: " + bookingResult.BookingReference,
                    "Payment successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not complete the booking. Please try again.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowTicket(Booking b)
        {
            lblConfirmedBadge.Visible = true;
            lblTicketMovie.Text = (_showtime.MovieTitle ?? "Movie").ToUpper();
            lblTicketDateValue.Text = _showtime.ShowDate.ToString("MMM d, yyyy");
            lblTicketTimeValue.Text = DateTime.Today.Add(_showtime.ShowTime).ToString("h:mm tt");
            lblTicketCinemaValue.Text = "CINEPLEX";
            lblTicketHallValue.Text = _showtime.HallName;
            lblTicketSeatsValue.Text = string.Join(", ", _seatLabels);
            lblBookingId.Text = "BOOKING ID: " + b.BookingReference;
        }

        private void DemoNotice()
        {
            MessageBox.Show("Ticket export is not available in this demo build.", "CINEPLEX",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string Money(decimal d)
        {
            return "$" + d.ToString("#,##0.00");
        }
    }
}
