using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace MyCompany_Management_System
{
    public partial class TasksControl : UserControl
    {
        private TextBox txtTaskName, txtDescription, txtSearch;
        private ComboBox cmbProjectID, cmbAssignedTo, cmbStatus;
        private DateTimePicker dtpDueDate;
        private Button btnAddTask, btnRefresh, btnUpdate, btnDelete, btnCancel, btnClearSearch;
        private DataGridView dgvTasks;
        private DatabaseManager dbManager;
        private int selectedTaskId = -1;
        private Label lblInputTitle;

        public TasksControl()
        {
            this.BackColor = Color.FromArgb(210, 232, 227);
            this.RightToLeft = RightToLeft.Yes;
            dbManager = new DatabaseManager();
            InitializeComponentLayout();
            this.Load += new EventHandler(TasksControl_Load);
        }

        private void InitializeComponentLayout()
        {
            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 20, 20, 10) };
            var lblGridTitle = new Label { Text = "المهام الحالية", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            var searchPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45, Padding = new Padding(0, 5, 0, 5), FlowDirection = FlowDirection.LeftToRight };
            txtSearch = new TextBox { Name = "txtSearch", Font = new Font("Segoe UI", 10), Width = 250, Height = 35, Margin = new Padding(0, 5, 0, 0) };
            txtSearch.TextChanged += new EventHandler(txtSearch_TextChanged);
            btnClearSearch = new Button { Text = "مسح", Font = new Font("Segoe UI", 10), Height = 35, Margin = new Padding(5, 1, 0, 0) };
            btnClearSearch.Click += new EventHandler(btnClearSearch_Click);
            searchPanel.Controls.AddRange(new Control[] { txtSearch, btnClearSearch });

            dgvTasks = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ScrollBars = ScrollBars.Both, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            dgvTasks.CellClick += new DataGridViewCellEventHandler(dgvTasks_CellClick);
            StyleDataGridView(dgvTasks);

            gridPanel.Controls.Add(dgvTasks);
            gridPanel.Controls.Add(searchPanel);
            gridPanel.Controls.Add(lblGridTitle);

            var inputPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 10, 20, 20), BackColor = Color.White };
            lblInputTitle = new Label { Text = "تفاصيل المهمة", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            var fieldsTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 5
            };
            fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            fieldsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            txtTaskName = CreateTextBox();
            txtDescription = new TextBox { Font = new Font("Segoe UI", 9F), Multiline = true, Dock = DockStyle.Fill };
            cmbProjectID = CreateComboBox();
            cmbAssignedTo = CreateComboBox();
            dtpDueDate = new DateTimePicker { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F), Format = DateTimePickerFormat.Short };
            cmbStatus = CreateComboBox();

            fieldsTable.Controls.Add(CreateAlignedLabel("اسم المهمة:"), 0, 0);
            fieldsTable.Controls.Add(txtTaskName, 1, 0);
            fieldsTable.Controls.Add(CreateAlignedLabel("المشروع:"), 2, 0);
            fieldsTable.Controls.Add(cmbProjectID, 3, 0);

            fieldsTable.Controls.Add(CreateAlignedLabel("الوصف:"), 0, 1);
            fieldsTable.Controls.Add(txtDescription, 1, 1);
            fieldsTable.SetRowSpan(txtDescription, 3);

            fieldsTable.Controls.Add(CreateAlignedLabel("مسندة إلى:"), 2, 1);
            fieldsTable.Controls.Add(cmbAssignedTo, 3, 1);

            fieldsTable.Controls.Add(CreateAlignedLabel("تاريخ الاستحقاق:"), 2, 2);
            fieldsTable.Controls.Add(dtpDueDate, 3, 2);

            fieldsTable.Controls.Add(CreateAlignedLabel("الحالة:"), 2, 3);
            fieldsTable.Controls.Add(cmbStatus, 3, 3);

            foreach (Control c in new Control[] { txtTaskName, cmbProjectID, cmbAssignedTo, cmbStatus })
            {
                c.Dock = DockStyle.Fill;
            }

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.LeftToRight, Height = 60, Padding = new Padding(0, 0, 5, 0) };
            btnAddTask = CreateStyledButton("إضافة مهمة", Color.FromArgb(70, 115, 115), btnAddTask_Click);
            btnUpdate = CreateStyledButton("تحديث", Color.FromArgb(70, 115, 115), btnUpdate_Click);
            btnDelete = CreateStyledButton("حذف", Color.FromArgb(220, 53, 69), btnDelete_Click);
            btnCancel = new Button { Text = "إلغاء", Size = new Size(120, 40), Font = new Font("Segoe UI", 10), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += new EventHandler(btnCancel_Click);
            btnRefresh = new Button { Text = "تحديث", Size = new Size(120, 40), Font = new Font("Segoe UI", 10), BackColor = Color.Gainsboro, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += new EventHandler(btnRefresh_Click);
            buttonPanel.Controls.AddRange(new Control[] { btnAddTask, btnUpdate, btnDelete, btnCancel, btnRefresh });

            inputPanel.Controls.Add(fieldsTable);
            inputPanel.Controls.Add(lblInputTitle);
            inputPanel.Controls.Add(buttonPanel);
            mainLayout.Controls.Add(gridPanel, 0, 0);
            mainLayout.Controls.Add(inputPanel, 0, 1);
            this.Controls.Add(mainLayout);
        }

        #region Helper Methods
        private Label CreateAlignedLabel(string text) => new Label { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9F) };
        private Label CreateLabel(string text, int x, int y) => CreateAlignedLabel(text);
        private TextBox CreateTextBox() => new TextBox { Font = new Font("Segoe UI", 9F) };
        private ComboBox CreateComboBox() => new ComboBox { Font = new Font("Segoe UI", 9F), DropDownStyle = ComboBoxStyle.DropDownList };
        private Button CreateStyledButton(string text, Color color, EventHandler onClick) { var button = new Button { Text = text, Size = new Size(150, 40), Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) }; button.FlatAppearance.BorderSize = 0; button.Click += onClick; return button; }
        private void StyleDataGridView(DataGridView dgv) { dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 61, 62); dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold); dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; dgv.EnableHeadersVisualStyles = false; dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F); dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 115, 115); dgv.DefaultCellStyle.SelectionForeColor = Color.White; dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249); dgv.GridColor = Color.Gainsboro; }

        private void TasksControl_Load(object sender, EventArgs e)
        {
            PopulateComboBoxes();
            LoadTasks();
            SwitchToAddMode();
        }

        private void PopulateComboBoxes()
        {
            cmbProjectID.DataSource = dbManager.GetProjects();
            cmbProjectID.DisplayMember = "ProjectName";
            cmbProjectID.ValueMember = "ProjectID";
            cmbProjectID.SelectedIndex = -1;
            DataTable dtEmployees = dbManager.GetEmployees();
            dtEmployees.Columns.Add("FullName", typeof(string), "FirstName + ' ' + LastName");
            cmbAssignedTo.DataSource = dtEmployees;
            cmbAssignedTo.DisplayMember = "FullName";
            cmbAssignedTo.ValueMember = "EmployeeID";
            cmbAssignedTo.SelectedIndex = -1;
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new string[] { "قيد التنفيذ", "قيد الإنجاز", "مكتملة" });
            if (cmbStatus.Items.Count > 0) { cmbStatus.SelectedIndex = 0; }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvTasks.DataSource = dbManager.SearchTasks(txtSearch.Text);
            SetDataGridViewHeaders();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadTasks();
        }

        private void btnRefresh_Click(object sender, EventArgs e) { SwitchToAddMode(); LoadTasks(); }
        private void btnCancel_Click(object sender, EventArgs e) { SwitchToAddMode(); }

        private void SwitchToEditMode()
        {
            btnAddTask.Visible = false;
            btnUpdate.Visible = true;
            btnDelete.Visible = true;
            btnCancel.Visible = true;
            lblInputTitle.Text = "تعديل تفاصيل المهمة";
        }

        private void SwitchToAddMode()
        {
            ClearInputFields();
            btnAddTask.Visible = true;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
            btnCancel.Visible = false;
            selectedTaskId = -1;
            dgvTasks.ClearSelection();
            lblInputTitle.Text = "إضافة مهمة جديدة";
        }

        private void dgvTasks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedTaskId = Convert.ToInt32(dgvTasks.Rows[e.RowIndex].Cells["TaskID"].Value);
                DataRow taskData = dbManager.GetTaskById(selectedTaskId);
                if (taskData != null)
                {
                    txtTaskName.Text = taskData["TaskName"].ToString();
                    txtDescription.Text = taskData["Description"].ToString();
                    if (taskData["Status"] != DBNull.Value) { cmbStatus.SelectedItem = taskData["Status"].ToString(); } else { cmbStatus.SelectedIndex = 0; }
                    if (taskData["ProjectID"] != DBNull.Value) { cmbProjectID.SelectedValue = taskData["ProjectID"]; } else { cmbProjectID.SelectedIndex = -1; }
                    if (taskData["AssignedToEmployeeID"] != DBNull.Value) { cmbAssignedTo.SelectedValue = taskData["AssignedToEmployeeID"]; } else { cmbAssignedTo.SelectedIndex = -1; }
                    if (taskData["DueDate"] != DBNull.Value) { dtpDueDate.Value = Convert.ToDateTime(taskData["DueDate"]); } else { dtpDueDate.Value = DateTime.Now; }
                    SwitchToEditMode();
                }
            }
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTaskName.Text) || cmbProjectID.SelectedValue == null || cmbAssignedTo.SelectedValue == null)
            {
                MessageBox.Show("يرجى تعبئة اسم المهمة واختيار المشروع وإسنادها إلى موظف.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            dbManager.AddTask(txtTaskName.Text, txtDescription.Text, Convert.ToInt32(cmbProjectID.SelectedValue), Convert.ToInt32(cmbAssignedTo.SelectedValue), dtpDueDate.Value, cmbStatus.SelectedItem.ToString());
            SwitchToAddMode();
            LoadTasks();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedTaskId == -1) return;
            if (string.IsNullOrWhiteSpace(txtTaskName.Text) || cmbProjectID.SelectedValue == null || cmbAssignedTo.SelectedValue == null)
            {
                MessageBox.Show("يرجى تعبئة اسم المهمة واختيار المشروع وإسنادها إلى موظف.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            if (dbManager.UpdateTask(selectedTaskId, txtTaskName.Text, txtDescription.Text, Convert.ToInt32(cmbProjectID.SelectedValue), Convert.ToInt32(cmbAssignedTo.SelectedValue), dtpDueDate.Value, cmbStatus.SelectedItem.ToString()))
            {
                MessageBox.Show("تم تحديث المهمة بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                SwitchToAddMode();
                LoadTasks();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedTaskId == -1) return;
            var confirmResult = MessageBox.Show("هل أنت متأكد من رغبتك في حذف هذه المهمة؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            if (confirmResult == DialogResult.Yes)
            {
                if (dbManager.DeleteRecord(selectedTaskId, "Tasks", "TaskID"))
                {
                    MessageBox.Show("تم حذف المهمة بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                    SwitchToAddMode();
                    LoadTasks();
                }
            }
        }

        private void LoadTasks()
        {
            dgvTasks.DataSource = dbManager.GetTasks();
            SetDataGridViewHeaders();
        }

        private void ClearInputFields()
        {
            txtTaskName.Clear();
            txtDescription.Clear();
            cmbProjectID.SelectedIndex = -1;
            cmbAssignedTo.SelectedIndex = -1;
            dtpDueDate.Value = DateTime.Now;
            if (cmbStatus.Items.Count > 0) { cmbStatus.SelectedIndex = 0; } else { cmbStatus.Text = string.Empty; }
        }

        private void SetDataGridViewHeaders()
        {
            if (dgvTasks.DataSource == null) return;
            var columnHeaders = new Dictionary<string, string>
            {
                { "TaskID", "معرف المهمة" },
                { "TaskName", "اسم المهمة" },
                { "Description", "الوصف" },
                { "ProjectName", "اسم المشروع" },
                { "AssignedTo", "مسندة إلى" },
                { "DueDate", "تاريخ الاستحقاق" },
                { "Status", "الحالة" }
            };
            foreach (DataGridViewColumn column in dgvTasks.Columns)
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