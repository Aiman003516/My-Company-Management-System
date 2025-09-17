using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace MyCompany_Management_System
{
    public partial class InvoicesControl : UserControl
    {
        private ComboBox cmbOrderID, cmbStatus;
        private DateTimePicker dtpInvoiceDate, dtpDueDate, dtpPaymentDate;
        private TextBox txtAmount, txtSearch;
        private Button btnAddInvoice, btnRefresh, btnUpdate, btnDelete, btnCancel, btnClearSearch;
        private DataGridView dgvInvoices;
        private DatabaseManager dbManager;
        private int selectedInvoiceId = -1;

        public InvoicesControl()
        {
            this.BackColor = Color.FromArgb(210, 232, 227);
            this.RightToLeft = RightToLeft.Yes; // Enable RTL for the entire control
            dbManager = new DatabaseManager();

            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 20, 20, 10) };
            var lblGridTitle = new Label { Text = "الفواتير الحالية", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            var searchPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45, Padding = new Padding(0, 5, 0, 5), FlowDirection = FlowDirection.LeftToRight };
            txtSearch = new TextBox { Name = "txtSearch", Font = new Font("Segoe UI", 10), Width = 250, Height = 35, Margin = new Padding(0, 5, 0, 0) };
            txtSearch.TextChanged += new EventHandler(txtSearch_TextChanged);
            btnClearSearch = new Button { Text = "مسح", Font = new Font("Segoe UI", 10), Height = 35, Margin = new Padding(5, 1, 0, 0) };
            btnClearSearch.Click += new EventHandler(btnClearSearch_Click);
            searchPanel.Controls.AddRange(new Control[] { txtSearch, btnClearSearch });

            dgvInvoices = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ScrollBars = ScrollBars.Both, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            dgvInvoices.CellClick += new DataGridViewCellEventHandler(dgvInvoices_CellClick);
            StyleDataGridView(dgvInvoices);

            gridPanel.Controls.Add(dgvInvoices);
            gridPanel.Controls.Add(searchPanel);
            gridPanel.Controls.Add(lblGridTitle);

            var inputPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 10, 20, 20), BackColor = Color.White };
            var lblInputTitle = new Label { Text = "تفاصيل الفاتورة", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            int col1X = 20;
            int col2X = 400;
            int startY = 50;
            int spacing = 40;

            inputPanel.Controls.Add(CreateLabel("معرف الطلب:", col1X, startY));
            cmbOrderID = CreateComboBox(col1X + 100, startY);
            inputPanel.Controls.Add(CreateLabel("تاريخ الفاتورة:", col1X, startY + spacing));
            dtpInvoiceDate = new DateTimePicker { Location = new Point(col1X + 100, startY + spacing), Size = new Size(220, 25), Font = new Font("Segoe UI", 9F), Format = DateTimePickerFormat.Short };
            inputPanel.Controls.Add(CreateLabel("تاريخ الاستحقاق:", col1X, startY + 2 * spacing));
            dtpDueDate = new DateTimePicker { Location = new Point(col1X + 100, startY + 2 * spacing), Size = new Size(220, 25), Font = new Font("Segoe UI", 9F), Format = DateTimePickerFormat.Short };

            inputPanel.Controls.Add(CreateLabel("المبلغ:", col2X, startY));
            txtAmount = CreateTextBox(col2X + 110, startY);
            inputPanel.Controls.Add(CreateLabel("الحالة:", col2X, startY + spacing));
            cmbStatus = CreateComboBox(col2X + 110, startY + spacing);
            inputPanel.Controls.Add(CreateLabel("تاريخ الدفع:", col2X, startY + 2 * spacing));
            dtpPaymentDate = new DateTimePicker { Location = new Point(col2X + 110, startY + 2 * spacing), Size = new Size(220, 25), Font = new Font("Segoe UI", 9F), Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.LeftToRight, Height = 60, Padding = new Padding(0, 0, 5, 0) };
            btnAddInvoice = CreateStyledButton("إضافة فاتورة", Color.FromArgb(70, 115, 115), btnAddInvoice_Click);
            btnUpdate = CreateStyledButton("تحديث", Color.FromArgb(70, 115, 115), btnUpdate_Click);
            btnDelete = CreateStyledButton("حذف", Color.FromArgb(220, 53, 69), btnDelete_Click);
            btnRefresh = new Button { Text = "تحديث", Size = new Size(120, 40), Font = new Font("Segoe UI", 10), BackColor = Color.Gainsboro, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += new EventHandler(btnRefresh_Click);
            btnCancel = new Button { Text = "إلغاء", Size = new Size(120, 40), Font = new Font("Segoe UI", 10), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += new EventHandler(btnCancel_Click);
            buttonPanel.Controls.AddRange(new Control[] { btnAddInvoice, btnUpdate, btnDelete, btnCancel, btnRefresh });

            inputPanel.Controls.AddRange(new Control[] { lblInputTitle, cmbOrderID, dtpInvoiceDate, dtpDueDate, txtAmount, cmbStatus, dtpPaymentDate, buttonPanel });

            mainLayout.Controls.Add(gridPanel, 0, 0);
            mainLayout.Controls.Add(inputPanel, 0, 1);
            this.Controls.Add(mainLayout);
            this.Load += new EventHandler(InvoicesControl_Load);
        }

        #region Helper Methods
        private Label CreateLabel(string text, int x, int y) => new Label { Text = text, Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 9F) };
        private TextBox CreateTextBox(int x, int y, int width = 220) => new TextBox { Location = new Point(x, y), Size = new Size(width, 25), Font = new Font("Segoe UI", 9F) };
        private ComboBox CreateComboBox(int x, int y, int width = 220) => new ComboBox { Location = new Point(x, y), Size = new Size(width, 25), Font = new Font("Segoe UI", 9F), DropDownStyle = ComboBoxStyle.DropDownList };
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
        private void InvoicesControl_Load(object sender, EventArgs e)
        {
            PopulateComboBoxes();
            SwitchToAddMode();
            LoadInvoices();
        }

        private void PopulateComboBoxes()
        {
            cmbOrderID.DataSource = dbManager.GetOrders();
            cmbOrderID.DisplayMember = "OrderID";
            cmbOrderID.ValueMember = "OrderID";
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new string[] { "مسودة", "مرسلة", "مدفوعة", "متأخرة", "ملغاة" });
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvInvoices.DataSource = dbManager.SearchInvoices(txtSearch.Text);
            SetDataGridViewHeaders();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadInvoices();
        }

        private void dgvInvoices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedInvoiceId = Convert.ToInt32(dgvInvoices.Rows[e.RowIndex].Cells["InvoiceID"].Value);
                DataRow invoiceData = dbManager.GetInvoiceById(selectedInvoiceId);
                if (invoiceData != null)
                {
                    cmbOrderID.SelectedValue = Convert.ToInt32(invoiceData["OrderID"]);
                    dtpInvoiceDate.Value = Convert.ToDateTime(invoiceData["InvoiceDate"]);
                    dtpDueDate.Value = Convert.ToDateTime(invoiceData["DueDate"]);
                    txtAmount.Text = invoiceData["Amount"].ToString();
                    cmbStatus.SelectedItem = invoiceData["Status"].ToString();

                    if (invoiceData["PaymentDate"] != DBNull.Value)
                    {
                        dtpPaymentDate.Checked = true;
                        dtpPaymentDate.Value = Convert.ToDateTime(invoiceData["PaymentDate"]);
                    }
                    else
                    {
                        dtpPaymentDate.Checked = false;
                    }
                    SwitchToEditMode();
                }
            }
        }

        private void SwitchToEditMode()
        {
            btnAddInvoice.Visible = false;
            btnUpdate.Visible = true;
            btnDelete.Visible = true;
            btnCancel.Visible = true;
        }

        private void SwitchToAddMode()
        {
            ClearInputFields();
            btnAddInvoice.Visible = true;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
            btnCancel.Visible = false;
            selectedInvoiceId = -1;
            dgvInvoices.ClearSelection();
        }

        private void btnRefresh_Click(object sender, EventArgs e) { SwitchToAddMode(); LoadInvoices(); }
        private void btnCancel_Click(object sender, EventArgs e) => SwitchToAddMode();

        private void btnAddInvoice_Click(object sender, EventArgs e)
        {
            if (cmbOrderID.SelectedValue == null || string.IsNullOrWhiteSpace(txtAmount.Text) || cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("يرجى تحديد معرف الطلب، وإدخال المبلغ، وتحديد الحالة.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            if (!decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("يرجى إدخال مبلغ صحيح.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            DateTime? paymentDate = dtpPaymentDate.Checked ? (DateTime?)dtpPaymentDate.Value : null;

            dbManager.AddInvoice(Convert.ToInt32(cmbOrderID.SelectedValue), dtpInvoiceDate.Value, dtpDueDate.Value, paymentDate, amount, cmbStatus.SelectedItem.ToString());
            SwitchToAddMode();
            LoadInvoices();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedInvoiceId == -1) return;

            if (cmbOrderID.SelectedValue == null || string.IsNullOrWhiteSpace(txtAmount.Text) || cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("يرجى تعبئة جميع الحقول المطلوبة.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            if (!decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("يرجى إدخال مبلغ صحيح.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            DateTime? paymentDate = dtpPaymentDate.Checked ? (DateTime?)dtpPaymentDate.Value : null;

            bool success = dbManager.UpdateInvoice(selectedInvoiceId, Convert.ToInt32(cmbOrderID.SelectedValue), dtpInvoiceDate.Value, dtpDueDate.Value, paymentDate, amount, cmbStatus.SelectedItem.ToString());

            if (success)
            {
                MessageBox.Show("تم تحديث الفاتورة بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                SwitchToAddMode();
                LoadInvoices();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedInvoiceId == -1) return;

            string message = $"هل أنت متأكد من رغبتك في حذف الفاتورة رقم {selectedInvoiceId}؟";
            DialogResult confirm = MessageBox.Show(message, "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            if (confirm == DialogResult.Yes)
            {
                bool success = dbManager.DeleteRecord(selectedInvoiceId, "Invoices", "InvoiceID");
                if (success)
                {
                    MessageBox.Show("تم حذف الفاتورة بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                    SwitchToAddMode();
                    LoadInvoices();
                }
            }
        }

        private void LoadInvoices()
        {
            dgvInvoices.DataSource = dbManager.GetInvoices();
            SetDataGridViewHeaders();
        }

        private void ClearInputFields()
        {
            cmbOrderID.SelectedIndex = -1;
            dtpInvoiceDate.Value = DateTime.Now;
            dtpDueDate.Value = DateTime.Now.AddDays(30);
            dtpPaymentDate.Checked = false;
            txtAmount.Clear();
            cmbStatus.SelectedIndex = 0;
        }

        private void SetDataGridViewHeaders()
        {
            if (dgvInvoices.DataSource == null) return;
            var columnHeaders = new Dictionary<string, string>
            {
                { "InvoiceID", "معرف الفاتورة" },
                { "OrderID", "معرف الطلب" },
                { "InvoiceDate", "تاريخ الفاتورة" },
                { "DueDate", "تاريخ الاستحقاق" },
                { "PaymentDate", "تاريخ الدفع" },
                { "Amount", "المبلغ" },
                { "Status", "الحالة" }
            };
            foreach (DataGridViewColumn column in dgvInvoices.Columns)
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