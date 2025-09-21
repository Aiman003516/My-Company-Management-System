using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace MyCompany_Management_System
{
    public partial class AddEditRoleForm : Form
    {
        private TextBox txtRoleName;
        private CheckedListBox clbPermissions;
        private Button btnSave, btnCancel;
        private DatabaseManager dbManager;
        private DataTable allPermissionsTable;
        private int editingRoleId = -1;

        private Dictionary<string, string> permissionTranslations;

        public string RoleName { get; private set; }
        public List<int> SelectedPermissionIds { get; private set; }

        public AddEditRoleForm()
        {
            InitializeComponent();
            this.Text = "إضافة دور جديد";
            InitializeManualComponents();
            InitializeTranslations();
            LoadAllPermissions();
        }

        public AddEditRoleForm(int roleId, string roleName)
        {
            InitializeComponent();
            this.Text = "تعديل الدور";
            this.editingRoleId = roleId;
            InitializeManualComponents();
            InitializeTranslations();
            LoadAllPermissions();
            txtRoleName.Text = roleName;
            LoadPermissionsForRole(roleId);
        }

        private void InitializeTranslations()
        {
            permissionTranslations = new Dictionary<string, string>
            {
                { "AccessEmployeesPage", "الوصول لصفحة الموظفين" },
                { "AddEmployee", "إضافة موظف" },
                { "EditEmployee", "تعديل موظف" },
                { "DeleteEmployee", "حذف موظف" },
                { "AccessDepartmentsPage", "الوصول لصفحة الأقسام" },
                { "AddDepartment", "إضافة قسم" },
                { "AccessProjectsPage", "الوصول لصفحة المشاريع" },
                { "AddProject", "إضافة مشروع" },
                { "AccessPermissionsPage", "الوصول لصفحة الصلاحيات" },
                { "AccessTasksPage", "الوصول لصفحة المهام" },
                { "AccessCustomersPage", "الوصول لصفحة العملاء" },
                { "AccessSuppliersPage", "الوصول لصفحة الموردين" },
                { "AccessProductsPage", "الوصول لصفحة المنتجات" },
                { "AccessOrdersPage", "الوصول لصفحة الطلبات" },
                { "AccessInvoicesPage", "الوصول لصفحة الفواتير" },
                { "AccessReportsPage", "الوصول لصفحة التقارير" } // <-- ADDED THIS LINE
            };
        }

        private void InitializeManualComponents()
        {
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(450, 550);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            dbManager = new DatabaseManager();
            SelectedPermissionIds = new List<int>();

            var lblRoleName = new Label { Text = "اسم الدور *", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            txtRoleName = new TextBox { Location = new Point(20, 45), Size = new Size(390, 25), Font = new Font("Segoe UI", 10), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };

            var lblPermissions = new Label { Text = "الصلاحيات", Location = new Point(20, 90), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), Anchor = AnchorStyles.Top | AnchorStyles.Right };

            // CHANGED: Increased width from 390 to 400 to prevent text clipping
            clbPermissions = new CheckedListBox { Location = new Point(20, 115), Size = new Size(400, 320), Font = new Font("Segoe UI", 10), CheckOnClick = true, BorderStyle = BorderStyle.FixedSingle, Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };

            btnSave = new Button { Text = "حفظ", Location = new Point(120, 455), Size = new Size(100, 40), Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.FromArgb(70, 115, 115), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnSave.Click += new EventHandler(btnSave_Click);

            btnCancel = new Button { Text = "إلغاء", Location = new Point(20, 455), Size = new Size(90, 40), Font = new Font("Segoe UI", 10), FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnCancel.Click += (sender, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.AddRange(new Control[] { lblRoleName, txtRoleName, lblPermissions, clbPermissions, btnSave, btnCancel });
        }

        private void LoadAllPermissions()
        {
            allPermissionsTable = dbManager.GetAllPermissions();
            clbPermissions.Items.Clear();
            if (allPermissionsTable != null)
            {
                foreach (DataRow row in allPermissionsTable.Rows)
                {
                    string permissionName = row["PermissionName"].ToString();
                    string displayName = permissionTranslations.ContainsKey(permissionName) ? permissionTranslations[permissionName] : permissionName;
                    clbPermissions.Items.Add(displayName);
                }
            }
        }

        private void LoadPermissionsForRole(int roleId)
        {
            List<string> rolePermissions = dbManager.GetPermissionsForRole(roleId);
            for (int i = 0; i < allPermissionsTable.Rows.Count; i++)
            {
                string originalPermissionName = allPermissionsTable.Rows[i]["PermissionName"].ToString();

                if (rolePermissions.Contains(originalPermissionName))
                {
                    clbPermissions.SetItemChecked(i, true);
                }
            }
        }

        private void AddEditRoleForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoleName.Text))
            {
                MessageBox.Show("لا يمكن أن يكون اسم الدور فارغًا.", "خطأ في التحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }

            this.RoleName = txtRoleName.Text;
            SelectedPermissionIds.Clear();

            for (int i = 0; i < clbPermissions.Items.Count; i++)
            {
                if (clbPermissions.GetItemChecked(i))
                {
                    int permissionId = (int)allPermissionsTable.Rows[i]["PermissionID"];
                    SelectedPermissionIds.Add(permissionId);
                }
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}