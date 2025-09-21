using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MyCompany_Management_System
{
    public partial class LoginForm : Form
    {
        private TextBox txtUsername, txtPassword;
        private Button btnLogin, btnExit;
        private LinkLabel linkSignUp;
        private DatabaseManager dbManager;

        public LoginForm()
        {
            this.Text = "تسجيل الدخول - Nexus ERP";
            this.Size = new Size(700, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Icon = Properties.Resources.favicon;
            this.RightToLeft = RightToLeft.Yes; // Enable RTL
            this.RightToLeftLayout = true; // Apply RTL layout

            dbManager = new DatabaseManager();

            var mainPanel = new Panel { Dock = DockStyle.Fill };

            var leftPanel = new Panel
            {
                Dock = DockStyle.Left, // This will appear on the right due to RTL
                Width = 280,
                BackColor = Color.FromArgb(15, 61, 62)
            };

            var appIcon = new PictureBox
            {
                Image = Properties.Resources.favicon.ToBitmap(),
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(100, 100),
                Location = new Point((leftPanel.Width - 100) / 2, 80)
            };

            var appTitle = new Label
            {
                Text = "Nexus ERP",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(leftPanel.Width, 40),
                Location = new Point(0, 190)
            };

            var appTagline = new Label
            {
                Text = "حل أعمالك المتكامل",
                ForeColor = Color.FromArgb(210, 232, 227),
                Font = new Font("Segoe UI", 9),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(leftPanel.Width, 20),
                Location = new Point(0, 230)
            };

            leftPanel.Controls.AddRange(new Control[] { appIcon, appTitle, appTagline });

            var rightPanel = new Panel { Dock = DockStyle.Fill }; // This will appear on the left

            // FIXED: Removed 'RightToLeft = RightToLeft.No' to allow proper RTL alignment
            var lblLoginTitle = new Label { Text = "تسجيل دخول المستخدم", Font = new Font("Segoe UI", 18, FontStyle.Bold), Size = new Size(300, 40), Location = new Point(40, 60), TextAlign = ContentAlignment.TopRight };
            var lblUsername = new Label { Text = "اسم المستخدم", Font = new Font("Segoe UI", 10), Location = new Point(40, 120), AutoSize = true };
            txtUsername = new TextBox { Location = new Point(40, 145), Size = new Size(320, 30), Font = new Font("Segoe UI", 10) };
            var lblPassword = new Label { Text = "كلمة المرور", Font = new Font("Segoe UI", 10), Location = new Point(40, 190), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(40, 215), Size = new Size(320, 30), Font = new Font("Segoe UI", 10), PasswordChar = '●' };

            btnLogin = new Button { Text = "تسجيل الدخول", Location = new Point(40, 270), Size = new Size(155, 40), Font = new Font("Segoe UI", 10, FontStyle.Bold), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(70, 115, 115), ForeColor = Color.White };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += new EventHandler(btnLogin_Click);

            btnExit = new Button { Text = "خروج", Location = new Point(205, 270), Size = new Size(155, 40), Font = new Font("Segoe UI", 10), FlatStyle = FlatStyle.Flat, BackColor = Color.Gainsboro };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += new EventHandler(btnExit_Click);

            linkSignUp = new LinkLabel { Text = "ليس لديك حساب؟ سجل الآن", Location = new Point(40, 330), AutoSize = true, Font = new Font("Segoe UI", 9), LinkColor = Color.FromArgb(70, 115, 115) };
            linkSignUp.Click += new EventHandler(linkSignUp_Click);

            rightPanel.Controls.AddRange(new Control[] { lblLoginTitle, lblUsername, txtUsername, lblPassword, txtPassword, btnLogin, btnExit, linkSignUp });

            mainPanel.Controls.AddRange(new Control[] { rightPanel, leftPanel });
            this.Controls.Add(mainPanel);
            this.AcceptButton = btnLogin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("يرجى إدخال اسم المستخدم وكلمة المرور.", "الإدخال مطلوب", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            if (dbManager.ValidateUser(username, password))
            {
                List<string> permissions = dbManager.GetPermissionsForUser(username);
                UserSession.StartSession(username, permissions);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صالحة. يرجى المحاولة مرة أخرى.", "فشل تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            }
        }

        private void linkSignUp_Click(object sender, EventArgs e)
        {
            using (SignUpForm signUpForm = new SignUpForm())
            {
                signUpForm.ShowDialog();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}