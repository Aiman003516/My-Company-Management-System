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

            // The main 3x3 grid layout for the dashboard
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

            // Create all 9 stat cards with Arabic titles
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

        // --- UPDATED CreateStatCard using TableLayoutPanel for proper RTL alignment ---
        private Panel CreateStatCard(string title, Image icon, out Label numberLabel)
        {
            // The main container panel for the card
            var panel = new Panel
            {
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Margin = new Padding(15),
                MinimumSize = new Size(180, 120)
            };

            // This layout panel will manage the positions of the icon and text
            var cardLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                RightToLeft = RightToLeft.Yes, // Set the layout to RTL
                ColumnCount = 2,
                RowCount = 2
            };

            // Column 0 (right side in RTL) for the icon, Column 1 (left side) for text
            cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50F));
            cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 65F)); // More space for the big number
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));

            var iconPictureBox = new PictureBox
            {
                Image = icon,
                SizeMode = PictureBoxSizeMode.CenterImage,
                Dock = DockStyle.Fill
            };

            numberLabel = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 61, 62),
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.No, // Numbers should always be LTR
                TextAlign = ContentAlignment.BottomRight
            };

            var titleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.Gray,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopRight
            };

            // Add controls to the layout panel in their correct cells
            cardLayout.Controls.Add(iconPictureBox, 0, 0);
            cardLayout.SetRowSpan(iconPictureBox, 2); // Make the icon span both rows

            cardLayout.Controls.Add(numberLabel, 1, 0); // Text goes in the second column
            cardLayout.Controls.Add(titleLabel, 1, 1);

            panel.Controls.Add(cardLayout);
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