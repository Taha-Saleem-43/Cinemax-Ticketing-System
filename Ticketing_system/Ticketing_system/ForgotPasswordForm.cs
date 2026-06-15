using System;
using System.Windows.Forms;
using Ticketing.BLL;

namespace Ticketing_system
{
    public partial class ForgotPasswordForm : Form
    {
        private TextBox txtNewPassword;
        private TextBox txtConfirmPassword;

        public ForgotPasswordForm()
        {
            InitializeComponent();
            AddPasswordFields();
            btnSendResetLink.Text = "RESET PASSWORD";
            btnSendResetLink.Click += btnReset_Click;
            this.AcceptButton = btnSendResetLink;
        }

        /// <summary>
        /// The designed form only has an email field (a "send reset link" mock). Since this is a
        /// desktop app with no mail server, we inject New Password / Confirm fields at runtime and
        /// reset the password directly through the BLL.
        /// </summary>
        private void AddPasswordFields()
        {
            var parent = txtEmail.Parent;

            txtNewPassword = MakeField(txtEmail.Bottom + 18);
            txtConfirmPassword = MakeField(txtNewPassword.Bottom + 18);
            txtNewPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;

            if (btnSendResetLink.Top < txtConfirmPassword.Bottom + 16)
                btnSendResetLink.Top = txtConfirmPassword.Bottom + 22;

            parent.Controls.Add(txtNewPassword);
            parent.Controls.Add(txtConfirmPassword);

            txtNewPassword.BringToFront();
            txtConfirmPassword.BringToFront();
        }

        private TextBox MakeField(int top)
        {
            return new TextBox
            {
                Left = txtEmail.Left,
                Top = top,
                Width = txtEmail.Width,
                Height = txtEmail.Height,
                Font = txtEmail.Font,
                BackColor = txtEmail.BackColor,
                ForeColor = txtEmail.ForeColor,
                BorderStyle = txtEmail.BorderStyle
            };
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                ServiceFactory.Auth().ResetPassword(
                    txtEmail.Text, txtNewPassword.Text, txtConfirmPassword.Text);

                MessageBox.Show("Your password has been reset. Please sign in with the new password.",
                    "Password reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Reset password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not reach the database. Please verify SQL Server is running.",
                    "Connection error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
