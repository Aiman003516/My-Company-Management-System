using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyCompany_Management_System
{
    public partial class MainForm : Form
    {
        private FlowLayoutPanel leftPanel;
        private Panel mainPanel;
        private PictureBox userIconPictureBox;
        private Label usernameLabel;
        private Label topSpacer;
        private Button btnDashboard;
        private Button btnEmployees;
        private Button btnDepartments;
        private Button btnProjects;
        private Button btnTasks;
        private Button btnCustomers;
        private Button btnSuppliers;
        private Button btnProducts;
        private Button btnOrders;
        private Button btnInvoices;
        private Button btnPermissions;
        private Button btnSettings;
        private Button btnReports;
        private Button btnLogout;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblCurrentUser;

        public MainForm()
        {
            this.Text = "Nexus ERP";
            this.Icon = Properties.Resources.favicon;
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1000, 600);
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            leftPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                Width = 180,
                BackColor = Color.FromArgb(15, 61, 62),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true
            };

            mainPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(210, 232, 227) };

            statusStrip = new StatusStrip { Dock = DockStyle.Bottom, BackColor = Color.FromArgb(15, 61, 62), ForeColor = Color.White, Padding = new Padding(5, 0, 0, 0), RightToLeft = RightToLeft.No };
            lblCurrentUser = new ToolStripStatusLabel("Logged in as: " + UserSession.Username);
            statusStrip.Items.Add(lblCurrentUser);

            const int controlWidth = 158;
            topSpacer = new Label { Height = 20, Width = controlWidth };
            userIconPictureBox = new PictureBox { Image = Properties.Resources.favicon.ToBitmap(), SizeMode = PictureBoxSizeMode.Zoom, Size = new Size(controlWidth, 60), Padding = new Padding(10) };
            usernameLabel = new Label { Text = UserSession.Username, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter, Size = new Size(controlWidth, 25) };

            btnDashboard = CreateNavButton("لوحة التحكم", Properties.Resources.dashboard.ToBitmap(), btnDashboard_Click);
            btnEmployees = CreateNavButton("الموظفين", Properties.Resources.user.ToBitmap(), btnEmployees_Click);
            btnDepartments = CreateNavButton("الأقسام", Properties.Resources.building.ToBitmap(), btnDepartments_Click);
            btnProjects = CreateNavButton("المشاريع", Properties.Resources.kanban.ToBitmap(), btnProjects_Click);
            btnTasks = CreateNavButton("المهام", Properties.Resources.list.ToBitmap(), btnTasks_Click);
            btnCustomers = CreateNavButton("العملاء", Properties.Resources.hand_shake.ToBitmap(), btnCustomers_Click);
            btnSuppliers = CreateNavButton("الموردين", Properties.Resources.delivery_truck.ToBitmap(), btnSuppliers_Click);
            btnProducts = CreateNavButton("المنتجات", Properties.Resources.box.ToBitmap(), btnProducts_Click);
            btnOrders = CreateNavButton("الطلبات", Properties.Resources.grocery_store.ToBitmap(), btnOrders_Click);
            btnInvoices = CreateNavButton("الفواتير", Properties.Resources.invoice.ToBitmap(), btnInvoices_Click);
            btnPermissions = CreateNavButton("الصلاحيات", Properties.Resources.shield.ToBitmap(), btnPermissions_Click);
            btnSettings = CreateNavButton("الإعدادات", Properties.Resources.settings.ToBitmap(), btnSettings_Click);
            btnReports = CreateNavButton("التقارير", Properties.Resources.list.ToBitmap(), btnReports_Click);
            btnLogout = CreateNavButton("تسجيل خروج", Properties.Resources.logout.ToBitmap(), btnLogout_Click);

            // --- CUSTOMIZATION: Make Logout button red ---
            btnLogout.BackColor = Color.FromArgb(192, 57, 43);

            leftPanel.Controls.AddRange(new Control[] {
                topSpacer,
                userIconPictureBox,
                usernameLabel,
                btnDashboard,
                btnEmployees,
                btnDepartments,
                btnProjects,
                btnTasks,
                btnCustomers,
                btnSuppliers,
                btnProducts,
                btnOrders,
                btnInvoices,
                btnPermissions,
                btnReports,
                btnSettings,
                btnLogout
            });

            // Permission checks
            btnEmployees.Visible = UserSession.HasPermission("AccessEmployeesPage");
            btnDepartments.Visible = UserSession.HasPermission("AccessDepartmentsPage");
            btnProjects.Visible = UserSession.HasPermission("AccessProjectsPage");
            btnTasks.Visible = UserSession.HasPermission("AccessTasksPage");
            btnCustomers.Visible = UserSession.HasPermission("AccessCustomersPage");
            btnSuppliers.Visible = UserSession.HasPermission("AccessSuppliersPage");
            btnProducts.Visible = UserSession.HasPermission("AccessProductsPage");
            btnOrders.Visible = UserSession.HasPermission("AccessOrdersPage");
            btnInvoices.Visible = UserSession.HasPermission("AccessInvoicesPage");
            btnPermissions.Visible = UserSession.HasPermission("AccessPermissionsPage");
            btnReports.Visible = UserSession.HasPermission("AccessReportsPage");

            this.Controls.AddRange(new Control[] { mainPanel, leftPanel, statusStrip });
            this.Load += (sender, e) => btnDashboard_Click(null, null);
            this.FormClosed += (sender, e) => Application.Exit();
        }

        private Button CreateNavButton(string text, Image image, EventHandler clickEvent)
        {
            Bitmap scaledImage = new Bitmap(image, new Size(20, 20));
            var button = new Button
            {
                Text = text,
                Image = scaledImage,

                // --- REVISED FIX: Force LTR for precise control ---
                RightToLeft = RightToLeft.No, // Force LTR rendering on the button itself.

                // Set the order to be [Text] followed by the [Image].
                TextImageRelation = TextImageRelation.TextBeforeImage,

                // **THE KEY CHANGE**: Align BOTH text and image to the MiddleRight.
                // This forces them to group together on the right side.
                TextAlign = ContentAlignment.MiddleRight,
                ImageAlign = ContentAlignment.MiddleRight, // This ensures the image sticks to the text.

                // Add some padding to prevent the content from touching the edge.
                Padding = new Padding(0, 0, 15, 0),

                // --- Other properties ---
                Width = 158,
                Margin = new Padding(3, 0, 3, 3),
                Height = 40,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F)
            };
            button.Click += clickEvent;
            return button;
        }

        private void LoadControl(Control control)
        {
            mainPanel.Controls.Clear();
            control.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(control);
        }

        private void btnDashboard_Click(object sender, EventArgs e) { LoadControl(new DashboardControl()); }
        private void btnEmployees_Click(object sender, EventArgs e) { LoadControl(new EmployeesControl()); }
        private void btnDepartments_Click(object sender, EventArgs e) { LoadControl(new DepartmentsControl()); }
        private void btnProjects_Click(object sender, EventArgs e) { LoadControl(new ProjectsControl()); }
        private void btnTasks_Click(object sender, EventArgs e) { LoadControl(new TasksControl()); }
        private void btnCustomers_Click(object sender, EventArgs e) { LoadControl(new CustomersControl()); }
        private void btnSuppliers_Click(object sender, EventArgs e) { LoadControl(new SuppliersControl()); }
        private void btnProducts_Click(object sender, EventArgs e) { LoadControl(new ProductsControl()); }
        private void btnOrders_Click(object sender, EventArgs e) { LoadControl(new OrdersControl()); }
        private void btnInvoices_Click(object sender, EventArgs e) { LoadControl(new InvoicesControl()); }
        private void btnPermissions_Click(object sender, EventArgs e) { LoadControl(new PermissionsControl()); }
        private void btnSettings_Click(object sender, EventArgs e) { LoadControl(new SettingsControl()); }
        private void btnReports_Click(object sender, EventArgs e) { LoadControl(new ReportsControl()); }
        private void btnLogout_Click(object sender, EventArgs e) { Application.Restart(); }
    }
}