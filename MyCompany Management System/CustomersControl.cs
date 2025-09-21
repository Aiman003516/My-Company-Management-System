using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MyCompany_Management_System
{
    public partial class CustomersControl : UserControl
    {
        private TextBox txtCustomerName, txtContactName, txtEmail, txtPhoneNumber, txtAddress, txtSearch;
        private PictureBox picProfileImage;
        private Button btnBrowseImage, btnAddCustomer, btnRefresh, btnUpdate, btnDelete, btnCancel, btnClearSearch;
        private DataGridView dgvCustomers;
        private DatabaseManager dbManager;
        private byte[] selectedImageBytes = null;
        private int selectedCustomerId = -1;

        public CustomersControl()
        {
            this.BackColor = Color.FromArgb(210, 232, 227);
            this.RightToLeft = RightToLeft.Yes;
            dbManager = new DatabaseManager();

            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 20, 20, 10) };
            var lblGridTitle = new Label { Text = "العملاء الحاليين", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            var searchPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45, Padding = new Padding(0, 5, 0, 5), FlowDirection = FlowDirection.LeftToRight };
            txtSearch = new TextBox { Name = "txtSearch", Font = new Font("Segoe UI", 10), Width = 250, Height = 35, Margin = new Padding(0, 5, 0, 0) };
            txtSearch.TextChanged += new EventHandler(txtSearch_TextChanged);
            btnClearSearch = new Button { Text = "مسح", Font = new Font("Segoe UI", 10), Height = 35, Margin = new Padding(5, 1, 0, 0) };
            btnClearSearch.Click += new EventHandler(btnClearSearch_Click);
            searchPanel.Controls.AddRange(new Control[] { txtSearch, btnClearSearch });

            dgvCustomers = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true, RowTemplate = { Height = 40 }, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ScrollBars = ScrollBars.Both, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            dgvCustomers.CellClick += new DataGridViewCellEventHandler(dgvCustomers_CellClick);
            StyleDataGridView(dgvCustomers);

            gridPanel.Controls.Add(dgvCustomers);
            gridPanel.Controls.Add(searchPanel);
            gridPanel.Controls.Add(lblGridTitle);

            var inputPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 10, 20, 20), BackColor = Color.White };
            var lblInputTitle = new Label { Text = "تفاصيل العميل", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            var picturePanel = new Panel { Dock = DockStyle.Left, Width = 140 };
            picProfileImage = new PictureBox { Dock = DockStyle.Top, Height = 100, BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Gainsboro, Margin = new Padding(10, 0, 10, 5) };
            btnBrowseImage = new Button { Text = "استعراض...", Dock = DockStyle.Top, Height = 30, Font = new Font("Segoe UI", 9F), Margin = new Padding(10, 0, 10, 0) };
            btnBrowseImage.Click += new EventHandler(btnBrowseImage_Click);
            picturePanel.Controls.Add(btnBrowseImage);
            picturePanel.Controls.Add(picProfileImage);

            var fieldsTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 4 // 3 for controls, 1 for spacer
            };

            fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            fieldsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            txtCustomerName = CreateTextBox();
            txtContactName = CreateTextBox();
            txtEmail = CreateTextBox();
            txtPhoneNumber = CreateTextBox();
            txtAddress = new TextBox { Font = new Font("Segoe UI", 9F), Multiline = true, Dock = DockStyle.Fill };

            fieldsTable.Controls.Add(CreateAlignedLabel("اسم العميل:"), 0, 0);
            fieldsTable.Controls.Add(txtCustomerName, 1, 0);
            fieldsTable.Controls.Add(CreateAlignedLabel("الهاتف:"), 2, 0);
            fieldsTable.Controls.Add(txtPhoneNumber, 3, 0);

            fieldsTable.Controls.Add(CreateAlignedLabel("اسم جهة الاتصال:"), 0, 1);
            fieldsTable.Controls.Add(txtContactName, 1, 1);
            fieldsTable.Controls.Add(CreateAlignedLabel("العنوان:"), 2, 1);
            fieldsTable.Controls.Add(txtAddress, 3, 1);
            fieldsTable.SetRowSpan(txtAddress, 2); // Make address span two rows

            fieldsTable.Controls.Add(CreateAlignedLabel("البريد الإلكتروني:"), 0, 2);
            fieldsTable.Controls.Add(txtEmail, 1, 2);

            foreach (Control c in new Control[] { txtCustomerName, txtContactName, txtEmail, txtPhoneNumber })
            {
                c.Dock = DockStyle.Fill;
            }

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.LeftToRight, Height = 60, Padding = new Padding(0, 0, 5, 0) };
            btnAddCustomer = CreateStyledButton("إضافة عميل", Color.FromArgb(70, 115, 115), btnAddCustomer_Click);
            btnUpdate = CreateStyledButton("تحديث", Color.FromArgb(70, 115, 115), btnUpdate_Click);
            btnDelete = CreateStyledButton("حذف", Color.FromArgb(220, 53, 69), btnDelete_Click);
            btnRefresh = new Button { Text = "تحديث", Size = new Size(120, 40), Font = new Font("Segoe UI", 10), BackColor = Color.Gainsboro, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += new EventHandler(btnRefresh_Click);
            btnCancel = new Button { Text = "إلغاء", Size = new Size(120, 40), Font = new Font("Segoe UI", 10), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += new EventHandler(btnCancel_Click);
            buttonPanel.Controls.AddRange(new Control[] { btnAddCustomer, btnUpdate, btnDelete, btnCancel, btnRefresh });

            inputPanel.Controls.Add(fieldsTable);
            inputPanel.Controls.Add(picturePanel);
            inputPanel.Controls.Add(lblInputTitle);
            inputPanel.Controls.Add(buttonPanel);

            mainLayout.Controls.Add(gridPanel, 0, 0);
            mainLayout.Controls.Add(inputPanel, 0, 1);
            this.Controls.Add(mainLayout);
            this.Load += new EventHandler(CustomersControl_Load);
        }

        #region Helper Methods
        private Label CreateAlignedLabel(string text) => new Label { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9F) };
        private Label CreateLabel(string text, int x, int y) => CreateAlignedLabel(text);
        private TextBox CreateTextBox() => new TextBox { Font = new Font("Segoe UI", 9F) };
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
        private void CustomersControl_Load(object sender, EventArgs e) { SwitchToAddMode(); LoadCustomers(); }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvCustomers.DataSource = dbManager.SearchCustomers(txtSearch.Text);
            SetDataGridViewHeaders();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadCustomers();
        }

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picProfileImage.Image = new Bitmap(ofd.FileName);
                    selectedImageBytes = File.ReadAllBytes(ofd.FileName);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) { SwitchToAddMode(); LoadCustomers(); }
        private void btnCancel_Click(object sender, EventArgs e) => SwitchToAddMode();

        private void SwitchToEditMode()
        {
            btnAddCustomer.Visible = false;
            btnUpdate.Visible = true;
            btnDelete.Visible = true;
            btnCancel.Visible = true;
        }

        private void SwitchToAddMode()
        {
            ClearInputFields();
            btnAddCustomer.Visible = true;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
            btnCancel.Visible = false;
            selectedCustomerId = -1;
            dgvCustomers.ClearSelection();
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedCustomerId = Convert.ToInt32(dgvCustomers.Rows[e.RowIndex].Cells["CustomerID"].Value);
                DataRow customerData = dbManager.GetCustomerById(selectedCustomerId);
                if (customerData != null)
                {
                    txtCustomerName.Text = customerData["CustomerName"].ToString();
                    txtContactName.Text = customerData["ContactName"].ToString();
                    txtEmail.Text = customerData["Email"].ToString();
                    txtPhoneNumber.Text = customerData["PhoneNumber"].ToString();
                    txtAddress.Text = customerData["Address"].ToString();
                    if (customerData["ProfileImage"] != DBNull.Value)
                    {
                        selectedImageBytes = (byte[])customerData["ProfileImage"];
                        using (var ms = new MemoryStream(selectedImageBytes))
                        {
                            picProfileImage.Image = Image.FromStream(ms);
                        }
                    }
                    else
                    {
                        picProfileImage.Image = null;
                        selectedImageBytes = null;
                    }
                    SwitchToEditMode();
                }
            }
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("يرجى تعبئة اسم العميل.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            string email = txtEmail.Text;
            if (!string.IsNullOrWhiteSpace(email) && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("يرجى إدخال عنوان بريد إلكتروني صالح.", "صيغة بريد إلكتروني غير صالحة", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            dbManager.AddCustomer(txtCustomerName.Text, txtContactName.Text, email, txtPhoneNumber.Text, txtAddress.Text, selectedImageBytes);
            SwitchToAddMode();
            LoadCustomers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == -1)
            {
                MessageBox.Show("لم يتم تحديد أي عميل للتحديث.", "خطأ في الاختيار", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("لا يمكن أن يكون اسم العميل فارغًا.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            string email = txtEmail.Text;
            if (!string.IsNullOrWhiteSpace(email) && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("يرجى إدخال عنوان بريد إلكتروني صالح.", "صيغة بريد إلكتروني غير صالحة", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            bool success = dbManager.UpdateCustomer(
                selectedCustomerId,
                txtCustomerName.Text,
                txtContactName.Text,
                email,
                txtPhoneNumber.Text,
                txtAddress.Text,
                selectedImageBytes
            );
            if (success)
            {
                MessageBox.Show("تم تحديث العميل بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                SwitchToAddMode();
                LoadCustomers();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == -1)
            {
                MessageBox.Show("لم يتم تحديد أي عميل للحذف.", "خطأ في الاختيار", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            string message = $"هل أنت متأكد من أنك تريد حذف العميل '{txtCustomerName.Text}'؟";
            DialogResult confirm = MessageBox.Show(message, "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);

            if (confirm == DialogResult.Yes)
            {
                bool success = dbManager.DeleteRecord(selectedCustomerId, "Customers", "CustomerID");
                if (success)
                {
                    MessageBox.Show("تم حذف العميل بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                    SwitchToAddMode();
                    LoadCustomers();
                }
            }
        }

        private void LoadCustomers()
        {
            dgvCustomers.DataSource = dbManager.GetCustomers();
            SetDataGridViewHeaders();
        }

        private void ClearInputFields()
        {
            txtCustomerName.Clear();
            txtContactName.Clear();
            txtEmail.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();
            picProfileImage.Image = null;
            selectedImageBytes = null;
        }

        private void SetDataGridViewHeaders()
        {
            var columnHeaders = new Dictionary<string, string>
            {
                { "CustomerID", "المعرف" },
                { "ProfileImage", "الصورة" },
                { "CustomerName", "اسم العميل" },
                { "ContactName", "اسم جهة الاتصال" },
                { "Email", "البريد الإلكتروني" },
                { "PhoneNumber", "رقم الهاتف" },
                { "Address", "العنوان" }
            };

            foreach (DataGridViewColumn column in dgvCustomers.Columns)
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