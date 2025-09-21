using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace MyCompany_Management_System
{
    public partial class OrdersControl : UserControl
    {
        private ComboBox cmbCustomerID, cmbStatus;
        private DateTimePicker dtpOrderDate;
        private TextBox txtTotalAmount, txtShippingAddress, txtSearch;
        private Button btnAddOrder, btnRefresh, btnUpdate, btnDelete, btnCancel, btnClearSearch;
        private DataGridView dgvOrders;
        private DatabaseManager dbManager;
        private int selectedOrderId = -1;

        public OrdersControl()
        {
            this.BackColor = Color.FromArgb(210, 232, 227);
            this.RightToLeft = RightToLeft.Yes;
            dbManager = new DatabaseManager();

            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 20, 20, 10) };
            var lblGridTitle = new Label { Text = "الطلبات الحالية", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            var searchPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45, Padding = new Padding(0, 5, 0, 5), FlowDirection = FlowDirection.LeftToRight };
            txtSearch = new TextBox { Name = "txtSearch", Font = new Font("Segoe UI", 10), Width = 250, Height = 35, Margin = new Padding(0, 5, 0, 0) };
            txtSearch.TextChanged += new EventHandler(txtSearch_TextChanged);
            btnClearSearch = new Button { Text = "مسح", Font = new Font("Segoe UI", 10), Height = 35, Margin = new Padding(5, 1, 0, 0) };
            btnClearSearch.Click += new EventHandler(btnClearSearch_Click);
            searchPanel.Controls.AddRange(new Control[] { txtSearch, btnClearSearch });

            dgvOrders = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ScrollBars = ScrollBars.Both, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            dgvOrders.CellClick += new DataGridViewCellEventHandler(dgvOrders_CellClick);
            StyleDataGridView(dgvOrders);

            gridPanel.Controls.Add(dgvOrders);
            gridPanel.Controls.Add(searchPanel);
            gridPanel.Controls.Add(lblGridTitle);

            var inputPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 10, 20, 20), BackColor = Color.White };
            var lblInputTitle = new Label { Text = "تفاصيل الطلب", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            var fieldsTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 4
            };

            fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            fieldsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            cmbCustomerID = CreateComboBox();
            dtpOrderDate = new DateTimePicker { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F), Format = DateTimePickerFormat.Short };
            txtShippingAddress = new TextBox { Font = new Font("Segoe UI", 9F), Multiline = true, Dock = DockStyle.Fill };
            txtTotalAmount = CreateTextBox();
            cmbStatus = CreateComboBox();

            fieldsTable.Controls.Add(CreateAlignedLabel("العميل:"), 0, 0);
            fieldsTable.Controls.Add(cmbCustomerID, 1, 0);
            fieldsTable.Controls.Add(CreateAlignedLabel("المبلغ الإجمالي:"), 2, 0);
            fieldsTable.Controls.Add(txtTotalAmount, 3, 0);

            fieldsTable.Controls.Add(CreateAlignedLabel("تاريخ الطلب:"), 0, 1);
            fieldsTable.Controls.Add(dtpOrderDate, 1, 1);
            fieldsTable.Controls.Add(CreateAlignedLabel("الحالة:"), 2, 1);
            fieldsTable.Controls.Add(cmbStatus, 3, 1);

            fieldsTable.Controls.Add(CreateAlignedLabel("عنوان الشحن:"), 0, 2);
            fieldsTable.Controls.Add(txtShippingAddress, 1, 2);
            fieldsTable.SetColumnSpan(txtShippingAddress, 3); // Make address span 3 columns

            foreach (Control c in new Control[] { cmbCustomerID, txtTotalAmount, cmbStatus })
            {
                c.Dock = DockStyle.Fill;
            }

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.LeftToRight, Height = 60, Padding = new Padding(0, 0, 5, 0) };
            btnAddOrder = CreateStyledButton("إضافة طلب", Color.FromArgb(70, 115, 115), btnAddOrder_Click);
            btnUpdate = CreateStyledButton("تحديث", Color.FromArgb(70, 115, 115), btnUpdate_Click);
            btnDelete = CreateStyledButton("حذف", Color.FromArgb(220, 53, 69), btnDelete_Click);
            btnRefresh = new Button { Text = "تحديث", Size = new Size(120, 40), Font = new Font("Segoe UI", 10), BackColor = Color.Gainsboro, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += new EventHandler(btnRefresh_Click);
            btnCancel = new Button { Text = "إلغاء", Size = new Size(120, 40), Font = new Font("Segoe UI", 10), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += new EventHandler(btnCancel_Click);
            buttonPanel.Controls.AddRange(new Control[] { btnAddOrder, btnUpdate, btnDelete, btnCancel, btnRefresh });

            inputPanel.Controls.Add(fieldsTable);
            inputPanel.Controls.Add(lblInputTitle);
            inputPanel.Controls.Add(buttonPanel);

            mainLayout.Controls.Add(gridPanel, 0, 0);
            mainLayout.Controls.Add(inputPanel, 0, 1);
            this.Controls.Add(mainLayout);
            this.Load += new EventHandler(OrdersControl_Load);
        }

        #region Helper Methods
        private Label CreateAlignedLabel(string text) => new Label { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9F) };
        private Label CreateLabel(string text, int x, int y) => CreateAlignedLabel(text);
        private TextBox CreateTextBox() => new TextBox { Font = new Font("Segoe UI", 9F) };
        private ComboBox CreateComboBox() => new ComboBox { Font = new Font("Segoe UI", 9F), DropDownStyle = ComboBoxStyle.DropDownList };
        private Button CreateStyledButton(string text, Color color, EventHandler onClick)
        {
            var button = new Button { Text = text, Size = new Size(150, 40), Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            button.FlatAppearance.BorderSize = 0;
            button.Click += onClick;
            return button;
        }
        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 61, 62);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.EnableHeadersVisualStyles = false;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 115, 115);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            dgv.GridColor = Color.Gainsboro;
        }
        #endregion

        #region Event Handlers and Logic
        private void OrdersControl_Load(object sender, EventArgs e)
        {
            PopulateComboBoxes();
            SwitchToAddMode();
            LoadOrders();
        }

        private void PopulateComboBoxes()
        {
            cmbCustomerID.DataSource = dbManager.GetCustomers();
            cmbCustomerID.DisplayMember = "CustomerName";
            cmbCustomerID.ValueMember = "CustomerID";
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new string[] { "معلق", "قيد المعالجة", "تم الشحن", "مكتمل", "ملغى" });
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvOrders.DataSource = dbManager.SearchOrders(txtSearch.Text);
            SetDataGridViewHeaders();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadOrders();
        }

        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedOrderId = Convert.ToInt32(dgvOrders.Rows[e.RowIndex].Cells["OrderID"].Value);
                DataRow orderData = dbManager.GetOrderById(selectedOrderId);
                if (orderData != null)
                {
                    cmbCustomerID.SelectedValue = orderData["CustomerID"];
                    dtpOrderDate.Value = Convert.ToDateTime(orderData["OrderDate"]);
                    txtShippingAddress.Text = orderData["ShippingAddress"].ToString();
                    txtTotalAmount.Text = orderData["TotalAmount"].ToString();
                    cmbStatus.SelectedItem = orderData["Status"].ToString();
                    SwitchToEditMode();
                }
            }
        }

        private void SwitchToAddMode()
        {
            ClearInputFields();
            btnAddOrder.Visible = true;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
            btnCancel.Visible = false;
            selectedOrderId = -1;
            dgvOrders.ClearSelection();
        }

        private void SwitchToEditMode()
        {
            btnAddOrder.Visible = false;
            btnUpdate.Visible = true;
            btnDelete.Visible = true;
            btnCancel.Visible = true;
        }

        private void btnRefresh_Click(object sender, EventArgs e) { SwitchToAddMode(); LoadOrders(); }
        private void btnCancel_Click(object sender, EventArgs e) => SwitchToAddMode();

        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            if (cmbCustomerID.SelectedValue == null || string.IsNullOrWhiteSpace(txtTotalAmount.Text) || cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("يرجى اختيار عميل وإدخال المبلغ الإجمالي وتحديد الحالة.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            if (!decimal.TryParse(txtTotalAmount.Text, out decimal totalAmount))
            {
                MessageBox.Show("يرجى إدخال مبلغ صحيح.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            dbManager.AddOrder(Convert.ToInt32(cmbCustomerID.SelectedValue), dtpOrderDate.Value, txtShippingAddress.Text, totalAmount, cmbStatus.SelectedItem.ToString());
            SwitchToAddMode();
            LoadOrders();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == -1) return;

            if (cmbCustomerID.SelectedValue == null || string.IsNullOrWhiteSpace(txtTotalAmount.Text) || cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("يرجى تعبئة جميع الحقول المطلوبة.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            if (!decimal.TryParse(txtTotalAmount.Text, out decimal totalAmount))
            {
                MessageBox.Show("يرجى إدخال مبلغ صحيح.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            bool success = dbManager.UpdateOrder(selectedOrderId, Convert.ToInt32(cmbCustomerID.SelectedValue), dtpOrderDate.Value, txtShippingAddress.Text, totalAmount, cmbStatus.SelectedItem.ToString());

            if (success)
            {
                MessageBox.Show("تم تحديث الطلب بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                SwitchToAddMode();
                LoadOrders();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == -1) return;

            string message = $"هل أنت متأكد من رغبتك في حذف الطلب رقم {selectedOrderId}؟";
            DialogResult confirm = MessageBox.Show(message, "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            if (confirm == DialogResult.Yes)
            {
                bool success = dbManager.DeleteRecord(selectedOrderId, "Orders", "OrderID");
                if (success)
                {
                    MessageBox.Show("تم حذف الطلب بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                    SwitchToAddMode();
                    LoadOrders();
                }
            }
        }

        private void LoadOrders()
        {
            dgvOrders.DataSource = dbManager.GetOrders();
            SetDataGridViewHeaders();
        }

        private void ClearInputFields()
        {
            cmbCustomerID.SelectedIndex = -1;
            dtpOrderDate.Value = DateTime.Now;
            txtShippingAddress.Clear();
            txtTotalAmount.Clear();
            if (cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0;
        }

        private void SetDataGridViewHeaders()
        {
            if (dgvOrders.DataSource == null) return;
            var columnHeaders = new Dictionary<string, string>
            {
                { "OrderID", "معرف الطلب" },
                { "CustomerID", "معرف العميل" },
                { "CustomerName", "اسم العميل" },
                { "OrderDate", "تاريخ الطلب" },
                { "ShippingAddress", "عنوان الشحن" },
                { "TotalAmount", "المبلغ الإجمالي" },
                { "Status", "الحالة" }
            };
            foreach (DataGridViewColumn column in dgvOrders.Columns)
            {
                if (columnHeaders.ContainsKey(column.Name))
                {
                    column.HeaderText = columnHeaders[column.Name];
                }
            }
        }
        #endregion
    }
}