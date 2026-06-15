using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Ticketing.BLL;
using Ticketing.Entities;

namespace Ticketing_system
{
    public partial class AdminDashboardForm : Form
    {
        public AdminDashboardForm()
        {
            InitializeComponent();

            btnMovieManager.Click += (s, e) => Open(new ManageMoviesForm());
            btnAddNewMovie.Click += (s, e) => Open(new AddMovieForm());
            btnViewFullReport.Click += (s, e) => Open(new ReportsAnalyticsForm());
            btnLogout.Click += (s, e) => Logout();

            this.Load += (s, e) => LoadDashboard();
        }

        private void LoadDashboard()
        {
            LoadSidebarUser();

            try
            {
                DashboardReport r = ServiceFactory.Reports().GetDashboard();
                BindKpis(r);
                BindWeeklyChart(r.WeeklyRevenue);
                BindTopMovies(r.TopMovies);

                List<RecentBooking> recent = ServiceFactory.Reports().GetRecentBookings(5);
                BindRecentTransactions(recent);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load dashboard data. Please verify the database connection.",
                    "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSidebarUser()
        {
            User u = AppSession.CurrentUser;
            if (u != null)
            {
                lblUserName.Text = u.FullName;
                lblUserRole.Text = u.Role;
            }
        }

        private void BindKpis(DashboardReport r)
        {
            lblKpi1Value.Text = "$" + r.TotalRevenue.ToString("#,##0.00");
            lblKpi2Value.Text = r.TicketsSold.ToString("#,##0");
            lblKpi3Value.Text = r.AvgOccupancy.ToString("0.0") + "%";
            lblKpi4Value.Text = r.Cancellations.ToString("#,##0");
        }

        private void BindTopMovies(List<TopMovie> movies)
        {
            Label[] titles = { lblContent1Title, lblContent2Title, lblContent3Title };
            Label[] prices = { lblContent1Price, lblContent2Price, lblContent3Price };

            for (int i = 0; i < titles.Length; i++)
            {
                if (movies != null && i < movies.Count)
                {
                    titles[i].Text = movies[i].Title;
                    prices[i].Text = "$" + movies[i].Revenue.ToString("#,##0");
                }
                else
                {
                    titles[i].Text = "—";
                    prices[i].Text = "—";
                }
            }
        }

        private void BindWeeklyChart(List<DayRevenue> weekly)
        {
            // Map "Monday" -> bar panel
            var bars = new Dictionary<string, Panel>(StringComparer.OrdinalIgnoreCase)
            {
                { "Monday",    panelBarMon },
                { "Tuesday",   panelBarTue },
                { "Wednesday", panelBarWed },
                { "Thursday",  panelBarThu },
                { "Friday",    panelBarFri },
                { "Saturday",  panelBarSat },
                { "Sunday",    panelBarSun },
            };

            var values = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            foreach (var kv in bars) values[kv.Key] = 0m;

            if (weekly != null)
                foreach (var d in weekly)
                    if (d != null && d.Day != null && values.ContainsKey(d.Day))
                        values[d.Day] = d.Revenue;

            decimal max = 0m;
            foreach (var v in values.Values) if (v > max) max = v;

            const int chartBaseline = 275;   // bar bottom y inside panelChart
            const int chartMaxHeight = 210;  // max bar height in pixels
            const int minVisible = 4;

            foreach (var kv in bars)
            {
                Panel bar = kv.Value;
                decimal val = values[kv.Key];
                int h = minVisible;
                if (max > 0 && val > 0)
                    h = Math.Max(minVisible, (int)(val / max * chartMaxHeight));

                bar.Size = new Size(bar.Width, h);
                bar.Location = new Point(bar.Location.X, chartBaseline - h);
            }
        }

        private void BindRecentTransactions(List<RecentBooking> rows)
        {
            gridRecent.Controls.Clear();

            if (rows == null || rows.Count == 0)
            {
                var empty = new Label
                {
                    AutoSize = false,
                    Dock = DockStyle.Top,
                    Height = 36,
                    Text = "No bookings yet.",
                    Font = new Font("Segoe UI", 9.5F),
                    ForeColor = Color.Gray,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                gridRecent.Controls.Add(empty);
                return;
            }

            int y = 0;
            const int rowHeight = 40;
            const int rowGap = 4;
            int rowWidth = gridRecent.ClientSize.Width;

            foreach (var r in rows)
            {
                var row = BuildTransactionRow(r, rowWidth, rowHeight);
                row.Location = new Point(0, y);
                gridRecent.Controls.Add(row);
                y += rowHeight + rowGap;
            }
        }

        private Panel BuildTransactionRow(RecentBooking r, int width, int height)
        {
            var row = new Panel
            {
                Size = new Size(width, height),
                BackColor = Color.FromArgb(22, 22, 22),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            row.Controls.Add(MakeCell(r.CustomerName ?? "—", 20, width));
            row.Controls.Add(MakeCell(r.MovieTitle ?? "—", 240, width));
            row.Controls.Add(MakeCell(FormatDate(r.BookingDate), 475, width));
            row.Controls.Add(MakeAmount("$" + r.TotalAmount.ToString("#,##0.00"), width));
            row.Controls.Add(MakeStatusBadge(r.Status, width));

            return row;
        }

        private static Label MakeCell(string text, int x, int width)
        {
            return new Label
            {
                Text = text,
                AutoEllipsis = true,
                AutoSize = false,
                Size = new Size(220, 22),
                Location = new Point(x, 9),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                BackColor = Color.Transparent
            };
        }

        private static Label MakeAmount(string text, int rowWidth)
        {
            return new Label
            {
                Text = text,
                AutoSize = false,
                Size = new Size(110, 22),
                Location = new Point(rowWidth - 270, 9),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
        }

        private static Label MakeStatusBadge(string status, int rowWidth)
        {
            string s = (status ?? "").Trim();
            Color fg, bg;
            if (s.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                fg = Color.IndianRed;
                bg = Color.FromArgb(60, 18, 18);
            }
            else if (s.Equals("Watched", StringComparison.OrdinalIgnoreCase))
            {
                fg = Color.Gainsboro;
                bg = Color.FromArgb(38, 38, 38);
            }
            else
            {
                // Upcoming or anything else treated as confirmed/successful
                fg = Color.LimeGreen;
                bg = Color.FromArgb(15, 55, 28);
                if (string.IsNullOrEmpty(s)) s = "Upcoming";
            }

            return new Label
            {
                Text = s.ToUpperInvariant(),
                AutoSize = false,
                Size = new Size(95, 22),
                Location = new Point(rowWidth - 115, 9),
                ForeColor = fg,
                BackColor = bg,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
        }

        private static string FormatDate(DateTime d)
        {
            DateTime today = DateTime.Today;
            if (d.Date == today) return "Today, " + d.ToString("h:mm tt");
            if (d.Date == today.AddDays(-1)) return "Yesterday, " + d.ToString("h:mm tt");
            return d.ToString("MMM d, h:mm tt");
        }

        private void Open(Form child)
        {
            using (child)
                child.ShowDialog(this);
        }

        private void Logout()
        {
            AppSession.Clear();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
