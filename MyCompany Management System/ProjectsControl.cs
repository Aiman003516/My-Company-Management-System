using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace MyCompany_Management_System
{
    public partial class ProjectsControl : UserControl
    {
        private Label lblInputTitle;
        private TextBox txtProjectName, txtBudget, txtSearch;
        private ComboBox cmbDepartmentID, cmbStatus;
        private DateTimePicker dtpStartDate, dtpEndDate;
        private Button btnAddProject, btnRefresh, btnUpdate, btnDelete, btnCancel, btnClearSearch;
        private DataGridView dgvProjects;
        private DatabaseManager dbManager;
        private int selectedProjectId = -1;

        public ProjectsControl()
        {
            this.BackColor = Color.FromArgb(210, 232, 227);
            this.RightToLeft = RightToLeft.Yes;
            dbManager = new DatabaseManager();

            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));

            var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 20, 20, 10) };
            var lblGridTitle = new Label { Text = "المشاريع الحالية", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            var searchPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45, Padding = new Padding(0, 5, 0, 5), FlowDirection = FlowDirection.LeftToRight };
            txtSearch = new TextBox { Name = "txtSearch", Font = new Font("Segoe UI", 10), Width = 250, Height = 35, Margin = new Padding(0, 5, 0, 0) };
            txtSearch.TextChanged += new EventHandler(txtSearch_TextChanged);
            btnClearSearch = new Button { Text = "مسح", Font = new Font("Segoe UI", 10), Height = 35, Margin = new Padding(5, 1, 0, 0) };
            btnClearSearch.Click += new EventHandler(btnClearSearch_Click);
            searchPanel.Controls.AddRange(new Control[] { txtSearch, btnClearSearch });

            dgvProjects = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ScrollBars = ScrollBars.Both, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            dgvProjects.CellClick += new DataGridViewCellEventHandler(dgvProjects_CellClick);
            StyleDataGridView(dgvProjects);

            gridPanel.Controls.Add(dgvProjects);
            gridPanel.Controls.Add(searchPanel);
            gridPanel.Controls.Add(lblGridTitle);

            var inputPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 10, 20, 20), BackColor = Color.White };
            lblInputTitle = new Label { Text = "تفاصيل المشروع", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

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

            txtProjectName = CreateTextBox();
            cmbDepartmentID = CreateComboBox();
            txtBudget = CreateTextBox();
            dtpStartDate = new DateTimePicker { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F), Format = DateTimePickerFormat.Short };
            dtpEndDate = new DateTimePicker { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F), Format = DateTimePickerFormat.Short };
            cmbStatus = CreateComboBox();

            fieldsTable.Controls.Add(CreateAlignedLabel("اسم المشروع:"), 0, 0);
            fieldsTable.Controls.Add(txtProjectName, 1, 0);
            fieldsTable.Controls.Add(CreateAlignedLabel("تاريخ البدء:"), 2, 0);
            fieldsTable.Controls.Add(dtpStartDate, 3, 0);

            fieldsTable.Controls.Add(CreateAlignedLabel("القسم:"), 0, 1);
            fieldsTable.Controls.Add(cmbDepartmentID, 1, 1);
            fieldsTable.Controls.Add(CreateAlignedLabel("تاريخ الانتهاء:"), 2, 1);
            fieldsTable.Controls.Add(dtpEndDate, 3, 1);

            fieldsTable.Controls.Add(CreateAlignedLabel("الميزانية:"), 0, 2);
            fieldsTable.Controls.Add(txtBudget, 1, 2);
            fieldsTable.Controls.Add(CreateAlignedLabel("الحالة:"), 2, 2);
            fieldsTable.Controls.Add(cmbStatus, 3, 2);

            foreach (Control c in new Control[] { txtProjectName, cmbDepartmentID, txtBudget, cmbStatus })
            {
                c.Dock = DockStyle.Fill;
            }

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.LeftToRight, Height = 60, Padding = new Padding(0, 0, 5, 0) };
            btnAddProject = CreateStyledButton("إضافة مشروع", Color.FromArgb(70, 115, 115), btnAddProject_Click);
            btnUpdate = CreateStyledButton("تحديث", Color.FromArgb(70, 115, 115), btnUpdate_Click);
            btnDelete = CreateStyledButton("حذف", Color.FromArgb(220, 53, 69), btnDelete_Click);
            btnCancel = new Button { Text = "إلغاء", Size = new Size(120, 40), Font = new Font("Segoe UI", 10), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += new EventHandler(btnCancel_Click);
            btnRefresh = new Button { Text = "تحديث", Size = new Size(120, 40), Font = new Font("Segoe UI", 10), BackColor = Color.Gainsboro, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += new EventHandler(btnRefresh_Click);
            buttonPanel.Controls.AddRange(new Control[] { btnAddProject, btnUpdate, btnDelete, btnCancel, btnRefresh });

            inputPanel.Controls.Add(fieldsTable);
            inputPanel.Controls.Add(lblInputTitle);
            inputPanel.Controls.Add(buttonPanel);
            mainLayout.Controls.Add(gridPanel, 0, 0);
            mainLayout.Controls.Add(inputPanel, 0, 1);
            this.Controls.Add(mainLayout);
            this.Load += new EventHandler(ProjectsControl_Load);
        }

        #region Helper Methods
        private Label CreateAlignedLabel(string text) => new Label { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9F) };
        private Label CreateLabel(string text, int x, int y) => CreateAlignedLabel(text);
        private TextBox CreateTextBox() => new TextBox { Font = new Font("Segoe UI", 9F) };
        private ComboBox CreateComboBox() => new ComboBox { Font = new Font("Segoe UI", 9F), DropDownStyle = ComboBoxStyle.DropDownList };
        private Button CreateStyledButton(string text, Color color, EventHandler onClick) { var button = new Button { Text = text, Size = new Size(150, 40), Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) }; button.FlatAppearance.BorderSize = 0; button.Click += onClick; return button; }
        private void StyleDataGridView(DataGridView dgv) { dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 61, 62); dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold); dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; dgv.EnableHeadersVisualStyles = false; dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F); dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 115, 115); dgv.DefaultCellStyle.SelectionForeColor = Color.White; dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249); dgv.GridColor = Color.Gainsboro; }

        private void ProjectsControl_Load(object sender, EventArgs e)
        {
            PopulateComboBoxes();
            LoadProjects();
            SwitchToAddMode();
        }

        private void PopulateComboBoxes()
        {
            cmbDepartmentID.DataSource = dbManager.GetDepartments();
            cmbDepartmentID.DisplayMember = "DepartmentName";
            cmbDepartmentID.ValueMember = "DepartmentID";
            cmbDepartmentID.SelectedIndex = -1;
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new string[] { "لم يبدأ", "قيد التنفيذ", "مكتمل", "قيد الانتظar" });
            if (cmbStatus.Items.Count > 0) { cmbStatus.SelectedIndex = 0; }
        }

        private void btnRefresh_Click(object sender, EventArgs e) { SwitchToAddMode(); LoadProjects(); }
        private void btnCancel_Click(object sender, EventArgs e) { SwitchToAddMode(); }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvProjects.DataSource = dbManager.SearchProjects(txtSearch.Text);
            SetDataGridViewHeaders();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadProjects();
        }

        private void SwitchToEditMode() { btnAddProject.Visible = false; btnUpdate.Visible = true; btnDelete.Visible = true; btnCancel.Visible = true; lblInputTitle.Text = "تعديل تفاصيل المشروع"; }
        private void SwitchToAddMode() { ClearInputFields(); btnAddProject.Visible = true; btnUpdate.Visible = false; btnDelete.Visible = false; btnCancel.Visible = false; selectedProjectId = -1; dgvProjects.ClearSelection(); lblInputTitle.Text = "إضافة مشروع جديد"; }

        private void dgvProjects_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedProjectId = Convert.ToInt32(dgvProjects.Rows[e.RowIndex].Cells["ProjectID"].Value);
                DataRow projectData = dbManager.GetProjectById(selectedProjectId);
                if (projectData != null)
                {
                    txtProjectName.Text = projectData["ProjectName"].ToString();
                    txtBudget.Text = projectData["Budget"].ToString();
                    cmbStatus.SelectedItem = projectData["Status"].ToString();
                    if (projectData["DepartmentID"] != DBNull.Value) { cmbDepartmentID.SelectedValue = projectData["DepartmentID"]; } else { cmbDepartmentID.SelectedIndex = -1; }
                    if (projectData["StartDate"] != DBNull.Value) { dtpStartDate.Value = Convert.ToDateTime(projectData["StartDate"]); }
                    if (projectData["EndDate"] != DBNull.Value) { dtpEndDate.Value = Convert.ToDateTime(projectData["EndDate"]); }
                    SwitchToEditMode();
                }
            }
        }

        private void btnAddProject_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProjectName.Text) || cmbDepartmentID.SelectedValue == null || cmbStatus.SelectedItem == null) { MessageBox.Show("يرجى تعبئة اسم المشروع واختيار القسم والحالة.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign); return; }
            if (!decimal.TryParse(txtBudget.Text, out decimal budget)) { MessageBox.Show("يرجى إدخال رقم صحيح للميزانية.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign); return; }
            dbManager.AddProject(txtProjectName.Text, Convert.ToInt32(cmbDepartmentID.SelectedValue), dtpStartDate.Value, dtpEndDate.Value, budget, cmbStatus.SelectedItem.ToString());
            SwitchToAddMode(); LoadProjects();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProjectId == -1) return;
            if (string.IsNullOrWhiteSpace(txtProjectName.Text) || cmbDepartmentID.SelectedValue == null || cmbStatus.SelectedItem == null) { MessageBox.Show("يرجى تعبئة اسم المشروع واختيار القسم والحالة.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign); return; }
            if (!decimal.TryParse(txtBudget.Text, out decimal budget)) { MessageBox.Show("يرجى إدخال رقم صحيح للميزانية.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign); return; }
            if (dbManager.UpdateProject(selectedProjectId, txtProjectName.Text, Convert.ToInt32(cmbDepartmentID.SelectedValue), dtpStartDate.Value, dtpEndDate.Value, budget, cmbStatus.SelectedItem.ToString())) { MessageBox.Show("تم تحديث المشروع بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign); SwitchToAddMode(); LoadProjects(); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProjectId == -1) return;
            var confirmResult = MessageBox.Show("هل أنت متأكد من رغبتك في حذف هذا المشروع؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            if (confirmResult == DialogResult.Yes)
            {
                if (dbManager.DeleteRecord(selectedProjectId, "Projects", "ProjectID")) { SwitchToAddMode(); LoadProjects(); }
            }
        }

        private void LoadProjects()
        {
            dgvProjects.DataSource = dbManager.GetProjects();
            SetDataGridViewHeaders();
        }

        private void ClearInputFields()
        {
            txtProjectName.Clear();
            cmbDepartmentID.SelectedIndex = -1;
            dtpStartDate.Value = DateTime.Now;
            dtpEndDate.Value = DateTime.Now.AddMonths(1);
            txtBudget.Clear();
            if (cmbStatus.Items.Count > 0)
            {
                cmbStatus.SelectedIndex = 0;
            }
        }

        private void SetDataGridViewHeaders()
        {
            if (dgvProjects.DataSource == null) return;
            var columnHeaders = new Dictionary<string, string>
            {
                { "ProjectID", "معرف المشروع" },
                { "ProjectName", "اسم المشروع" },
                { "DepartmentName", "اسم القسم" },
                { "DepartmentID", "معرف القسم" },
                { "StartDate", "تاريخ البدء" },
                { "EndDate", "تاريخ الانتهاء" },
                { "Budget", "الميزانية" },
                { "Status", "الحالة" }
            };
            foreach (DataGridViewColumn column in dgvProjects.Columns)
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