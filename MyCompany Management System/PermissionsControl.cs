using System;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;

namespace MyCompany_Management_System
{
    public partial class PermissionsControl : UserControl
    {
        private Button btnAddRole, btnEditRole, btnDeleteRole, btnRefresh;
        private DataGridView dgvRoles;
        private DatabaseManager dbManager;

        public PermissionsControl()
        {
            this.BackColor = Color.FromArgb(210, 232, 227);
            this.RightToLeft = RightToLeft.Yes; // Enable RTL for the entire control
            dbManager = new DatabaseManager();

            var mainPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
            var lblTitle = new Label { Text = "الأدوار والصلاحيات", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(0, 5, 0, 5), FlowDirection = FlowDirection.LeftToRight };

            btnAddRole = CreateButton("إضافة دور", btnAddRole_Click);
            btnEditRole = CreateButton("تعديل دور", btnEditRole_Click);
            btnDeleteRole = CreateButton("حذف دور", btnDeleteRole_Click);
            btnRefresh = CreateButton("تحديث", btnRefresh_Click);

            buttonPanel.Controls.AddRange(new Control[] { btnAddRole, btnEditRole, btnDeleteRole, btnRefresh });

            dgvRoles = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };
            StyleDataGridView(dgvRoles);

            mainPanel.Controls.AddRange(new Control[] { dgvRoles, buttonPanel, lblTitle });
            this.Controls.Add(mainPanel);
            this.Load += (sender, e) => LoadRoles();
        }

        private Button CreateButton(string text, EventHandler onClick)
        {
            var button = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Padding = new Padding(10, 5, 10, 5),
                Margin = new Padding(0, 0, 10, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White
            };
            button.FlatAppearance.BorderColor = Color.Gainsboro;
            button.Click += onClick;
            return button;
        }

        private void LoadRoles()
        {
            dgvRoles.DataSource = dbManager.GetAllRoles();
            SetDataGridViewHeaders();
            if (dgvRoles.Columns["RoleID"] != null)
                dgvRoles.Columns["RoleID"].Visible = false;
        }

        private void btnAddRole_Click(object sender, EventArgs e)
        {
            using (var form = new AddEditRoleForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    int newRoleId = dbManager.AddRoleAndGetId(form.RoleName);
                    if (newRoleId > 0)
                    {
                        dbManager.UpdateRolePermissions(newRoleId, form.SelectedPermissionIds);
                        MessageBox.Show("تمت إضافة الدور بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                        LoadRoles();
                    }
                }
            }
        }

        private void btnEditRole_Click(object sender, EventArgs e)
        {
            if (dgvRoles.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار دور لتعديله.", "الاختيار مطلوب", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            int roleId = Convert.ToInt32(dgvRoles.CurrentRow.Cells["RoleID"].Value);
            string roleName = dgvRoles.CurrentRow.Cells["RoleName"].Value.ToString();

            if (roleName.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("لا يمكن تعديل دور المسؤول (Admin).", "إجراء محظور", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            using (var form = new AddEditRoleForm(roleId, roleName))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    dbManager.UpdateRole(roleId, form.RoleName);
                    dbManager.UpdateRolePermissions(roleId, form.SelectedPermissionIds);
                    MessageBox.Show("تم تحديث الدور بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                    LoadRoles();
                }
            }
        }

        private void btnDeleteRole_Click(object sender, EventArgs e)
        {
            if (dgvRoles.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار دور لحذفه.", "الاختيار مطلوب", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            int roleId = Convert.ToInt32(dgvRoles.CurrentRow.Cells["RoleID"].Value);
            string roleName = dgvRoles.CurrentRow.Cells["RoleName"].Value.ToString();

            if (roleName.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("لا يمكن حذف دور المسؤول (Admin).", "إجراء محظور", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            string message = $"هل أنت متأكد من رغبتك في حذف دور '{roleName}'؟ لا يمكن التراجع عن هذا الإجراء.";
            var confirmResult = MessageBox.Show(message, "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            if (confirmResult == DialogResult.Yes)
            {
                dbManager.DeleteRecord(roleId, "Roles", "RoleID");
                LoadRoles();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadRoles();

        private void SetDataGridViewHeaders()
        {
            if (dgvRoles.Columns["RoleName"] != null)
            {
                dgvRoles.Columns["RoleName"].HeaderText = "اسم الدور";
            }
        }

        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 61, 62);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 115, 115);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
            dgv.GridColor = Color.Gainsboro;
        }
    }
}