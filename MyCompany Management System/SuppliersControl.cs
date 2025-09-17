using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MyCompany_Management_System
{
    public partial class SuppliersControl : UserControl
    {
        private TextBox txtSupplierName, txtContactName, txtEmail, txtPhone, txtAddress, txtSearch;
        private PictureBox picLogoImage;
        private Button btnBrowseImage, btnAddSupplier, btnRefresh, btnUpdate, btnDelete, btnCancel, btnClearSearch;
        private DataGridView dgvSuppliers;
        private DatabaseManager dbManager;
        private byte[] selectedImageBytes = null;
        private int selectedSupplierId = -1;

        public SuppliersControl()
        {
            this.BackColor = Color.FromArgb(210, 232, 227);
            this.RightToLeft = RightToLeft.Yes; // Enable RTL for the entire control
            dbManager = new DatabaseManager();

            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 20, 20, 10) };
            var lblGridTitle = new Label { Text = "الموردون الحاليون", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            var searchPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45, Padding = new Padding(0, 5, 0, 5), FlowDirection = FlowDirection.LeftToRight };
            txtSearch = new TextBox { Name = "txtSearch", Font = new Font("Segoe UI", 10), Width = 250, Height = 35, Margin = new Padding(0, 5, 0, 0) };
            txtSearch.TextChanged += new EventHandler(txtSearch_TextChanged);
            btnClearSearch = new Button { Text = "مسح", Font = new Font("Segoe UI", 10), Height = 35, Margin = new Padding(5, 1, 0, 0) };
            btnClearSearch.Click += new EventHandler(btnClearSearch_Click);
            searchPanel.Controls.AddRange(new Control[] { txtSearch, btnClearSearch });

            dgvSuppliers = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true, RowTemplate = { Height = 40 }, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ScrollBars = ScrollBars.Both, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            dgvSuppliers.CellClick += new DataGridViewCellEventHandler(dgvSuppliers_CellClick);
            StyleDataGridView(dgvSuppliers);

            gridPanel.Controls.Add(dgvSuppliers);
            gridPanel.Controls.Add(searchPanel);
            gridPanel.Controls.Add(lblGridTitle);

            var inputPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 10, 20, 20), BackColor = Color.White };
            var lblInputTitle = new Label { Text = "تفاصيل المورد", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            picLogoImage = new PictureBox { Location = new Point(20, 50), Size = new Size(100, 100), BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Gainsboro };
            btnBrowseImage = new Button { Text = "استعراض...", Location = new Point(20, 155), Size = new Size(100, 30), Font = new Font("Segoe UI", 9F) };
            btnBrowseImage.Click += new EventHandler(btnBrowseImage_Click);

            int col1_label_x = 150;
            int col1_input_x = col1_label_x + 110;
            int row_start_y = 50;
            int row_spacing = 38;
            inputPanel.Controls.Add(CreateLabel("اسم المورد:", col1_label_x, row_start_y));
            txtSupplierName = CreateTextBox(col1_input_x, row_start_y);
            inputPanel.Controls.Add(txtSupplierName);
            inputPanel.Controls.Add(CreateLabel("اسم جهة الاتصال:", col1_label_x, row_start_y + row_spacing));
            txtContactName = CreateTextBox(col1_input_x, row_start_y + row_spacing);
            inputPanel.Controls.Add(txtContactName);
            inputPanel.Controls.Add(CreateLabel("البريد الإلكتروني:", col1_label_x, row_start_y + 2 * row_spacing));
            txtEmail = CreateTextBox(col1_input_x, row_start_y + 2 * row_spacing);
            inputPanel.Controls.Add(txtEmail);
            int col2_label_x = col1_input_x + 220;
            int col2_input_x = col2_label_x + 70;
            inputPanel.Controls.Add(CreateLabel("الهاتف:", col2_label_x, row_start_y));
            txtPhone = CreateTextBox(col2_input_x, row_start_y);
            inputPanel.Controls.Add(txtPhone);
            inputPanel.Controls.Add(CreateLabel("العنوان:", col2_label_x, row_start_y + row_spacing));
            txtAddress = new TextBox { Location = new Point(col2_input_x, row_start_y + row_spacing), Size = new Size(180, 58), Font = new Font("Segoe UI", 9F), Multiline = true };
            inputPanel.Controls.Add(txtAddress);

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.LeftToRight, Height = 60, Padding = new Padding(0, 0, 5, 0) };
            btnAddSupplier = CreateStyledButton("إضافة مورد", Color.FromArgb(70, 115, 115), btnAddSupplier_Click);
            btnUpdate = CreateStyledButton("تحديث", Color.FromArgb(70, 115, 115), btnUpdate_Click);
            btnDelete = CreateStyledButton("حذف", Color.FromArgb(220, 53, 69), btnDelete_Click);
            btnRefresh = new Button { Text = "تحديث", Size = new Size(120, 40), Font = new Font("Segoe UI", 10), BackColor = Color.Gainsboro, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += new EventHandler(btnRefresh_Click);
            btnCancel = new Button { Text = "إلغاء", Size = new Size(120, 40), Font = new Font("Segoe UI", 10), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += new EventHandler(btnCancel_Click);
            buttonPanel.Controls.AddRange(new Control[] { btnAddSupplier, btnUpdate, btnDelete, btnCancel, btnRefresh });

            inputPanel.Controls.AddRange(new Control[] { lblInputTitle, picLogoImage, btnBrowseImage, buttonPanel });

            mainLayout.Controls.Add(gridPanel, 0, 0);
            mainLayout.Controls.Add(inputPanel, 0, 1);
            this.Controls.Add(mainLayout);
            this.Load += new EventHandler(SuppliersControl_Load);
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
        private void SuppliersControl_Load(object sender, EventArgs e) { SwitchToAddMode(); LoadSuppliers(); }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvSuppliers.DataSource = dbManager.SearchSuppliers(txtSearch.Text);
            SetDataGridViewHeaders();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadSuppliers();
        }

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picLogoImage.Image = new Bitmap(ofd.FileName);
                    selectedImageBytes = File.ReadAllBytes(ofd.FileName);
                }
            }
        }

        private void SwitchToAddMode()
        {
            ClearInputFields();
            btnAddSupplier.Visible = true;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
            btnCancel.Visible = false;
            selectedSupplierId = -1;
            dgvSuppliers.ClearSelection();
        }

        private void SwitchToEditMode()
        {
            btnAddSupplier.Visible = false;
            btnUpdate.Visible = true;
            btnDelete.Visible = true;
            btnCancel.Visible = true;
        }

        private void btnRefresh_Click(object sender, EventArgs e) { SwitchToAddMode(); LoadSuppliers(); }
        private void btnCancel_Click(object sender, EventArgs e) => SwitchToAddMode();

        private void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedSupplierId = Convert.ToInt32(dgvSuppliers.Rows[e.RowIndex].Cells["SupplierID"].Value);
                DataRow supplierData = dbManager.GetSupplierById(selectedSupplierId);
                if (supplierData != null)
                {
                    txtSupplierName.Text = supplierData["SupplierName"].ToString();
                    txtContactName.Text = supplierData["ContactName"].ToString();
                    txtEmail.Text = supplierData["Email"].ToString();
                    txtPhone.Text = supplierData["PhoneNumber"].ToString();
                    txtAddress.Text = supplierData["Address"].ToString();
                    if (supplierData["LogoImage"] != DBNull.Value)
                    {
                        selectedImageBytes = (byte[])supplierData["LogoImage"];
                        using (var ms = new MemoryStream(selectedImageBytes))
                        {
                            picLogoImage.Image = Image.FromStream(ms);
                        }
                    }
                    else
                    {
                        picLogoImage.Image = null;
                        selectedImageBytes = null;
                    }
                    SwitchToEditMode();
                }
            }
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSupplierName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم المورد.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            string email = txtEmail.Text;
            if (!string.IsNullOrWhiteSpace(email) && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("يرجى إدخال عنوان بريد إلكتروني صالح.", "صيغة بريد إلكتروني غير صالحة", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            dbManager.AddSupplier(txtSupplierName.Text, txtContactName.Text, email, txtPhone.Text, txtAddress.Text, selectedImageBytes);
            SwitchToAddMode();
            LoadSuppliers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedSupplierId == -1) return;
            if (string.IsNullOrWhiteSpace(txtSupplierName.Text))
            {
                MessageBox.Show("لا يمكن أن يكون اسم المورد فارغًا.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            string email = txtEmail.Text;
            if (!string.IsNullOrWhiteSpace(email) && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("يرجى إدخال عنوان بريد إلكتروني صالح.", "صيغة بريد إلكتروني غير صالحة", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            bool success = dbManager.UpdateSupplier(selectedSupplierId, txtSupplierName.Text, txtContactName.Text, email, txtPhone.Text, txtAddress.Text, selectedImageBytes);
            if (success)
            {
                MessageBox.Show("تم تحديث المورد بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                SwitchToAddMode();
                LoadSuppliers();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedSupplierId == -1) return;
            string message = $"هل أنت متأكد من رغبتك في حذف المورد '{txtSupplierName.Text}'؟";
            DialogResult confirm = MessageBox.Show(message, "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            if (confirm == DialogResult.Yes)
            {
                bool success = dbManager.DeleteRecord(selectedSupplierId, "Suppliers", "SupplierID");
                if (success)
                {
                    MessageBox.Show("تم حذف المورد بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                    SwitchToAddMode();
                    LoadSuppliers();
                }
            }
        }

        private void LoadSuppliers()
        {
            dgvSuppliers.DataSource = dbManager.GetSuppliers();
            SetDataGridViewHeaders();
        }

        private void ClearInputFields()
        {
            txtSupplierName.Clear();
            txtContactName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            picLogoImage.Image = null;
            selectedImageBytes = null;
        }

        private void SetDataGridViewHeaders()
        {
            if (dgvSuppliers.DataSource == null) return;
            var columnHeaders = new Dictionary<string, string>
            {
                { "SupplierID", "المعرف" },
                { "LogoImage", "الشعار" },
                { "SupplierName", "اسم المورد" },
                { "ContactName", "اسم جهة الاتصال" },
                { "Email", "البريد الإلكتروني" },
                { "PhoneNumber", "الهاتف" },
                { "Address", "العنوان" }
            };
            foreach (DataGridViewColumn column in dgvSuppliers.Columns)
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