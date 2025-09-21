using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MyCompany_Management_System
{
    public partial class ProductsControl : UserControl
    {
        private TextBox txtProductName, txtDescription, txtPrice, txtSearch;
        private ComboBox cmbCategory, cmbSupplierID;
        private NumericUpDown numStockQuantity;
        private PictureBox picProductImage;
        private Button btnBrowseImage, btnAddProduct, btnRefresh, btnUpdate, btnDelete, btnCancel, btnClearSearch;
        private DataGridView dgvProducts;
        private DatabaseManager dbManager;
        private byte[] selectedImageBytes = null;
        private int selectedProductId = -1;

        public ProductsControl()
        {
            this.BackColor = Color.FromArgb(210, 232, 227);
            this.RightToLeft = RightToLeft.Yes;
            dbManager = new DatabaseManager();

            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 20, 20, 10) };
            var lblGridTitle = new Label { Text = "المنتجات الحالية", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            var searchPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45, Padding = new Padding(0, 5, 0, 5), FlowDirection = FlowDirection.LeftToRight };
            txtSearch = new TextBox { Name = "txtSearch", Font = new Font("Segoe UI", 10), Width = 250, Height = 35, Margin = new Padding(0, 5, 0, 0) };
            txtSearch.TextChanged += new EventHandler(txtSearch_TextChanged);
            btnClearSearch = new Button { Text = "مسح", Font = new Font("Segoe UI", 10), Height = 35, Margin = new Padding(5, 1, 0, 0) };
            btnClearSearch.Click += new EventHandler(btnClearSearch_Click);
            searchPanel.Controls.AddRange(new Control[] { txtSearch, btnClearSearch });

            dgvProducts = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true, RowTemplate = { Height = 40 }, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ScrollBars = ScrollBars.Both, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            dgvProducts.CellClick += new DataGridViewCellEventHandler(dgvProducts_CellClick);
            StyleDataGridView(dgvProducts);

            gridPanel.Controls.Add(dgvProducts);
            gridPanel.Controls.Add(searchPanel);
            gridPanel.Controls.Add(lblGridTitle);

            var inputPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 10, 20, 20), BackColor = Color.White };
            var lblInputTitle = new Label { Text = "تفاصيل المنتج", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            var picturePanel = new Panel { Dock = DockStyle.Left, Width = 140 };
            picProductImage = new PictureBox { Dock = DockStyle.Top, Height = 100, BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Gainsboro, Margin = new Padding(10, 0, 10, 5) };
            btnBrowseImage = new Button { Text = "استعراض...", Dock = DockStyle.Top, Height = 30, Font = new Font("Segoe UI", 9F), Margin = new Padding(10, 0, 10, 0) };
            btnBrowseImage.Click += new EventHandler(btnBrowseImage_Click);
            picturePanel.Controls.Add(btnBrowseImage);
            picturePanel.Controls.Add(picProductImage);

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

            txtProductName = CreateTextBox();
            cmbCategory = CreateComboBox();
            txtDescription = new TextBox { Font = new Font("Segoe UI", 9F), Multiline = true, Dock = DockStyle.Fill };
            cmbSupplierID = CreateComboBox();
            txtPrice = CreateTextBox();
            numStockQuantity = new NumericUpDown { Font = new Font("Segoe UI", 9F), Maximum = 10000, Dock = DockStyle.Fill };

            fieldsTable.Controls.Add(CreateAlignedLabel("اسم المنتج:"), 0, 0);
            fieldsTable.Controls.Add(txtProductName, 1, 0);
            fieldsTable.Controls.Add(CreateAlignedLabel("المورد:"), 2, 0);
            fieldsTable.Controls.Add(cmbSupplierID, 3, 0);

            fieldsTable.Controls.Add(CreateAlignedLabel("الفئة:"), 0, 1);
            fieldsTable.Controls.Add(cmbCategory, 1, 1);
            fieldsTable.Controls.Add(CreateAlignedLabel("السعر:"), 2, 1);
            fieldsTable.Controls.Add(txtPrice, 3, 1);

            fieldsTable.Controls.Add(CreateAlignedLabel("الوصف:"), 0, 2);
            fieldsTable.Controls.Add(txtDescription, 1, 2);
            fieldsTable.Controls.Add(CreateAlignedLabel("المخزون:"), 2, 2);
            fieldsTable.Controls.Add(numStockQuantity, 3, 2);

            foreach (Control c in new Control[] { txtProductName, cmbCategory, cmbSupplierID, txtPrice })
            {
                c.Dock = DockStyle.Fill;
            }

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.LeftToRight, Height = 60, Padding = new Padding(0, 0, 5, 0) };
            btnAddProduct = CreateStyledButton("إضافة منتج", Color.FromArgb(70, 115, 115), btnAddProduct_Click);
            btnUpdate = CreateStyledButton("تحديث", Color.FromArgb(70, 115, 115), btnUpdate_Click);
            btnDelete = CreateStyledButton("حذف", Color.FromArgb(220, 53, 69), btnDelete_Click);
            btnRefresh = new Button { Text = "تحديث", Size = new Size(120, 40), Font = new Font("Segoe UI", 10), BackColor = Color.Gainsboro, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += new EventHandler(btnRefresh_Click);
            btnCancel = new Button { Text = "إلغاء", Size = new Size(120, 40), Font = new Font("Segoe UI", 10), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += new EventHandler(btnCancel_Click);
            buttonPanel.Controls.AddRange(new Control[] { btnAddProduct, btnUpdate, btnDelete, btnCancel, btnRefresh });

            inputPanel.Controls.Add(fieldsTable);
            inputPanel.Controls.Add(picturePanel);
            inputPanel.Controls.Add(lblInputTitle);
            inputPanel.Controls.Add(buttonPanel);

            mainLayout.Controls.Add(gridPanel, 0, 0);
            mainLayout.Controls.Add(inputPanel, 0, 1);
            this.Controls.Add(mainLayout);
            this.Load += new EventHandler(ProductsControl_Load);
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
        private void ProductsControl_Load(object sender, EventArgs e)
        {
            PopulateComboBoxes();
            SwitchToAddMode();
            LoadProducts();
        }

        private void PopulateComboBoxes()
        {
            cmbSupplierID.DataSource = dbManager.GetSuppliers();
            cmbSupplierID.DisplayMember = "SupplierName";
            cmbSupplierID.ValueMember = "SupplierID";
            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(new string[] { "أجهزة", "برامج", "لوازم مكتبية", "إلكترونيات" });
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvProducts.DataSource = dbManager.SearchProducts(txtSearch.Text);
            SetDataGridViewHeaders();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadProducts();
        }

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picProductImage.Image = new Bitmap(ofd.FileName);
                    selectedImageBytes = File.ReadAllBytes(ofd.FileName);
                }
            }
        }

        private void SwitchToAddMode()
        {
            ClearInputFields();
            btnAddProduct.Visible = true;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
            btnCancel.Visible = false;
            selectedProductId = -1;
            dgvProducts.ClearSelection();
        }

        private void SwitchToEditMode()
        {
            btnAddProduct.Visible = false;
            btnUpdate.Visible = true;
            btnDelete.Visible = true;
            btnCancel.Visible = true;
        }

        private void btnRefresh_Click(object sender, EventArgs e) { SwitchToAddMode(); LoadProducts(); }
        private void btnCancel_Click(object sender, EventArgs e) => SwitchToAddMode();

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedProductId = Convert.ToInt32(dgvProducts.Rows[e.RowIndex].Cells["ProductID"].Value);
                DataRow productData = dbManager.GetProductById(selectedProductId);
                if (productData != null)
                {
                    txtProductName.Text = productData["ProductName"].ToString();
                    cmbCategory.SelectedItem = productData["Category"].ToString();
                    txtDescription.Text = productData["Description"].ToString();
                    cmbSupplierID.SelectedValue = productData["SupplierID"];
                    txtPrice.Text = productData["Price"].ToString();
                    numStockQuantity.Value = Convert.ToDecimal(productData["StockQuantity"]);
                    if (productData["ProductImage"] != DBNull.Value)
                    {
                        selectedImageBytes = (byte[])productData["ProductImage"];
                        using (var ms = new MemoryStream(selectedImageBytes))
                        {
                            picProductImage.Image = Image.FromStream(ms);
                        }
                    }
                    else
                    {
                        picProductImage.Image = null;
                        selectedImageBytes = null;
                    }
                    SwitchToEditMode();
                }
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text) || cmbSupplierID.SelectedValue == null || cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("يرجى تعبئة اسم المنتج والفئة والمورد.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("يرجى إدخال سعر صحيح.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            dbManager.AddProduct(txtProductName.Text, cmbCategory.SelectedItem.ToString(), txtDescription.Text, (int)cmbSupplierID.SelectedValue, price, (int)numStockQuantity.Value, selectedImageBytes);
            SwitchToAddMode();
            LoadProducts();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProductId == -1) return;
            if (string.IsNullOrWhiteSpace(txtProductName.Text) || cmbSupplierID.SelectedValue == null || cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("يرجى تعبئة اسم المنتج والفئة والمورد.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("يرجى إدخال سعر صحيح.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            bool success = dbManager.UpdateProduct(selectedProductId, txtProductName.Text, cmbCategory.SelectedItem.ToString(), txtDescription.Text, (int)cmbSupplierID.SelectedValue, price, (int)numStockQuantity.Value, selectedImageBytes);
            if (success)
            {
                MessageBox.Show("تم تحديث المنتج بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                SwitchToAddMode();
                LoadProducts();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductId == -1) return;
            string message = $"هل أنت متأكد من رغبتك في حذف المنتج '{txtProductName.Text}'؟";
            DialogResult confirm = MessageBox.Show(message, "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            if (confirm == DialogResult.Yes)
            {
                bool success = dbManager.DeleteRecord(selectedProductId, "Products", "ProductID");
                if (success)
                {
                    MessageBox.Show("تم حذف المنتج بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                    SwitchToAddMode();
                    LoadProducts();
                }
            }
        }

        private void LoadProducts()
        {
            dgvProducts.DataSource = dbManager.GetProducts();
            SetDataGridViewHeaders();
        }

        private void ClearInputFields()
        {
            txtProductName.Clear();
            cmbCategory.SelectedIndex = -1;
            txtDescription.Clear();
            cmbSupplierID.SelectedIndex = -1;
            txtPrice.Clear();
            numStockQuantity.Value = 0;
            picProductImage.Image = null;
            selectedImageBytes = null;
        }

        private void SetDataGridViewHeaders()
        {
            if (dgvProducts.DataSource == null) return;
            var columnHeaders = new Dictionary<string, string>
            {
                { "ProductID", "معرف المنتج" },
                { "ProductImage", "صورة المنتج" },
                { "ProductName", "اسم المنتج" },
                { "Category", "الفئة" },
                { "Description", "الوصف" },
                { "SupplierID", "معرف المورد" },
                { "Price", "السعر" },
                { "StockQuantity", "كمية المخزون" }
            };
            foreach (DataGridViewColumn column in dgvProducts.Columns)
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