using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyCompany_Management_System
{
    public partial class DashboardControl : UserControl
    {
        private DatabaseManager dbManager;

        // Labels for all 9 cards
        private Label lblEmployeeCount;
        private Label lblProjectCount;
        private Label lblTaskCount;
        private Label lblInvoiceCount;
        private Label lblCustomerCount;
        private Label lblProductCount;
        private Label lblSupplierCount;
        private Label lblOrderCount;
        private Label lblDepartmentCount;

        public DashboardControl()
        {
            this.BackColor = Color.FromArgb(210, 232, 227);
            dbManager = new DatabaseManager();

            // --- UPDATED TableLayoutPanel for a 3x3 grid ---
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                ColumnCount = 3,
                RowCount = 3,
            };
            // Define column and row styles to be equal
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));

            // --- Create all 9 stat cards with Arabic titles ---
            Panel employeeCard = CreateStatCard("إجمالي الموظفين", Properties.Resources.user.ToBitmap(), out lblEmployeeCount);
            Panel departmentCard = CreateStatCard("إجمالي الأقسام", Properties.Resources.building.ToBitmap(), out lblDepartmentCount);
            Panel projectCard = CreateStatCard("المشاريع النشطة", Properties.Resources.kanban.ToBitmap(), out lblProjectCount);
            Panel taskCard = CreateStatCard("المهام المفتوحة", Properties.Resources.list.ToBitmap(), out lblTaskCount);
            Panel customerCard = CreateStatCard("إجمالي العملاء", Properties.Resources.hand_shake.ToBitmap(), out lblCustomerCount);
            Panel supplierCard = CreateStatCard("إجمالي الموردين", Properties.Resources.delivery_truck.ToBitmap(), out lblSupplierCount);
            Panel productCard = CreateStatCard("إجمالي المنتجات", Properties.Resources.box.ToBitmap(), out lblProductCount);
            Panel orderCard = CreateStatCard("الطلبات المعلقة", Properties.Resources.grocery_store.ToBitmap(), out lblOrderCount);
            Panel invoiceCard = CreateStatCard("الفواتير المعلقة", Properties.Resources.invoice.ToBitmap(), out lblInvoiceCount);

            // Add cards to the 3x3 grid layout
            mainLayout.Controls.Add(employeeCard, 0, 0);
            mainLayout.Controls.Add(departmentCard, 1, 0);
            mainLayout.Controls.Add(projectCard, 2, 0);
            mainLayout.Controls.Add(taskCard, 0, 1);
            mainLayout.Controls.Add(customerCard, 1, 1);
            mainLayout.Controls.Add(supplierCard, 2, 1);
            mainLayout.Controls.Add(productCard, 0, 2);
            mainLayout.Controls.Add(orderCard, 1, 2);
            mainLayout.Controls.Add(invoiceCard, 2, 2);

            this.Controls.Add(mainLayout);
            this.Load += new EventHandler(DashboardControl_Load);
        }

        // --- UPDATED CreateStatCard with better alignment ---
        private Panel CreateStatCard(string title, Image icon, out Label numberLabel)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(15),
                MinimumSize = new Size(180, 120),
                RightToLeft = RightToLeft.Yes // Set panel to RTL
            };

            var iconPictureBox = new PictureBox
            {
                Image = icon,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(32, 32),
                Location = new Point(20, 20)
            };

            numberLabel = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 61, 62),
                Location = new Point(15, 70), // Pushed down
                AutoSize = true,
                RightToLeft = RightToLeft.No // Keep number LTR
            };

            var titleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.Gray,
                Location = new Point(15, 115), // Pushed down
                AutoSize = true
            };

            panel.Controls.AddRange(new Control[] { iconPictureBox, numberLabel, titleLabel });
            return panel;
        }

        private void DashboardControl_Load(object sender, EventArgs e)
        {
            // Load all data from the database and update the labels
            lblEmployeeCount.Text = dbManager.GetTotalEmployeeCount().ToString();
            lblDepartmentCount.Text = dbManager.GetTotalDepartmentCount().ToString();
            lblProjectCount.Text = dbManager.GetActiveProjectsCount().ToString();
            lblTaskCount.Text = dbManager.GetOpenTasksCount().ToString();
            lblCustomerCount.Text = dbManager.GetTotalCustomerCount().ToString();
            lblSupplierCount.Text = dbManager.GetTotalSupplierCount().ToString();
            lblProductCount.Text = dbManager.GetTotalProductCount().ToString();
            lblOrderCount.Text = dbManager.GetPendingOrderCount().ToString();
            lblInvoiceCount.Text = dbManager.GetPendingInvoicesCount().ToString();
        }
    }
}