using System;
using System.Windows.Forms;

namespace Ticketing_system
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnExploreMovies.Click += (s, e) => StartSession();
            btnAdminPortal.Click += (s, e) => OpenAdminDashboard();
        }

        /// <summary>
        /// Orchestrates the whole app lifecycle: Login -> role dashboard -> (logout) -> Login.
        /// Closing the login screen exits the application cleanly.
        /// </summary>
        private void StartSession()
        {
            this.Hide();
            try
            {
                while (true)
                {
                    AppSession.Clear();
                    using (var login = new LoginForm())
                    {
                        if (login.ShowDialog() != DialogResult.OK || !AppSession.IsAuthenticated)
                            break;   // user closed/cancelled login -> exit
                    }

                    using (Form dashboard = AppSession.IsAdmin
                        ? (Form)new AdminDashboardForm()
                        : new CustomerDashboardForm())
                    {
                        dashboard.ShowDialog();   // returns on logout / close, then loop to login
                    }
                }
            }
            finally
            {
                this.Close();
            }
        }
        private void OpenAdminDashboard()
        {
            this.Hide();

            try
            {
                using (var dashboard = new AdminDashboardForm())
                {
                    dashboard.ShowDialog();
                }
            }
            finally
            {
                this.Show();
            }
        }

        private void btnAdminPortal_Click(object sender, EventArgs e)
        {

        }
    }
}
