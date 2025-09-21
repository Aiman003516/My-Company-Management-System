using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace MyCompany_Management_System
{
    public partial class SignUpForm : Form
    {
        private TextBox txtUsername, txtPassword, txtConfirmPassword, txtAdminCode;
        private Button btnRegister, btnCancel;
        private DatabaseManager dbManager;

        public SignUpForm()
        {
            this.Text = "تسجيل - Nexus ERP";
            this.Size = new Size(700, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Icon = Properties.Resources.favicon;
            this.RightToLeft = RightToLeft.Yes; // Enable RTL
            this.RightToLeftLayout = true; // Apply RTL Layout

            dbManager = new DatabaseManager();

            var mainPanel = new Panel { Dock = DockStyle.Fill };

            var leftPanel = new Panel
            {
                Dock = DockStyle.Left, // Will appear on the right
                Width = 280,
                BackColor = Color.FromArgb(15, 61, 62)
            };

            var appIcon = new PictureBox
            {
                Image = Properties.Resources.favicon.ToBitmap(),
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(100, 100),
                Location = new Point((leftPanel.Width - 100) / 2, 110)
            };

            var appTitle = new Label
            {
                Text = "إنشاء حساب",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(leftPanel.Width, 40),
                Location = new Point(0, 220)
            };

            leftPanel.Controls.AddRange(new Control[] { appIcon, appTitle });

            var rightPanel = new Panel { Dock = DockStyle.Fill }; // Will appear on the left

            // FIXED: Removed 'RightToLeft = RightToLeft.No' to allow proper RTL alignment
            var lblSignUpTitle = new Label { Text = "تسجيل مستخدم جديد", Font = new Font("Segoe UI", 18, FontStyle.Bold), Size = new Size(300, 40), Location = new Point(40, 40), TextAlign = ContentAlignment.TopRight };
            var lblUsername = new Label { Text = "اسم المستخدم", Font = new Font("Segoe UI", 10), Location = new Point(40, 100), AutoSize = true };
            txtUsername = new TextBox { Location = new Point(40, 125), Size = new Size(320, 30), Font = new Font("Segoe UI", 10) };
            var lblPassword = new Label { Text = "كلمة المرور", Font = new Font("Segoe UI", 10), Location = new Point(40, 170), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(40, 195), Size = new Size(320, 30), Font = new Font("Segoe UI", 10), PasswordChar = '●' };
            var lblConfirmPassword = new Label { Text = "تأكيد كلمة المرور", Font = new Font("Segoe UI", 10), Location = new Point(40, 240), AutoSize = true };
            txtConfirmPassword = new TextBox { Location = new Point(40, 265), Size = new Size(320, 30), Font = new Font("Segoe UI", 10), PasswordChar = '●' };
            var lblAdminCode = new Label { Text = "رمز الإدارة (اختياري)", Font = new Font("Segoe UI", 10), Location = new Point(40, 310), AutoSize = true };
            txtAdminCode = new TextBox { Location = new Point(40, 335), Size = new Size(320, 30), Font = new Font("Segoe UI", 10) };

            btnRegister = new Button { Text = "تسجيل", Location = new Point(40, 385), Size = new Size(155, 40), Font = new Font("Segoe UI", 10, FontStyle.Bold), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(70, 115, 115), ForeColor = Color.White };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += new EventHandler(btnRegister_Click);

            btnCancel = new Button { Text = "إلغاء", Location = new Point(205, 385), Size = new Size(155, 40), Font = new Font("Segoe UI", 10), FlatStyle = FlatStyle.Flat, BackColor = Color.Gainsboro };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += new EventHandler(btnCancel_Click);

            rightPanel.Controls.AddRange(new Control[] { lblSignUpTitle, lblUsername, txtUsername, lblPassword, txtPassword, lblConfirmPassword, txtConfirmPassword, lblAdminCode, txtAdminCode, btnRegister, btnCancel });

            mainPanel.Controls.AddRange(new Control[] { rightPanel, leftPanel });
            this.Controls.Add(mainPanel);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("يرجى تعبئة حقلي اسم المستخدم وكلمة المرور.", "الإدخال مطلوب", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("كلمتا المرور غير متطابقتين.", "خطأ في التسجيل", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            bool success = dbManager.AddUser(txtUsername.Text, txtPassword.Text, txtAdminCode.Text);

            if (success)
            {
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}