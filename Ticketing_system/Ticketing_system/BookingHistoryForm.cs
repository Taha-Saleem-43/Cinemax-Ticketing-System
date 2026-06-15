using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Ticketing.BLL;
using Ticketing.Entities;

namespace Ticketing_system
{
    public partial class BookingHistoryForm : Form
    {
        private const int PageSize = 3;

        private Panel[] _cards;
        private Label[] _titles;
        private Label[] _statuses;
        private Label[] _ids;
        private Label[] _cinemas;
        private Label[] _dates;
        private Label[] _prices;
        private Label[] _seats;
        private Button[] _cancelButtons;
        private readonly Booking[] _cardBookings = new Booking[3];

        private List<Booking> _allBookings = new List<Booking>();
        private int _page;

        public BookingHistoryForm()
        {
            InitializeComponent();

            _cards = new[] { panelBooking1, panelBooking2, panelBooking3 };
            _titles = new[] { lblBooking1Title, lblBooking2Title, lblBooking3Title };
            _statuses = new[] { lblBooking1Status, lblBooking2Status, lblBooking3Status };
            _ids = new[] { lblBooking1Id, lblBooking2Id, lblBooking3Id };
            _cinemas = new[] { lblBooking1Cinema, lblBooking2Cinema, lblBooking3Cinema };
            _dates = new[] { lblBooking1Date, lblBooking2Date, lblBooking3Date };
            _prices = new[] { lblBooking1Price, lblBooking2Price, lblBooking3Price };
            _seats = new[] { lblBooking1Seats, lblBooking2Seats, lblBooking3Seats };
            _cancelButtons = new[] { btnBooking1Cancel, btnBooking2Refund, btnBooking3Cancel };

            for (int i = 0; i < _cancelButtons.Length; i++)
            {
                int idx = i;
                _cancelButtons[i].Click += (s, e) => CancelBooking(idx);
            }

            btnPrevPage.Click += (s, e) => { _page--; RenderPage(); };
            btnNextPage.Click += (s, e) => { _page++; RenderPage(); };

            // My Bookings is the current page, so only Browse needs a handler.
            HeaderNav.Wire(this, lblNavBrowse, null);

            this.Load += (s, e) => LoadBookings(true);
        }

        private void LoadBookings(bool announceEmpty = false)
        {
            if (!AppSession.IsAuthenticated) return;
            try
            {
                _allBookings = ServiceFactory.Bookings().GetUserBookings(AppSession.CurrentUser.UserId)
                               ?? new List<Booking>();

                RenderPage();

                if (announceEmpty && _allBookings.Count == 0)
                    MessageBox.Show("You have no bookings yet.", "My Bookings",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load your bookings. Please verify the database connection.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenderPage()
        {
            int totalPages = Math.Max(1, (int)Math.Ceiling(_allBookings.Count / (double)PageSize));
            if (_page < 0) _page = 0;
            if (_page > totalPages - 1) _page = totalPages - 1;

            int start = _page * PageSize;
            for (int i = 0; i < _cards.Length; i++)
            {
                int srcIdx = start + i;
                if (srcIdx < _allBookings.Count)
                {
                    var b = _allBookings[srcIdx];
                    _cardBookings[i] = b;
                    _titles[i].Text = b.MovieTitle;
                    _statuses[i].Text = b.Status.ToUpper();
                    _statuses[i].ForeColor = StatusColor(b.Status);
                    _ids[i].Text = "ID: " + b.BookingReference;
                    _cinemas[i].Text = b.HallName;
                    _dates[i].Text = b.ShowDate.ToString("MMM d, yyyy") + Environment.NewLine +
                                     DateTime.Today.Add(b.ShowTime).ToString("h:mm tt");
                    _prices[i].Text = "$" + b.TotalAmount.ToString("#,##0.00");
                    _seats[i].Text = b.SeatLabelsText;
                    _cards[i].Visible = true;
                    // Only an upcoming booking can be cancelled (not Watched/Cancelled).
                    _cancelButtons[i].Enabled =
                        string.Equals(b.Status, "Upcoming", StringComparison.OrdinalIgnoreCase);
                }
                else
                {
                    _cardBookings[i] = null;
                    _cards[i].Visible = false;
                }
            }

            bool hasBookings = _allBookings.Count > 0;
            lblPageInfo.Visible = btnPrevPage.Visible = btnNextPage.Visible = hasBookings;
            lblPageInfo.Text = "Page " + (_page + 1) + " of " + totalPages;
            btnPrevPage.Enabled = _page > 0;
            btnNextPage.Enabled = _page < totalPages - 1;
        }

        private void CancelBooking(int idx)
        {
            var b = _cardBookings[idx];
            if (b == null) return;
            if (MessageBox.Show("Cancel booking " + b.BookingReference + "?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                ServiceFactory.Bookings().CancelBooking(b.BookingId);
                LoadBookings();   // keep current page (clamped); freed seats are now bookable again
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Cancel booking", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not cancel this booking.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static Color StatusColor(string status)
        {
            if (string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase))
                return Color.FromArgb(229, 9, 20);
            if (string.Equals(status, "Watched", StringComparison.OrdinalIgnoreCase))
                return Color.Gray;
            return Color.FromArgb(46, 204, 113);   // Upcoming
        }
    }
}
