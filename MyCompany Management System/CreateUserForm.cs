using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyCompany_Management_System
{
    public partial class CreateUserForm : Form
    {
        public string Username { get; private set; }
        public string Password { get; private set; }

        private TextBox txtUsername, txtPassword;

        public CreateUserForm(string suggestedUsername)
        {
            this.Text = "Create Login Account";
            this.Size = new Size(400, 220);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var lblUsername = new Label { Text = "Username:", Location = new Point(30, 30), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtUsername = new TextBox { Location = new Point(130, 30), Size = new Size(220, 25), Font = new Font("Segoe UI", 9F), Text = suggestedUsername };

            var lblPassword = new Label { Text = "Temp Password:", Location = new Point(30, 70), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtPassword = new TextBox { Location = new Point(130, 70), Size = new Size(220, 25), Font = new Font("Segoe UI", 9F) };

            var btnSave = new Button { Text = "Create User", DialogResult = DialogResult.OK, Location = new Point(130, 120), Size = new Size(110, 35), Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.FromArgb(70, 115, 115), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSave.FlatAppearance.BorderSize = 0;

            var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(250, 120), Size = new Size(100, 35), Font = new Font("Segoe UI", 10), BackColor = Color.Gainsboro, FlatStyle = FlatStyle.Flat };
            btnCancel.FlatAppearance.BorderSize = 0;

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;

            this.Controls.AddRange(new Control[] { lblUsername, txtUsername, lblPassword, txtPassword, btnSave, btnCancel });

            this.FormClosing += (sender, e) =>
            {
                if (this.DialogResult == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
                    {
                        MessageBox.Show("Username and password cannot be empty.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        e.Cancel = true; // Prevent the form from closing
                        return;
                    }
                    this.Username = txtUsername.Text;
                    this.Password = txtPassword.Text;
                }
            };
        }
    }
}