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
            this.RightToLeft = RightToLeft.Yes; // Enable RTL for the entire control
            dbManager = new DatabaseManager();

            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 20, 20, 10) };
            var lblGridTitle = new Label { Text = "العملاء الحاليين", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            // --- Search Bar Panel ---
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

            picProfileImage = new PictureBox { Location = new Point(20, 50), Size = new Size(100, 100), BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Gainsboro };
            btnBrowseImage = new Button { Text = "استعراض...", Location = new Point(20, 155), Size = new Size(100, 30), Font = new Font("Segoe UI", 9F) };
            btnBrowseImage.Click += new EventHandler(btnBrowseImage_Click);

            int col1_label_x = 150;
            int col1_input_x = col1_label_x + 110;
            int row_start_y = 50;
            int row_spacing = 38;
            inputPanel.Controls.Add(CreateLabel("اسم العميل:", col1_label_x, row_start_y));
            txtCustomerName = CreateTextBox(col1_input_x, row_start_y);
            inputPanel.Controls.Add(txtCustomerName);
            inputPanel.Controls.Add(CreateLabel("اسم جهة الاتصال:", col1_label_x, row_start_y + row_spacing));
            txtContactName = CreateTextBox(col1_input_x, row_start_y + row_spacing);
            inputPanel.Controls.Add(txtContactName);
            inputPanel.Controls.Add(CreateLabel("البريد الإلكتروني:", col1_label_x, row_start_y + 2 * row_spacing));
            txtEmail = CreateTextBox(col1_input_x, row_start_y + 2 * row_spacing);
            inputPanel.Controls.Add(txtEmail);
            int col2_label_x = col1_input_x + 220;
            int col2_input_x = col2_label_x + 70;
            inputPanel.Controls.Add(CreateLabel("الهاتف:", col2_label_x, row_start_y));
            txtPhoneNumber = CreateTextBox(col2_input_x, row_start_y);
            inputPanel.Controls.Add(txtPhoneNumber);
            inputPanel.Controls.Add(CreateLabel("العنوان:", col2_label_x, row_start_y + row_spacing));
            txtAddress = new TextBox { Location = new Point(col2_input_x, row_start_y + row_spacing), Size = new Size(180, 58), Font = new Font("Segoe UI", 9F), Multiline = true };
            inputPanel.Controls.Add(txtAddress);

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

            inputPanel.Controls.AddRange(new Control[] { lblInputTitle, picProfileImage, btnBrowseImage, buttonPanel });

            mainLayout.Controls.Add(gridPanel, 0, 0);
            mainLayout.Controls.Add(inputPanel, 0, 1);
            this.Controls.Add(mainLayout);
            this.Load += new EventHandler(CustomersControl_Load);
        }

        #region Helper Methods
        private Label CreateLabel(string text, int x, int y) => new Label { Text = text, Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 9F) };
        private TextBox CreateTextBox(int x, int y, int width = 180) => new TextBox { Location = new Point(x, y), Size = new Size(width, 25), Font = new Font("Segoe UI", 9F) };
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
            SetDataGridViewHeaders(); // Re-apply headers after search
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
            SetDataGridViewHeaders(); // Call the method to set headers in Arabic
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
            // A dictionary to map original column names to their Arabic translations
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