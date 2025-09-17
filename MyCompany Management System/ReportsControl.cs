using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace MyCompany_Management_System
{
    public partial class ReportsControl : UserControl
    {
        private ComboBox cmbSelectReport;
        private Button btnExport;
        private DataGridView dgvReportData;
        private ReportManager reportManager;

        public ReportsControl()
        {
            this.BackColor = Color.FromArgb(210, 232, 227);
            this.RightToLeft = RightToLeft.Yes; // Enable RTL for the entire control
            reportManager = new ReportManager();

            var mainPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
            var lblTitle = new Label { Text = "تقارير النظام", Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(15, 61, 62), TextAlign = ContentAlignment.MiddleLeft };

            var topBarPanel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(0, 5, 0, 10), RightToLeft = RightToLeft.No };

            var lblSelect = new Label { Text = "اختر تقريراً:", Font = new Font("Segoe UI", 10), AutoSize = true, Margin = new Padding(0, 8, 5, 0) };
            cmbSelectReport = new ComboBox { Font = new Font("Segoe UI", 10), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSelectReport.SelectedIndexChanged += new EventHandler(cmbSelectReport_SelectedIndexChanged);

            btnExport = new Button
            {
                Text = "تصدير إلى Excel",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(140, 38),
                Margin = new Padding(15, 0, 0, 0),
                Enabled = false,
                BackColor = Color.FromArgb(70, 115, 115),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Click += new EventHandler(btnExport_Click);

            topBarPanel.Controls.AddRange(new Control[] { lblSelect, cmbSelectReport, btnExport });

            dgvReportData = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, BackgroundColor = Color.White };
            StyleDataGridView(dgvReportData);

            mainPanel.Controls.AddRange(new Control[] { dgvReportData, topBarPanel, lblTitle });
            this.Controls.Add(mainPanel);
            this.Load += (sender, e) => PopulateReportList();
        }

        private void PopulateReportList()
        {
            cmbSelectReport.Items.Clear();
            cmbSelectReport.Items.AddRange(new object[] {
                "دليل الموظفين",
                "قائمة الأقسام",
                "ملخص المشاريع",
                "قائمة المهام",
                "قائمة العملاء",
                "قائمة الموردين",
                "كتالوج المنتجات",
                "سجل الطلبات",
                "سجل الفواتير"
            });
        }

        private void cmbSelectReport_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSelectReport.SelectedItem == null) return;
            string selectedReport = cmbSelectReport.SelectedItem.ToString();
            DataTable reportData = null;
            switch (selectedReport)
            {
                case "دليل الموظفين": reportData = reportManager.GetEmployeeDirectoryReport(); break;
                case "قائمة الأقسام": reportData = reportManager.GetDepartmentListReport(); break;
                case "ملخص المشاريع": reportData = reportManager.GetProjectSummaryReport(); break;
                case "قائمة المهام": reportData = reportManager.GetTaskListReport(); break;
                case "قائمة العملاء": reportData = reportManager.GetCustomerListReport(); break;
                case "قائمة الموردين": reportData = reportManager.GetSupplierListReport(); break;
                case "كتالوج المنتجات": reportData = reportManager.GetProductCatalogReport(); break;
                case "سجل الطلبات": reportData = reportManager.GetOrderHistoryReport(); break;
                case "سجل الفواتير": reportData = reportManager.GetInvoiceHistoryReport(); break;
            }
            dgvReportData.DataSource = reportData;
            btnExport.Enabled = (reportData != null && reportData.Rows.Count > 0);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            DataTable dt = dgvReportData.DataSource as DataTable;
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات للتصدير.", "خطأ في التصدير", MessageBoxButtons.OK, MessageBoxIcon.Warning, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return;
            }
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", ValidateNames = true })
            {
                sfd.FileName = $"{cmbSelectReport.SelectedItem.ToString().Replace(" ", "_")}_{DateTime.Now:yyyyMMdd}.xlsx";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var ws = workbook.Worksheets.Add(dt, "Report");
                            ws.RightToLeft = true; // Set worksheet to RTL
                            workbook.SaveAs(sfd.FileName);
                        }
                        MessageBox.Show("تم تصدير البيانات بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("حدث خطأ أثناء التصدير: " + ex.Message, "خطأ في التصدير", MessageBoxButtons.OK, MessageBoxIcon.Error, 0, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                    }
                }
            }
        }

        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 61, 62);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
            dgv.GridColor = Color.Gainsboro;
        }
    }
}