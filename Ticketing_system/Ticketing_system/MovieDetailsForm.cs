using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Ticketing.BLL;
using Ticketing.Entities;

namespace Ticketing_system
{
    public partial class MovieDetailsForm : Form
    {
        private static readonly Color AccentRed = Color.FromArgb(229, 9, 20);
        private static readonly Color TileIdle = Color.FromArgb(28, 28, 28);
        private static readonly Color HallHeaderBg = Color.FromArgb(22, 22, 22);

        private const int DateButtonCount = 4;
        private const int HallHeaderHeight = 36;
        private const int ShowtimeRowHeight = 70;
        private const int HallBlockSpacing = 18;
        private const int ShowtimeTileWidth = 170;
        private const int ShowtimeTileHeight = 60;
        private const int ShowtimeTileSpacing = 12;

        private int _movieId;
        private Panel[] _datePanels;
        private Label[] _dateDayLabels;
        private Label[] _dateNumLabels;
        private DateTime[] _dateValues;
        private int _selectedDateIdx;
        private int _dateCount;   // how many of the 4 date chips actually map to future show dates

        private List<Showtime> _allShowtimes = new List<Showtime>();
        private readonly List<Panel> _showtimeTiles = new List<Panel>();
        private Panel _selectedTile;
        private Showtime _selected;

        public MovieDetailsForm()
        {
            InitializeComponent();

            _datePanels = new[] { panelDate1, panelDate2, panelDate3, panelDate4 };
            _dateDayLabels = new[] { lblDate1Day, lblDate2Day, lblDate3Day, lblDate4Day };
            _dateNumLabels = new[] { lblDate1Num, lblDate2Num, lblDate3Num, lblDate4Num };
            _dateValues = new DateTime[DateButtonCount];

            for (int i = 0; i < DateButtonCount; i++)
            {
                int idx = i;
                EventHandler pick = (s, e) => SelectDate(idx);
                _datePanels[i].Click += pick;
                _dateDayLabels[i].Click += pick;
                _dateNumLabels[i].Click += pick;
                _datePanels[i].Cursor = Cursors.Hand;
            }

            btnSelectSeats.Click += (s, e) => ProceedToSeats();
            HeaderNav.Wire(this, lblNavBrowse, lblNavMyBookings);
        }

        public MovieDetailsForm(int movieId) : this()
        {
            _movieId = movieId;
            LoadDetails();
        }

        private void LoadDetails()
        {
            try
            {
                var movie = ServiceFactory.Movies().GetById(_movieId);
                if (movie != null)
                {
                    lblMovieTitle.Text = movie.Title.ToUpper();
                    lblMovieGenre.Text = BuildGenreLine(movie);
                    lblSynopsis.Text = string.IsNullOrWhiteSpace(movie.Synopsis)
                        ? "No synopsis available for this title yet."
                        : movie.Synopsis;
                    lblMovieRating.Text = movie.Rating.HasValue
                        ? "★ " + movie.Rating.Value.ToString("0.0")
                        : "Not rated";
                }

                _allShowtimes = ServiceFactory.Bookings().GetShowtimes(_movieId) ?? new List<Showtime>();

                InitDateStrip();
                SelectDate(0);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load movie details. Please verify the database connection.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitDateStrip()
        {
            // Build the date chips from the actual distinct dates that still have an
            // upcoming showtime, so every showtime is reachable (not a blind 4-day run)
            // and shows that have already started today are excluded.
            var futureDates = _allShowtimes
                .Where(IsFuture)
                .Select(s => s.ShowDate.Date)
                .Distinct()
                .OrderBy(d => d)
                .Take(DateButtonCount)
                .ToList();

            _dateCount = futureDates.Count;

            for (int i = 0; i < DateButtonCount; i++)
            {
                if (i < _dateCount)
                {
                    DateTime d = futureDates[i];
                    _dateValues[i] = d;
                    _dateNumLabels[i].Text = d.Day.ToString();
                    _dateDayLabels[i].Text = (d == DateTime.Today) ? "Today" : d.ToString("ddd");
                    _datePanels[i].Visible = true;
                }
                else
                {
                    _dateValues[i] = DateTime.MinValue;
                    _datePanels[i].Visible = false;
                }
            }

            DateTime monthAnchor = _dateCount > 0 ? futureDates[0] : DateTime.Today;
            lblDateMonth.Text = monthAnchor.ToString("MMMM yyyy").ToUpper();
        }

        private void SelectDate(int idx)
        {
            if (_dateCount == 0)
            {
                // No upcoming showtimes at all — show the empty state.
                PopulateHallsForSelectedDate();
                return;
            }
            if (idx < 0 || idx >= _dateCount) idx = 0;

            _selectedDateIdx = idx;
            for (int i = 0; i < DateButtonCount; i++)
            {
                bool isSel = (i == idx);
                _datePanels[i].BackColor = isSel ? AccentRed : TileIdle;
                _dateDayLabels[i].ForeColor = isSel ? Color.White : Color.Silver;
            }
            PopulateHallsForSelectedDate();
        }

        private static bool IsFuture(Showtime st)
        {
            return st.ShowDate.Date.Add(st.ShowTime) > DateTime.Now;
        }

        private void PopulateHallsForSelectedDate()
        {
            panelHallsList.SuspendLayout();
            // Clear out the previously generated content (but keep lblNoShowtimes — it lives in the designer).
            for (int i = panelHallsList.Controls.Count - 1; i >= 0; i--)
            {
                var ctl = panelHallsList.Controls[i];
                if (!ReferenceEquals(ctl, lblNoShowtimes))
                {
                    panelHallsList.Controls.RemoveAt(i);
                    ctl.Dispose();
                }
            }
            _showtimeTiles.Clear();
            _selectedTile = null;
            _selected = null;

            DateTime selectedDate = _dateValues[_selectedDateIdx];

            var hallsOnDate = _allShowtimes
                .Where(st => st.ShowDate.Date == selectedDate.Date && IsFuture(st))
                .GroupBy(st => new { st.HallId, HallName = st.HallName ?? "Hall " + st.HallId })
                .Select(g => new
                {
                    g.Key.HallId,
                    g.Key.HallName,
                    Showtimes = g.OrderBy(s => s.ShowTime).ToList()
                })
                .OrderBy(g => g.HallName)
                .ToList();

            if (hallsOnDate.Count == 0)
            {
                lblNoShowtimes.Visible = true;
                btnSelectSeats.Enabled = false;
                lblTotalPrice.Text = "—";
                panelHallsList.ResumeLayout(true);
                return;
            }

            lblNoShowtimes.Visible = false;

            int contentWidth = panelHallsList.ClientSize.Width - 8; // leave room for vertical scrollbar
            int y = 4;

            foreach (var hall in hallsOnDate)
            {
                // Hall header (name + status)
                var header = new Panel
                {
                    Location = new Point(0, y),
                    Size = new Size(contentWidth, HallHeaderHeight),
                    BackColor = HallHeaderBg
                };

                var lblName = new Label
                {
                    AutoSize = false,
                    Location = new Point(12, 0),
                    Size = new Size(contentWidth - 140, HallHeaderHeight),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Text = "● " + hall.HallName.ToUpper(),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                header.Controls.Add(lblName);

                var lblStatus = new Label
                {
                    AutoSize = false,
                    Location = new Point(contentWidth - 130, 0),
                    Size = new Size(118, HallHeaderHeight),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(60, 200, 110),
                    Text = "Available",
                    TextAlign = ContentAlignment.MiddleRight
                };
                header.Controls.Add(lblStatus);

                panelHallsList.Controls.Add(header);
                y += HallHeaderHeight + 6;

                // Showtime tiles (wrap to next row if too wide)
                int x = 0;
                int rowMaxBottom = y;
                foreach (var st in hall.Showtimes)
                {
                    if (x + ShowtimeTileWidth > contentWidth)
                    {
                        x = 0;
                        y = rowMaxBottom + ShowtimeTileSpacing;
                    }

                    Panel tile = BuildShowtimeTile(st, x, y);
                    panelHallsList.Controls.Add(tile);
                    _showtimeTiles.Add(tile);

                    x += ShowtimeTileWidth + ShowtimeTileSpacing;
                    rowMaxBottom = Math.Max(rowMaxBottom, y + ShowtimeTileHeight);
                }
                y = rowMaxBottom + HallBlockSpacing;
            }

            panelHallsList.ResumeLayout(true);

            if (_showtimeTiles.Count > 0)
            {
                btnSelectSeats.Enabled = true;
                SelectTile(_showtimeTiles[0]);
            }
            else
            {
                btnSelectSeats.Enabled = false;
                lblTotalPrice.Text = "—";
            }
        }

        private Panel BuildShowtimeTile(Showtime st, int x, int y)
        {
            var tile = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(ShowtimeTileWidth, ShowtimeTileHeight),
                BackColor = TileIdle,
                Cursor = Cursors.Hand,
                Tag = st
            };

            var lblTime = new Label
            {
                AutoSize = false,
                Location = new Point(0, 6),
                Size = new Size(ShowtimeTileWidth, 22),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                Text = FormatTime(st.ShowTime),
                TextAlign = ContentAlignment.MiddleCenter
            };

            string sub = string.IsNullOrEmpty(st.Format) ? Money(st.BasePrice) : st.Format + "  •  " + Money(st.BasePrice);
            var lblSub = new Label
            {
                AutoSize = false,
                Location = new Point(0, 32),
                Size = new Size(ShowtimeTileWidth, 22),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.Silver,
                Text = sub,
                TextAlign = ContentAlignment.MiddleCenter
            };

            tile.Controls.Add(lblTime);
            tile.Controls.Add(lblSub);

            EventHandler click = (s, e) => SelectTile(tile);
            tile.Click += click;
            lblTime.Click += click;
            lblSub.Click += click;

            return tile;
        }

        private void SelectTile(Panel tile)
        {
            if (tile == null) return;
            if (_selectedTile != null) _selectedTile.BackColor = TileIdle;
            tile.BackColor = AccentRed;
            _selectedTile = tile;
            _selected = tile.Tag as Showtime;
            lblTotalPrice.Text = _selected != null ? Money(_selected.BasePrice) : "—";
        }

        private void ProceedToSeats()
        {
            if (_selected == null)
            {
                MessageBox.Show("Please select a hall and showtime first.", "Booking",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var f = new SeatBookingForm(_selected.ShowtimeId))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            HeaderNav.PropagateIfRequested(this);
        }

        private static string BuildGenreLine(Movie m)
        {
            string g = string.IsNullOrWhiteSpace(m.Genre) ? "" : m.Genre.ToUpper();
            if (m.DurationMinutes.HasValue)
            {
                string dur = m.DurationMinutes.Value + " MIN";
                return string.IsNullOrEmpty(g) ? dur : g + "    " + dur;
            }
            return g;
        }

        private static string FormatTime(TimeSpan t)
        {
            return DateTime.Today.Add(t).ToString("h:mm tt");
        }

        private static string Money(decimal d)
        {
            return "$" + d.ToString("#,##0.00");
        }
    }
}
