using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace MyCompany_Management_System
{
    public partial class DepartmentsControl : UserControl
    {
        private TextBox txtDepartmentName, txtSearch;
        private ComboBox cmbManagerID, cmbLocation;
        private Button btnAddDepartment, btnRefresh, btnUpdate, btnDelete, btnCancel, btnClearSearch;
        private DataGridView dgvDepartments;
        private DatabaseManager dbManager;
        private int selectedDepartmentId = -1;

        public DepartmentsControl()
        {
            this.BackColor = Color.FromArgb(210, 232, 227);
            this.RightToLeft = RightToLeft.Yes;
            dbManager = new DatabaseManager();

            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));

            var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 20, 20, 10) };
            var lblGridTitle = new Label { Text = "الأقسام الحالية", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            var searchPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45, Padding = new Padding(0, 5, 0, 5), FlowDirection = FlowDirection.LeftToRight };
            txtSearch = new TextBox { Name = "txtSearch", Font = new Font("Segoe UI", 10), Width = 250, Height = 35, Margin = new Padding(0, 5, 0, 0) };
            txtSearch.TextChanged += new EventHandler(txtSearch_TextChanged);
            btnClearSearch = new Button { Text = "مسح", Font = new Font("Segoe UI", 10), Height = 35, Margin = new Padding(5, 1, 0, 0) };
            btnClearSearch.Click += new EventHandler(btnClearSearch_Click);
            searchPanel.Controls.AddRange(new Control[] { txtSearch, btnClearSearch });

            dgvDepartments = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ScrollBars = ScrollBars.Both, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            dgvDepartments.CellClick += new DataGridViewCellEventHandler(dgvDepartments_CellClick);
            StyleDataGridView(dgvDepartments);

            gridPanel.Controls.Add(dgvDepartments);
            gridPanel.Controls.Add(searchPanel);
            gridPanel.Controls.Add(lblGridTitle);

            var inputPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 10, 20, 20), BackColor = Color.White };
            var lblInputTitle = new Label { Text = "تفاصيل القسم", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            // --- START: New TableLayoutPanel for inputs ---
            var fieldsTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4 // 3 rows for controls, 1 for spacer
            };

            fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F)); // Column for labels
            fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));  // Column for inputs
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Row 0
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Row 1
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Row 2
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // Spacer row

            txtDepartmentName = CreateTextBox();
            cmbManagerID = CreateComboBox();
            cmbLocation = CreateComboBox();

            // Add controls to the table grid
            fieldsTable.Controls.Add(CreateAlignedLabel("اسم القسم:"), 0, 0);
            fieldsTable.Controls.Add(txtDepartmentName, 1, 0);

            fieldsTable.Controls.Add(CreateAlignedLabel("المدير:"), 0, 1);
            fieldsTable.Controls.Add(cmbManagerID, 1, 1);

            fieldsTable.Controls.Add(CreateAlignedLabel("الموقع:"), 0, 2);
            fieldsTable.Controls.Add(cmbLocation, 1, 2);

            foreach (Control c in new Control[] { txtDepartmentName, cmbManagerID, cmbLocation })
            {
                c.Dock = DockStyle.Fill;
            }
            // --- END: New TableLayoutPanel for inputs ---

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.LeftToRight, Height = 60, Padding = new Padding(0, 0, 5, 0) };
            btnAddDepartment = CreateStyledButton("إضافة قسم", Color.FromArgb(70, 115, 115), btnAddDepartment_Click);
            btnUpdate = CreateStyledButton("تحديث", Color.FromArgb(70, 115, 115), btnUpdate_Click);
            btnDelete = CreateStyledButton("حذف", Color.FromArgb(220, 53, 69), btnDelete_Click);
            btnCancel = new Button { Text = "إلغاء", Size = new Size(120, 40), Font = new Font("Segoe UI", 10), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += new EventHandler(btnCancel_Click);
            btnRefresh = new Button { Text = "تحديث", Size = new Size(120, 40), Font = new Font("Segoe UI", 10), BackColor = Color.Gainsboro, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += new EventHandler(btnRefresh_Click);
            buttonPanel.Controls.AddRange(new Control[] { btnAddDepartment, btnUpdate, btnDelete, btnCancel, btnRefresh });

            inputPanel.Controls.Add(fieldsTable); // Add the new table
            inputPanel.Controls.Add(lblInputTitle);
            inputPanel.Controls.Add(buttonPanel);

            mainLayout.Controls.AddRange(new Control[] { gridPanel, inputPanel });
            this.Controls.Add(mainLayout);
            this.Load += new EventHandler(DepartmentsControl_Load);
        }

        #region Helper Methods and Events
        private Label CreateAlignedLabel(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 9F)
            };
        }
        private Label CreateLabel(string text, int x, int y) { return CreateAlignedLabel(text); }
        private TextBox CreateTextBox() { return new TextBox { Font = new Font("Segoe UI", 9F) }; }
        private ComboBox CreateComboBox() { return new ComboBox { Font = new Font("Segoe UI", 9F), DropDownStyle = ComboBoxStyle.DropDownList }; }
        private Button CreateStyledButton(string text, Color color, EventHandler onClick) { var button = new Button { Text = text, Size = new Size(150, 40), Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) }; button.FlatAppearance.BorderSize = 0; button.Click += onClick; return button; }
        private void StyleDataGridView(DataGridView dgv) { dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 61, 62); dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold); dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; dgv.EnableHeadersVisualStyles = false; dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F); dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 115, 115); dgv.DefaultCellStyle.SelectionForeColor = Color.White; dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249); dgv.GridColor = Color.Gainsboro; }

        private void DepartmentsControl_Load(object sender, EventArgs e) { SwitchToAddMode(); LoadDepartments(); PopulateComboBoxes(); }
        private void PopulateComboBoxes() { DataTable dt = dbManager.GetEmployees(); if (dt != null) { dt.Columns.Add("FullName", typeof(string), "FirstName + ' ' + LastName"); cmbManagerID.DataSource = dt; cmbManagerID.DisplayMember = "FullName"; cmbManagerID.ValueMember = "EmployeeID"; } cmbManagerID.SelectedIndex = -1; cmbLocation.Items.AddRange(new string[] { "المقر الرئيسي", "مبنى أ", "مبنى ب", "عن بعد", "الحرم الغربي" }); cmbLocation.SelectedIndex = -1; }
        private void btnRefresh_Click(object sender, EventArgs e) { SwitchToAddMode(); LoadDepartments(); }
        private void btnCancel_Click(object sender, EventArgs e) { SwitchToAddMode(); }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvDepartments.DataSource = dbManager.SearchDepartments(txtSearch.Text);
            SetDataGridViewHeaders();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadDepartments();
        }

        private void SwitchToEditMode() { btnAddDepartment.Visible = false; btnUpdate.Visible = true; btnDelete.Visible = true; btnCancel.Visible = true; }
        private void SwitchToAddMode() { ClearInputFields(); btnAddDepartment.Visible = true; btnUpdate.Visible = false; btnDelete.Visible = false; btnCancel.Visible = false; selectedDepartmentId = -1; dgvDepartments.ClearSelection(); }

        private void dgvDepartments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedDepartmentId = Convert.ToInt32(dgvDepartments.Rows[e.RowIndex].Cells["DepartmentID"].Value);
                DataRow deptData = dbManager.GetDepartmentById(selectedDepartmentId);
                if (deptData != null)
                {
                    txtDepartmentName.Text = deptData["DepartmentName"].ToString();
                    cmbLocation.SelectedItem = deptData["Location"].ToString();
                    if (deptData["ManagerID"] != DBNull.Value) { cmbManagerID.SelectedValue = deptData["ManagerID"]; } else { cmbManagerID.SelectedIndex = -1; }
                    SwitchToEditMode();
                }
            }
        }

        private void btnAddDepartment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDepartmentName.Text) || cmbLocation.SelectedItem == null) { MessageBox.Show("يرجى إدخال اسم القسم واختيار الموقع.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign); return; }
            int? managerId = null;
            if (cmbManagerID.SelectedValue != null) { managerId = Convert.ToInt32(cmbManagerID.SelectedValue); }
            dbManager.AddDepartment(txtDepartmentName.Text, managerId, cmbLocation.SelectedItem.ToString());
            ClearInputFields(); LoadDepartments();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedDepartmentId == -1) return;
            if (string.IsNullOrWhiteSpace(txtDepartmentName.Text) || cmbLocation.SelectedItem == null) { MessageBox.Show("يرجى إدخال اسم القسم واختيار الموقع.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign); return; }
            int? managerId = null;
            if (cmbManagerID.SelectedValue != null) { managerId = Convert.ToInt32(cmbManagerID.SelectedValue); }
            if (dbManager.UpdateDepartment(selectedDepartmentId, txtDepartmentName.Text, managerId, cmbLocation.SelectedItem.ToString())) { MessageBox.Show("تم تحديث القسم بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign); SwitchToAddMode(); LoadDepartments(); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedDepartmentId == -1) return;
            var confirmResult = MessageBox.Show("هل أنت متأكد أنك تريد حذف هذا القسم؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            if (confirmResult == DialogResult.Yes)
            {
                if (dbManager.DeleteRecord(selectedDepartmentId, "Departments", "DepartmentID")) { SwitchToAddMode(); LoadDepartments(); }
            }
        }

        private void LoadDepartments()
        {
            dgvDepartments.DataSource = dbManager.GetDepartments();
            SetDataGridViewHeaders();
        }
        private void ClearInputFields() { txtDepartmentName.Clear(); cmbManagerID.SelectedIndex = -1; cmbLocation.SelectedIndex = -1; }

        private void SetDataGridViewHeaders()
        {
            if (dgvDepartments.DataSource == null) return;
            var columnHeaders = new Dictionary<string, string>
            {
                { "DepartmentID", "المعرف" },
                { "DepartmentName", "اسم القسم" },
                { "ManagerID", "معرف المدير" },
                { "Location", "الموقع" },
                {"FullName", "اسم المدير"} // Added for manager name display
            };

            foreach (DataGridViewColumn column in dgvDepartments.Columns)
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