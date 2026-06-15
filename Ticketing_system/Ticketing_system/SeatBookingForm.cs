using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Ticketing.BLL;
using Ticketing.Entities;

namespace Ticketing_system
{
    public partial class SeatBookingForm : Form
    {
        private int _showtimeId;
        private Showtime _showtime;
        private readonly Dictionary<int, Button> _seatButtons = new Dictionary<int, Button>();
        private readonly Dictionary<int, Seat> _seatsById = new Dictionary<int, Seat>();
        private readonly HashSet<int> _selected = new HashSet<int>();

        private static readonly Color ColAvailable = Color.FromArgb(60, 60, 60);
        private static readonly Color ColVip = Color.FromArgb(212, 175, 55);
        private static readonly Color ColBooked = Color.FromArgb(34, 34, 34);
        private static readonly Color ColSelected = Color.FromArgb(229, 9, 20);

        public SeatBookingForm()
        {
            InitializeComponent();
            btnProceedPayment.Click += (s, e) => Proceed();
            lblBackArrow.Click += (s, e) => Close();
            lblBackArrow.Cursor = Cursors.Hand;
            HeaderNav.Wire(this, lblNavBrowse, lblNavMyBookings);
        }

        public SeatBookingForm(int showtimeId) : this()
        {
            _showtimeId = showtimeId;
            LoadSeatMap();
        }

        private void LoadSeatMap()
        {
            try
            {
                var booking = ServiceFactory.Bookings();
                _showtime = booking.GetShowtime(_showtimeId);
                lblMovieTitle.Text = (_showtime.MovieTitle ?? "MOVIE").ToUpper();
                lblMovieDetails.Text = _showtime.ShowDate.ToString("ddd, MMM d") + "  •  " +
                    DateTime.Today.Add(_showtime.ShowTime).ToString("h:mm tt") + "  •  " + _showtime.HallName;

                var seats = booking.GetSeatsForShowtime(_showtimeId);
                var taken = new HashSet<int>(booking.GetTakenSeatIds(_showtimeId));

                HideMockSeats();
                BuildGrid(seats, taken);
                UpdateSummary();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load the seat map. Please verify the database connection.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HideMockSeats()
        {
            Control[] mock = { panelVipSeats, lblSeatC7, lblSeatC8, lblSeatVip, lblSeatGrid };
            foreach (var c in mock) if (c != null) c.Visible = false;
        }

        private void BuildGrid(List<Seat> seats, HashSet<int> taken)
        {
            int top = panelTopNav.Bottom + 56;
            int left = 30;
            int right = panelRightSidebar.Left - 20;
            var host = new Panel
            {
                Left = left,
                Top = top,
                Width = Math.Max(300, right - left),
                Height = ClientSize.Height - top - 24,
                AutoScroll = true,
                BackColor = this.BackColor
            };
            this.Controls.Add(host);
            host.BringToFront();

            var screen = new Label
            {
                Text = "S C R E E N",
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Gainsboro,
                BackColor = Color.FromArgb(45, 45, 45),
                Left = 0,
                Top = 0,
                Width = host.Width - 24,
                Height = 26,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            host.Controls.Add(screen);

            const int seatW = 32, seatH = 28, gap = 6, rowLabelW = 26;
            int y = 44;

            foreach (var group in seats.GroupBy(s => s.RowLabel).OrderBy(g => g.Key))
            {
                var rowLabel = new Label
                {
                    Text = group.Key,
                    Left = 0,
                    Top = y + 4,
                    Width = rowLabelW,
                    ForeColor = Color.Gray,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                };
                host.Controls.Add(rowLabel);

                int x = rowLabelW + 4;
                foreach (var seat in group.OrderBy(s => s.SeatNumber))
                {
                    _seatsById[seat.SeatId] = seat;
                    bool isTaken = taken.Contains(seat.SeatId);
                    bool isVip = string.Equals(seat.SeatType, "VIP", StringComparison.OrdinalIgnoreCase);

                    var btn = new Button
                    {
                        Text = seat.SeatNumber.ToString(),
                        Left = x,
                        Top = y,
                        Width = seatW,
                        Height = seatH,
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 8F),
                        ForeColor = isVip ? Color.Black : Color.White,
                        BackColor = isTaken ? ColBooked : (isVip ? ColVip : ColAvailable),
                        Enabled = !isTaken,
                        Tag = seat.SeatId
                    };
                    btn.FlatAppearance.BorderSize = 0;
                    if (!isTaken)
                    {
                        btn.Click += SeatButton_Click;
                        _seatButtons[seat.SeatId] = btn;
                    }
                    host.Controls.Add(btn);
                    x += seatW + gap;
                }
                y += seatH + gap;
            }
        }

        private void SeatButton_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            int seatId = (int)btn.Tag;
            var seat = _seatsById[seatId];
            bool isVip = string.Equals(seat.SeatType, "VIP", StringComparison.OrdinalIgnoreCase);

            if (_selected.Contains(seatId))
            {
                _selected.Remove(seatId);
                btn.BackColor = isVip ? ColVip : ColAvailable;
                btn.ForeColor = isVip ? Color.Black : Color.White;
            }
            else
            {
                _selected.Add(seatId);
                btn.BackColor = ColSelected;
                btn.ForeColor = Color.White;
            }
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            var chosen = _selected.Select(id => _seatsById[id]).OrderBy(s => s.RowLabel).ThenBy(s => s.SeatNumber).ToList();
            lblSelectedSeats.Text = chosen.Count == 0 ? "None" : string.Join(", ", chosen.Select(s => s.Label));

            decimal subtotal = 0m;
            if (_showtime != null)
                subtotal = chosen.Sum(s =>
                    string.Equals(s.SeatType, "VIP", StringComparison.OrdinalIgnoreCase)
                        ? _showtime.VipPrice : _showtime.BasePrice);
            lblTotalAmount.Text = "$" + subtotal.ToString("#,##0.00");
        }

        private void Proceed()
        {
            if (_selected.Count == 0)
            {
                MessageBox.Show("Please select at least one seat.", "Seat selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var f = new PaymentForm(_showtimeId, _selected.ToList()))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    this.DialogResult = DialogResult.OK;   // booking completed -> bubble up
                    this.Close();
                }
            }
            HeaderNav.PropagateIfRequested(this);
        }
    }
}
