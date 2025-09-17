using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MyCompany_Management_System
{
    public class ReportManager
    {
        private string connectionString;

        public ReportManager()
        {
            connectionString = "Server=AIMAN;Database=MyCompanyDB;Trusted_Connection=True;";
        }

        private DataTable ExecuteReportQuery(string query, string reportName)
        {
            DataTable dt = new DataTable(reportName);
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating {reportName} report: " + ex.Message, "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        public DataTable GetEmployeeDirectoryReport()
        {
            string query = @"SELECT 
                                e.EmployeeID, e.FirstName, e.LastName, e.Position, 
                                e.Email, e.PhoneNumber, e.HireDate, d.DepartmentName 
                             FROM Employees e
                             LEFT JOIN Departments d ON e.DepartmentID = d.DepartmentID
                             ORDER BY e.LastName, e.FirstName;";
            return ExecuteReportQuery(query, "EmployeeDirectory");
        }

        public DataTable GetDepartmentListReport()
        {
            string query = @"SELECT 
                                d.DepartmentID, d.DepartmentName, 
                                e.FirstName + ' ' + e.LastName AS ManagerName, d.Location 
                             FROM Departments d
                             LEFT JOIN Employees e ON d.ManagerID = e.EmployeeID
                             ORDER BY d.DepartmentName;";
            return ExecuteReportQuery(query, "DepartmentList");
        }

        public DataTable GetProjectSummaryReport()
        {
            string query = @"SELECT 
                                p.ProjectID, p.ProjectName, d.DepartmentName, 
                                p.StartDate, p.EndDate, p.Budget, p.Status 
                             FROM Projects p
                             LEFT JOIN Departments d ON p.DepartmentID = d.DepartmentID
                             ORDER BY p.StartDate DESC;";
            return ExecuteReportQuery(query, "ProjectSummary");
        }

        public DataTable GetTaskListReport()
        {
            string query = @"SELECT 
                                t.TaskID, t.TaskName, p.ProjectName, 
                                e.FirstName + ' ' + e.LastName AS AssignedTo, t.DueDate, t.Status 
                             FROM Tasks t
                             LEFT JOIN Projects p ON t.ProjectID = p.ProjectID
                             LEFT JOIN Employees e ON t.AssignedToEmployeeID = e.EmployeeID
                             ORDER BY t.DueDate;";
            return ExecuteReportQuery(query, "TaskList");
        }

        public DataTable GetCustomerListReport()
        {
            string query = "SELECT CustomerID, CustomerName, ContactName, Email, PhoneNumber, Address FROM Customers ORDER BY CustomerName;";
            return ExecuteReportQuery(query, "CustomerList");
        }

        public DataTable GetSupplierListReport()
        {
            string query = "SELECT SupplierID, SupplierName, ContactName, Email, PhoneNumber, Address FROM Suppliers ORDER BY SupplierName;";
            return ExecuteReportQuery(query, "SupplierList");
        }

        public DataTable GetProductCatalogReport()
        {
            string query = @"SELECT 
                                p.ProductID, p.ProductName, p.Category, 
                                s.SupplierName, p.Price, p.StockQuantity 
                             FROM Products p
                             LEFT JOIN Suppliers s ON p.SupplierID = s.SupplierID
                             ORDER BY p.ProductName;";
            return ExecuteReportQuery(query, "ProductCatalog");
        }

        public DataTable GetOrderHistoryReport()
        {
            string query = @"SELECT 
                                o.OrderID, c.CustomerName, o.OrderDate, 
                                o.ShippingAddress, o.TotalAmount, o.Status 
                             FROM Orders o
                             LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                             ORDER BY o.OrderDate DESC;";
            return ExecuteReportQuery(query, "OrderHistory");
        }

        public DataTable GetInvoiceHistoryReport()
        {
            string query = @"SELECT 
                                i.InvoiceID, i.OrderID, c.CustomerName, i.InvoiceDate, 
                                i.DueDate, i.PaymentDate, i.Amount, i.Status 
                             FROM Invoices i
                             LEFT JOIN Orders o ON i.OrderID = o.OrderID
                             LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                             ORDER BY i.InvoiceDate DESC;";
            return ExecuteReportQuery(query, "InvoiceHistory");
        }
    }
}