using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MyCompany_Management_System
{
    public partial class EmployeesControl : UserControl
    {
        private TextBox txtFirstName, txtLastName, txtEmail, txtPhoneNumber, txtSalary, txtSearch;
        private ComboBox cmbDepartmentID, cmbPosition, cmbRole;
        private DateTimePicker dtpHireDate;
        private PictureBox picProfileImage;
        private Button btnBrowseImage, btnAddEmployee, btnRefresh, btnUpdate, btnDelete, btnCancel, btnClearSearch;
        private DataGridView dgvEmployees;
        private DatabaseManager dbManager;
        private byte[] selectedImageBytes = null;
        private int selectedEmployeeId = -1;

        public EmployeesControl()
        {
            this.BackColor = Color.FromArgb(210, 232, 227);
            this.RightToLeft = RightToLeft.Yes; // Enable RTL for the entire control
            dbManager = new DatabaseManager();

            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            var gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 20, 20, 10) };
            var lblGridTitle = new Label { Text = "الموظفون الحاليون", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            var searchPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45, Padding = new Padding(0, 5, 0, 5), FlowDirection = FlowDirection.LeftToRight };
            txtSearch = new TextBox { Name = "txtSearch", Font = new Font("Segoe UI", 10), Width = 250, Height = 35, Margin = new Padding(0, 5, 0, 0) };
            txtSearch.TextChanged += new EventHandler(txtSearch_TextChanged);
            btnClearSearch = new Button { Text = "مسح", Font = new Font("Segoe UI", 10), Height = 35, Margin = new Padding(5, 1, 0, 0) };
            btnClearSearch.Click += new EventHandler(btnClearSearch_Click);
            searchPanel.Controls.AddRange(new Control[] { txtSearch, btnClearSearch });

            dgvEmployees = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true, RowTemplate = { Height = 40 }, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ScrollBars = ScrollBars.Both, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            dgvEmployees.CellClick += new DataGridViewCellEventHandler(dgvEmployees_CellClick);
            StyleDataGridView(dgvEmployees);

            gridPanel.Controls.Add(dgvEmployees);
            gridPanel.Controls.Add(searchPanel);
            gridPanel.Controls.Add(lblGridTitle);

            var inputPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 10, 20, 20), BackColor = Color.White };
            var lblInputTitle = new Label { Text = "تفاصيل الموظف", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };
            picProfileImage = new PictureBox { Location = new Point(20, 50), Size = new Size(100, 100), BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Gainsboro };
            btnBrowseImage = new Button { Text = "استعراض...", Location = new Point(20, 155), Size = new Size(100, 30), Font = new Font("Segoe UI", 9F) };
            btnBrowseImage.Click += new EventHandler(btnBrowseImage_Click);
            int col1_label_x = 150;
            int col1_input_x = col1_label_x + 90;
            int row_start_y = 50;
            int row_spacing = 38;
            inputPanel.Controls.Add(CreateLabel("الاسم الأول:", col1_label_x, row_start_y));
            txtFirstName = CreateTextBox(col1_input_x, row_start_y);
            inputPanel.Controls.Add(txtFirstName);
            inputPanel.Controls.Add(CreateLabel("اسم العائلة:", col1_label_x, row_start_y + row_spacing));
            txtLastName = CreateTextBox(col1_input_x, row_start_y + row_spacing);
            inputPanel.Controls.Add(txtLastName);
            inputPanel.Controls.Add(CreateLabel("البريد الإلكتروني:", col1_label_x, row_start_y + 2 * row_spacing));
            txtEmail = CreateTextBox(col1_input_x, row_start_y + 2 * row_spacing);
            inputPanel.Controls.Add(txtEmail);
            inputPanel.Controls.Add(CreateLabel("الهاتف:", col1_label_x, row_start_y + 3 * row_spacing));
            txtPhoneNumber = CreateTextBox(col1_input_x, row_start_y + 3 * row_spacing);
            inputPanel.Controls.Add(txtPhoneNumber);
            int col2_label_x = col1_input_x + 220;
            int col2_input_x = col2_label_x + 90;
            inputPanel.Controls.Add(CreateLabel("المنصب:", col2_label_x, row_start_y));
            cmbPosition = CreateComboBox(col2_input_x, row_start_y);
            inputPanel.Controls.Add(cmbPosition);
            inputPanel.Controls.Add(CreateLabel("تاريخ التعيين:", col2_label_x, row_start_y + row_spacing));
            dtpHireDate = new DateTimePicker { Location = new Point(col2_input_x, row_start_y + row_spacing), Size = new Size(180, 25), Font = new Font("Segoe UI", 9F), Format = DateTimePickerFormat.Short };
            inputPanel.Controls.Add(dtpHireDate);
            inputPanel.Controls.Add(CreateLabel("الراتب:", col2_label_x, row_start_y + 2 * row_spacing));
            txtSalary = CreateTextBox(col2_input_x, row_start_y + 2 * row_spacing);
            inputPanel.Controls.Add(txtSalary);
            inputPanel.Controls.Add(CreateLabel("القسم:", col2_label_x, row_start_y + 3 * row_spacing));
            cmbDepartmentID = CreateComboBox(col2_input_x, row_start_y + 3 * row_spacing);
            inputPanel.Controls.Add(cmbDepartmentID);
            inputPanel.Controls.Add(CreateLabel("دور المستخدم:", col2_label_x, row_start_y + 4 * row_spacing));
            cmbRole = CreateComboBox(col2_input_x, row_start_y + 4 * row_spacing);
            inputPanel.Controls.Add(cmbRole);

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.LeftToRight, Height = 60, Padding = new Padding(0, 0, 5, 0) };
            btnAddEmployee = CreateStyledButton("إضافة موظف", Color.FromArgb(70, 115, 115), btnAddEmployee_Click);
            btnUpdate = CreateStyledButton("تحديث", Color.FromArgb(70, 115, 115), btnUpdate_Click);
            btnDelete = CreateStyledButton("حذف", Color.FromArgb(220, 53, 69), btnDelete_Click);
            btnRefresh = new Button { Text = "تحديث", Size = new Size(120, 40), Font = new Font("Segoe UI", 10), BackColor = Color.Gainsboro, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += new EventHandler(btnRefresh_Click);
            btnCancel = new Button { Text = "إلغاء", Size = new Size(120, 40), Font = new Font("Segoe UI", 10), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat, Margin = new Padding(10, 10, 0, 0) };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += new EventHandler(btnCancel_Click);
            buttonPanel.Controls.AddRange(new Control[] { btnAddEmployee, btnUpdate, btnDelete, btnCancel, btnRefresh });

            inputPanel.Controls.AddRange(new Control[] { lblInputTitle, picProfileImage, btnBrowseImage, buttonPanel });
            mainLayout.Controls.Add(gridPanel, 0, 0);
            mainLayout.Controls.Add(inputPanel, 0, 1);
            this.Controls.Add(mainLayout);
            this.Load += new EventHandler(EmployeesControl_Load);
        }

        #region Helper Methods
        private Label CreateLabel(string text, int x, int y)
        {
            var label = new Label { Text = text, Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            if (text == "دور المستخدم:")
                label.Name = "lblUserRole";
            return label;
        }
        private TextBox CreateTextBox(int x, int y, int width = 180) { return new TextBox { Location = new Point(x, y), Size = new Size(width, 25), Font = new Font("Segoe UI", 9F) }; }
        private ComboBox CreateComboBox(int x, int y, int width = 180) { return new ComboBox { Location = new Point(x, y), Size = new Size(width, 25), Font = new Font("Segoe UI", 9F), DropDownStyle = ComboBoxStyle.DropDownList }; }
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
        private void EmployeesControl_Load(object sender, EventArgs e)
        {
            PopulateComboBoxes();
            SwitchToAddMode();
            LoadEmployees();
        }

        private void PopulateComboBoxes()
        {
            cmbDepartmentID.DataSource = dbManager.GetDepartments();
            cmbDepartmentID.DisplayMember = "DepartmentName";
            cmbDepartmentID.ValueMember = "DepartmentID";
            cmbRole.DataSource = dbManager.GetAllRoles();
            cmbRole.DisplayMember = "RoleName";
            cmbRole.ValueMember = "RoleID";
            cmbPosition.Items.Clear();
            cmbPosition.Items.AddRange(new string[] { "مطور", "مدير", "محلل", "أخصائي موارد بشرية", "محاسب", "مصمم", "مختبر" });
            ClearInputFields();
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

        private void btnRefresh_Click(object sender, EventArgs e) { SwitchToAddMode(); LoadEmployees(); }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvEmployees.DataSource = dbManager.SearchEmployees(txtSearch.Text);
            SetDataGridViewHeaders();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadEmployees();
        }

        private void SwitchToEditMode()
        {
            btnAddEmployee.Visible = false;
            btnUpdate.Visible = true;
            btnDelete.Visible = true;
            btnCancel.Visible = true;
            cmbRole.Visible = false;
            var roleLabels = this.Controls.Find("lblUserRole", true);
            if (roleLabels.Length > 0) roleLabels[0].Visible = false;
        }

        private void SwitchToAddMode()
        {
            ClearInputFields();
            btnAddEmployee.Visible = true;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
            btnCancel.Visible = false;
            cmbRole.Visible = true;
            var roleLabels = this.Controls.Find("lblUserRole", true);
            if (roleLabels.Length > 0) roleLabels[0].Visible = true;
            selectedEmployeeId = -1;
            dgvEmployees.ClearSelection();
        }

        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedEmployeeId = Convert.ToInt32(dgvEmployees.Rows[e.RowIndex].Cells["EmployeeID"].Value);
                DataRow employeeData = dbManager.GetEmployeeById(selectedEmployeeId);
                if (employeeData != null)
                {
                    txtFirstName.Text = employeeData["FirstName"].ToString();
                    txtLastName.Text = employeeData["LastName"].ToString();
                    txtEmail.Text = employeeData["Email"].ToString();
                    txtPhoneNumber.Text = employeeData["PhoneNumber"].ToString();
                    txtSalary.Text = employeeData["Salary"].ToString();
                    cmbPosition.SelectedItem = employeeData["Position"].ToString();
                    if (employeeData["DepartmentID"] != DBNull.Value)
                    {
                        cmbDepartmentID.SelectedValue = Convert.ToInt32(employeeData["DepartmentID"]);
                    }
                    else { cmbDepartmentID.SelectedIndex = -1; }
                    dtpHireDate.Value = Convert.ToDateTime(employeeData["HireDate"]);
                    if (employeeData["ProfileImage"] != DBNull.Value)
                    {
                        selectedImageBytes = (byte[])employeeData["ProfileImage"];
                        using (MemoryStream ms = new MemoryStream(selectedImageBytes))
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

        private void btnCancel_Click(object sender, EventArgs e) { SwitchToAddMode(); }

        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || cmbDepartmentID.SelectedValue == null || cmbPosition.SelectedItem == null || cmbRole.SelectedValue == null)
            {
                MessageBox.Show("يرجى تعبئة الاسم الأول والمنصب والقسم ودور المستخدم.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            string email = txtEmail.Text;
            if (!string.IsNullOrWhiteSpace(email) && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("يرجى إدخال عنوان بريد إلكتروني صالح.", "صيغة بريد إلكتروني غير صالحة", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            decimal salary = 0;
            if (!string.IsNullOrWhiteSpace(txtSalary.Text) && !decimal.TryParse(txtSalary.Text, out salary))
            {
                MessageBox.Show("يرجى إدخال رقم صالح للراتب.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            if (salary < 0)
            {
                MessageBox.Show("لا يمكن أن يكون الراتب سالبًا.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            string suggestedUsername = string.IsNullOrWhiteSpace(email) ? (txtFirstName.Text + "." + txtLastName.Text).ToLower() : email.Split('@')[0];
            using (var createUserForm = new CreateUserForm(suggestedUsername))
            {
                if (createUserForm.ShowDialog() == DialogResult.OK)
                {
                    bool success = dbManager.AddEmployee(
                        txtFirstName.Text,
                        txtLastName.Text,
                        email,
                        txtPhoneNumber.Text,
                        cmbPosition.SelectedItem.ToString(),
                        dtpHireDate.Value,
                        salary,
                        Convert.ToInt32(cmbDepartmentID.SelectedValue),
                        selectedImageBytes,
                        createUserForm.Username,
                        createUserForm.Password,
                        Convert.ToInt32(cmbRole.SelectedValue)
                    );

                    if (success)
                    {
                        MessageBox.Show("تم إنشاء الموظف وحساب المستخدم الجديد بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                        ClearInputFields();
                        LoadEmployees();
                    }
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedEmployeeId == -1)
            {
                MessageBox.Show("لم يتم تحديد أي موظف للتحديث.", "خطأ في الاختيار", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || cmbDepartmentID.SelectedValue == null || cmbPosition.SelectedItem == null)
            {
                MessageBox.Show("يرجى تعبئة الاسم الأول والمنصب والقسم على الأقل.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            string email = txtEmail.Text;
            if (!string.IsNullOrWhiteSpace(email) && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("يرجى إدخال عنوان بريد إلكتروني صالح.", "صيغة بريد إلكتروني غير صالحة", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            decimal salary = 0;
            if (!string.IsNullOrWhiteSpace(txtSalary.Text) && !decimal.TryParse(txtSalary.Text, out salary))
            {
                MessageBox.Show("يرجى إدخال رقم صالح للراتب.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            if (salary < 0)
            {
                MessageBox.Show("لا يمكن أن يكون الراتب سالبًا.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            bool success = dbManager.UpdateEmployee(
                selectedEmployeeId,
                txtFirstName.Text,
                txtLastName.Text,
                email,
                txtPhoneNumber.Text,
                cmbPosition.SelectedItem.ToString(),
                dtpHireDate.Value,
                salary,
                Convert.ToInt32(cmbDepartmentID.SelectedValue),
                selectedImageBytes
            );

            if (success)
            {
                MessageBox.Show("تم تحديث الموظف بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                SwitchToAddMode();
                LoadEmployees();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedEmployeeId == -1)
            {
                MessageBox.Show("لم يتم تحديد أي موظف للحذف.", "خطأ في الاختيار", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            string message = $"هل أنت متأكد أنك تريد حذف الموظف '{txtFirstName.Text} {txtLastName.Text}'؟";
            DialogResult confirm = MessageBox.Show(message, "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            if (confirm == DialogResult.Yes)
            {
                bool success = dbManager.DeleteRecord(selectedEmployeeId, "Employees", "EmployeeID");
                if (success)
                {
                    MessageBox.Show("تم حذف الموظف بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                    SwitchToAddMode();
                    LoadEmployees();
                }
            }
        }

        private void LoadEmployees()
        {
            dgvEmployees.DataSource = dbManager.GetEmployees();
            SetDataGridViewHeaders();
        }

        private void ClearInputFields()
        {
            txtFirstName.Clear(); txtLastName.Clear(); txtEmail.Clear(); txtPhoneNumber.Clear(); txtSalary.Clear();
            cmbDepartmentID.SelectedIndex = -1;
            cmbPosition.SelectedIndex = -1;
            if (cmbRole != null) cmbRole.SelectedIndex = -1;
            dtpHireDate.Value = DateTime.Now;
            picProfileImage.Image = null; selectedImageBytes = null;
        }

        private void SetDataGridViewHeaders()
        {
            if (dgvEmployees.DataSource == null) return;
            var columnHeaders = new Dictionary<string, string>
            {
                { "EmployeeID", "المعرف" },
                { "ProfileImage", "الصورة" },
                { "FirstName", "الاسم الأول" },
                { "LastName", "اسم العائلة" },
                { "Email", "البريد الإلكتروني" },
                { "PhoneNumber", "الهاتف" },
                { "Position", "المنصب" },
                { "HireDate", "تاريخ التعيين" },
                { "Salary", "الراتب" },
                { "DepartmentID", "معرف القسم" }
            };
            foreach (DataGridViewColumn column in dgvEmployees.Columns)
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