using System;
using System.Windows.Forms;
using Ticketing.BLL;

namespace Ticketing_system
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            btnSignIn.Click += btnSignIn_Click;
            btnLogin.Click += btnSignIn_Click;
            btnCreateAccount.Click += (s, e) => OpenCreateAccount();
            this.AcceptButton = btnSignIn;
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            try
            {
                var user = ServiceFactory.Auth().Login(txtEmail.Text, txtPassword.Text);
                AppSession.CurrentUser = user;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Sign in",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not reach the database. Please verify SQL Server is running " +
                                "and the CinePlexDb database exists.",
                    "Connection error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenCreateAccount()
        {
            using (var f = new CreateAccountForm())
                f.ShowDialog(this);
            // After registering the user returns here to sign in.
        }

        private void OpenForgotPassword()
        {
            using (var f = new ForgotPasswordForm())
                f.ShowDialog(this);
        }

        private void panelRight_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSignIn_Click_1(object sender, EventArgs e)
        {

        }
    }
}
