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
            this.RightToLeft = RightToLeft.Yes;
            dbManager = new DatabaseManager();

            var mainPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
            var contentPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };

            var lblTitle = new Label { Text = "إعدادات الحساب", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            var groupChangePassword = new GroupBox { Text = "تغيير كلمة المرور", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10, FontStyle.Bold), Padding = new Padding(10) };

            var fieldsTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 5 // 3 for controls, 1 for button, 1 for spacer
            };
            fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblOldPassword = CreateAlignedLabel("كلمة المرور القديمة:");
            txtOldPassword = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F), PasswordChar = '●' };

            lblNewPassword = CreateAlignedLabel("كلمة المرور الجديدة:");
            txtNewPassword = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F), PasswordChar = '●' };

            lblConfirmPassword = CreateAlignedLabel("تأكيد كلمة المرور الجديدة:");
            txtConfirmPassword = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F), PasswordChar = '●' };

            btnChangePassword = new Button { Text = "تغيير كلمة المرور", Anchor = AnchorStyles.Left, Size = new Size(180, 40), Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.FromArgb(70, 115, 115), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnChangePassword.FlatAppearance.BorderSize = 0;
            btnChangePassword.Click += new EventHandler(btnChangePassword_Click);

            fieldsTable.Controls.Add(lblOldPassword, 0, 0);
            fieldsTable.Controls.Add(txtOldPassword, 1, 0);
            fieldsTable.Controls.Add(lblNewPassword, 0, 1);
            fieldsTable.Controls.Add(txtNewPassword, 1, 1);
            fieldsTable.Controls.Add(lblConfirmPassword, 0, 2);
            fieldsTable.Controls.Add(txtConfirmPassword, 1, 2);
            fieldsTable.Controls.Add(btnChangePassword, 1, 3);

            groupChangePassword.Controls.Add(fieldsTable);
            contentPanel.Controls.AddRange(new Control[] { groupChangePassword, lblTitle });
            mainPanel.Controls.Add(contentPanel);

            this.Controls.Add(mainPanel);
        }

        private Label CreateAlignedLabel(string text) => new Label { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9F) };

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

            if (dbManager.ChangeUserPassword(UserSession.Username, oldPass, newPass))
            {
                MessageBox.Show("تم تغيير كلمة المرور بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                txtOldPassword.Clear();
                txtNewPassword.Clear();
                txtConfirmPassword.Clear();
            }
        }
    }
}