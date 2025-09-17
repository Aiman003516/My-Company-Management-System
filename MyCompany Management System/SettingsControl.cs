using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyCompany_Management_System
{
    public partial class SettingsControl : UserControl
    {
        private Label lblOldPassword, lblNewPassword, lblConfirmPassword;
        private TextBox txtOldPassword, txtNewPassword, txtConfirmPassword;
        private Button btnChangePassword;
        private DatabaseManager dbManager;

        public SettingsControl()
        {
            this.BackColor = Color.FromArgb(210, 232, 227);
            this.RightToLeft = RightToLeft.Yes; // Enable RTL for the entire control
            dbManager = new DatabaseManager();

            var mainPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
            var contentPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };

            var lblTitle = new Label { Text = "إعدادات الحساب", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            var groupChangePassword = new GroupBox { Text = "تغيير كلمة المرور", Location = new Point(20, 60), Size = new Size(450, 250), Font = new Font("Segoe UI", 10, FontStyle.Bold) };

            lblOldPassword = new Label { Text = "كلمة المرور القديمة:", Location = new Point(20, 40), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtOldPassword = new TextBox { Location = new Point(180, 40), Size = new Size(250, 25), Font = new Font("Segoe UI", 9F), PasswordChar = '●' };

            lblNewPassword = new Label { Text = "كلمة المرور الجديدة:", Location = new Point(20, 80), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtNewPassword = new TextBox { Location = new Point(180, 80), Size = new Size(250, 25), Font = new Font("Segoe UI", 9F), PasswordChar = '●' };

            lblConfirmPassword = new Label { Text = "تأكيد كلمة المرور الجديدة:", Location = new Point(20, 120), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtConfirmPassword = new TextBox { Location = new Point(180, 120), Size = new Size(250, 25), Font = new Font("Segoe UI", 9F), PasswordChar = '●' };

            btnChangePassword = new Button { Text = "تغيير كلمة المرور", Location = new Point(180, 170), Size = new Size(180, 40), Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.FromArgb(70, 115, 115), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnChangePassword.FlatAppearance.BorderSize = 0;
            btnChangePassword.Click += new EventHandler(btnChangePassword_Click);

            groupChangePassword.Controls.AddRange(new Control[] { lblOldPassword, txtOldPassword, lblNewPassword, txtNewPassword, lblConfirmPassword, txtConfirmPassword, btnChangePassword });
            contentPanel.Controls.AddRange(new Control[] { lblTitle, groupChangePassword });
            mainPanel.Controls.Add(contentPanel);

            this.Controls.Add(mainPanel);
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            string oldPass = txtOldPassword.Text;
            string newPass = txtNewPassword.Text;
            string confirmPass = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(oldPass) || string.IsNullOrWhiteSpace(newPass) || string.IsNullOrWhiteSpace(confirmPass))
            {
                MessageBox.Show("يرجى تعبئة جميع حقول كلمة المرور.", "الإدخال مطلوب", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            if (newPass != confirmPass)
            {
                MessageBox.Show("كلمتا المرور الجديدتان غير متطابقتين. يرجى المحاولة مرة أخرى.", "عدم تطابق كلمة المرور", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            // The username is retrieved from the current, secure session
            if (dbManager.ChangeUserPassword(UserSession.Username, oldPass, newPass))
            {
                // Clear fields on success
                txtOldPassword.Clear();
                txtNewPassword.Clear();
                txtConfirmPassword.Clear();
            }
        }
    }
}