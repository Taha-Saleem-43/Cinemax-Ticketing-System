using System;
using System.Windows.Forms;
using Ticketing.BLL;

namespace Ticketing_system
{
    public partial class CreateAccountForm : Form
    {
        public CreateAccountForm()
        {
            InitializeComponent();
            btnCreateAccount.Click += btnCreateAccount_Click;
            this.AcceptButton = btnCreateAccount;
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            try
            {
                ServiceFactory.Auth().Register(
                    txtFullName.Text, txtEmail.Text, txtPassword.Text, txtConfirmPassword.Text);

                MessageBox.Show("Account created successfully. Please sign in.", "Welcome to CINEPLEX",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Create account",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not reach the database. Please verify SQL Server is running.",
                    "Connection error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Retained: designer references this handler for txtEmail.TextChanged.
        private void txtEmail_TextChanged(object sender, EventArgs e) { }
    }
}
