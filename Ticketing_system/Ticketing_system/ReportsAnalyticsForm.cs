using System;
using System.Windows.Forms;
using Ticketing.BLL;
using Ticketing.Entities;

namespace Ticketing_system
{
    public partial class ReportsAnalyticsForm : Form
    {
        public ReportsAnalyticsForm()
        {
            InitializeComponent();
            this.Load += (s, e) => LoadReport();
        }

        private void LoadReport()
        {
            try
            {
                DashboardReport r = ServiceFactory.Reports().GetDashboard();

                lblKpi1Value.Text = "$" + r.TotalRevenue.ToString("#,##0.00");   // Total Revenue
                lblKpi2Value.Text = r.AvgOccupancy.ToString("0.0") + "%";        // Avg. Occupancy
                lblKpi3Value.Text = r.TicketsSold.ToString();                    // Tickets Sold
                lblKpi4Value.Text = r.Cancellations.ToString();                  // Cancellations

                lblTopMovie1Name.Text = TopName(r, 0);
                lblTopMovie2Name.Text = TopName(r, 1);
                lblTopMovie3Name.Text = TopName(r, 2);

                lblCancelStat1.Text = r.Cancellations + " cancelled bookings";
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load analytics. Please verify the database connection.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string TopName(DashboardReport r, int index)
        {
            if (r.TopMovies != null && index < r.TopMovies.Count)
            {
                var t = r.TopMovies[index];
                return t.Title + "  (" + t.TicketsSold + " tickets)";
            }
            return "—";
        }
    }
}
