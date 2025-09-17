using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

public class DatabaseManager
{
    private string connectionString;

    public DatabaseManager()
    {
        connectionString = "Server=AIMAN;Database=MyCompanyDB;Trusted_Connection=True;";
    }

    // =================================================================================
    // Security & User Management Methods
    // =================================================================================

    private string HashPassword(string password)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("x2"));
            }
            return builder.ToString();
        }
    }

    // ADD THIS NEW VERSION
    public bool AddUser(string username, string plainTextPassword, string invitationCode)
    {
        string hashedPassword = HashPassword(plainTextPassword);
        int roleIdToAssign = -1;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                // CASE 1: User provided an invitation code.
                if (!string.IsNullOrWhiteSpace(invitationCode))
                {
                    string codeQuery = "SELECT RoleID FROM InvitationCodes WHERE Code = @code;";
                    using (SqlCommand codeCommand = new SqlCommand(codeQuery, connection, transaction))
                    {
                        codeCommand.Parameters.AddWithValue("@code", invitationCode);
                        object result = codeCommand.ExecuteScalar();
                        if (result != null)
                        {
                            roleIdToAssign = Convert.ToInt32(result);
                        }
                        else
                        {
                            MessageBox.Show("The invitation code is invalid.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false; // Invalid code, stop the process.
                        }
                    }
                }
                // CASE 2: No code provided, assign default role.
                else
                {
                    string roleQuery = "SELECT RoleID FROM Roles WHERE RoleName = 'Standard User';";
                    using (SqlCommand roleCommand = new SqlCommand(roleQuery, connection, transaction))
                    {
                        object result = roleCommand.ExecuteScalar();
                        if (result != null)
                        {
                            roleIdToAssign = Convert.ToInt32(result);
                        }
                        else
                        {
                            transaction.Rollback();
                            MessageBox.Show("Critical error: Default 'Standard User' role not found.", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                    }
                }

                // Now, insert the new user with the determined role ID.
                string insertQuery = "INSERT INTO Users (Username, PasswordHash, RoleID) VALUES (@username, @passwordHash, @roleId);";
                using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection, transaction))
                {
                    insertCommand.Parameters.AddWithValue("@username", username);
                    insertCommand.Parameters.AddWithValue("@passwordHash", hashedPassword);
                    insertCommand.Parameters.AddWithValue("@roleId", roleIdToAssign);
                    insertCommand.ExecuteNonQuery();
                }

                // If an invitation code was used, delete it so it can't be used again.
                if (!string.IsNullOrWhiteSpace(invitationCode))
                {
                    string deleteQuery = "DELETE FROM InvitationCodes WHERE Code = @code;";
                    using (SqlCommand deleteCommand = new SqlCommand(deleteQuery, connection, transaction))
                    {
                        deleteCommand.Parameters.AddWithValue("@code", invitationCode);
                        deleteCommand.ExecuteNonQuery();
                    }
                }

                // If everything succeeded, commit the transaction.
                transaction.Commit();
                MessageBox.Show("User registered successfully! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (SqlException ex)
            {
                transaction.Rollback();
                if (ex.Number == 2627) // Unique constraint violation on Username
                {
                    MessageBox.Show("Error: This username already exists. Please choose another.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Database error during registration: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return false;
            }
        }
    }

    public bool ValidateUser(string username, string plainTextPassword)
    {
        UpdateAdminPasswordIfPlaceholder(username, plainTextPassword);

        string hashedPassword = HashPassword(plainTextPassword);
        string query = "SELECT COUNT(1) FROM Users WHERE Username = @username AND PasswordHash = @passwordHash;";
        
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@passwordHash", hashedPassword);
                connection.Open();
                int count = (int)command.ExecuteScalar();
                return count == 1;
            }
        }
    }

    private void UpdateAdminPasswordIfPlaceholder(string username, string plainTextPassword)
    {
        if (username.ToLower() == "admin")
        {
            string checkQuery = "SELECT PasswordHash FROM Users WHERE Username = @username";
            string currentHash = "";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(checkQuery, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    connection.Open();
                    var result = command.ExecuteScalar();
                    if (result != null)
                    {
                        currentHash = result.ToString();
                    }
                }
            }

            if (currentHash == "placeholder_hash")
            {
                string newHashedPassword = HashPassword(plainTextPassword);
                string updateQuery = "UPDATE Users SET PasswordHash = @passwordHash WHERE Username = @username";
                 using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@passwordHash", newHashedPassword);
                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                }
            }
        }
    }

    public List<string> GetPermissionsForUser(string username)
    {
        var permissions = new List<string>();
        string query = @"
            SELECT p.PermissionName 
            FROM Permissions p
            INNER JOIN RolePermissions rp ON p.PermissionID = rp.PermissionID
            INNER JOIN Roles r ON rp.RoleID = r.RoleID
            INNER JOIN Users u ON r.RoleID = u.RoleID
            WHERE u.Username = @username;";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@username", username);
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        permissions.Add(reader["PermissionName"].ToString());
                    }
                }
            }
        }
        return permissions;
    }
    
    public List<string> GetPermissionsForRole(int roleId)
    {
        var permissions = new List<string>();
        string query = @"
            SELECT p.PermissionName 
            FROM Permissions p
            INNER JOIN RolePermissions rp ON p.PermissionID = rp.PermissionID
            WHERE rp.RoleID = @roleId;";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@roleId", roleId);
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        permissions.Add(reader["PermissionName"].ToString());
                    }
                }
            }
        }
        return permissions;
    }

    public DataTable GetAllRoles()
    {
        DataTable dt = new DataTable();
        string query = "SELECT RoleID, RoleName FROM Roles;";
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
            MessageBox.Show("Error retrieving roles: " + ex.Message, "Data Retrieval Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return dt;
    }

    public DataTable GetAllPermissions()
    {
        DataTable dt = new DataTable();
        string query = "SELECT PermissionID, PermissionName, Description FROM Permissions;";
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
            MessageBox.Show("Error retrieving permissions: " + ex.Message, "Data Retrieval Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return dt;
    }

    public bool UpdateRolePermissions(int roleId, List<int> permissionIds)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            SqlTransaction transaction = connection.BeginTransaction();
            try
            {
                // First, delete all existing permissions for this role
                string deleteQuery = "DELETE FROM RolePermissions WHERE RoleID = @roleId;";
                using (SqlCommand deleteCommand = new SqlCommand(deleteQuery, connection, transaction))
                {
                    deleteCommand.Parameters.AddWithValue("@roleId", roleId);
                    deleteCommand.ExecuteNonQuery();
                }

                // Next, insert the new set of permissions
                string insertQuery = "INSERT INTO RolePermissions (RoleID, PermissionID) VALUES (@roleId, @permissionId);";
                foreach (int permissionId in permissionIds)
                {
                    using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection, transaction))
                    {
                        insertCommand.Parameters.AddWithValue("@roleId", roleId);
                        insertCommand.Parameters.AddWithValue("@permissionId", permissionId);
                        insertCommand.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
                return true; // Return true on success
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                // We show the error, but the UI needs to know it failed.
                MessageBox.Show("Error updating permissions: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false; // Return false on failure
            }
        }
    }


    // --- Role & Permission Management Methods ---

    // REPLACE your old AddRole method with this one.
    // This new version returns the ID of the role it just created.
    public int AddRoleAndGetId(string roleName)
    {
        // The query now includes "SELECT SCOPE_IDENTITY()" to get the new ID.
        string query = "INSERT INTO Roles (RoleName) VALUES (@roleName); SELECT SCOPE_IDENTITY();";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@roleName", roleName);
                    connection.Open();
                    // ExecuteScalar returns the first column of the first row, which is our new ID.
                    object result = command.ExecuteScalar();
                    return Convert.ToInt32(result);
                }
            }
        }
        catch (SqlException ex)
        {
            if (ex.Number == 2627) // Unique constraint violation
            {
                MessageBox.Show("Error: This role name already exists.", "Creation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Database error adding role: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return -1; // Return -1 on failure
        }
    }

    // ADD THIS NEW METHOD to handle renaming a role.
    public bool UpdateRole(int roleId, string newRoleName)
    {
        string query = "UPDATE Roles SET RoleName = @roleName WHERE RoleID = @roleId;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@roleId", roleId);
                    command.Parameters.AddWithValue("@roleName", newRoleName);
                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
            }
        }
        catch (SqlException ex)
        {
            if (ex.Number == 2627)
            {
                MessageBox.Show("Error: This role name already exists.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Database error updating role: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }
    }

    // =================================================================================
    // Original Application Methods
    // =================================================================================

    public void TestConnection()
    {
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                MessageBox.Show("Database connection successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error connecting to the database: " + ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }


    // --- NEW METHODS FOR DASHBOARD ---
    public int GetTotalEmployeeCount()
    {
        string query = "SELECT COUNT(*) FROM Employees;";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    return (int)command.ExecuteScalar();
                }
                catch { return 0; }
            }
        }
    }

    public int GetActiveProjectsCount()
    {
        string query = "SELECT COUNT(*) FROM Projects WHERE Status = 'In Progress';";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    return (int)command.ExecuteScalar();
                }
                catch { return 0; }
            }
        }
    }

    public int GetOpenTasksCount()
    {
        string query = "SELECT COUNT(*) FROM Tasks WHERE Status != 'Done';";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    return (int)command.ExecuteScalar();
                }
                catch { return 0; }
            }
        }
    }

    public int GetPendingInvoicesCount()
    {
        string query = "SELECT COUNT(*) FROM Invoices WHERE Status != 'Paid';";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    return (int)command.ExecuteScalar();
                }
                catch { return 0; }
            }
        }
    }


    public int GetTotalCustomerCount()
    {
        string query = "SELECT COUNT(*) FROM Customers;";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    return (int)command.ExecuteScalar();
                }
                catch { return 0; }
            }
        }
    }

    public int GetTotalProductCount()
    {
        string query = "SELECT COUNT(*) FROM Products;";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    return (int)command.ExecuteScalar();
                }
                catch { return 0; }
            }
        }
    }

    public int GetTotalSupplierCount()
    {
        string query = "SELECT COUNT(*) FROM Suppliers;";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    return (int)command.ExecuteScalar();
                }
                catch { return 0; }
            }
        }
    }

    public int GetPendingOrderCount()
    {
        string query = "SELECT COUNT(*) FROM Orders WHERE Status = 'Pending';";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    return (int)command.ExecuteScalar();
                }
                catch { return 0; }
            }
        }
    }

    public int GetTotalDepartmentCount()
    {
        string query = "SELECT COUNT(*) FROM Departments;";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    return (int)command.ExecuteScalar();
                }
                catch { return 0; }
            }
        }
    }

    // --- Employee Methods ---
    public DataTable GetEmployees()
    {
        DataTable dt = new DataTable();
        // UPDATED: Added ProfileImage to the SELECT statement
        string query = "SELECT EmployeeID, ProfileImage, FirstName, LastName, Email, PhoneNumber, Position, HireDate, Salary, DepartmentID FROM Employees;";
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
            MessageBox.Show("Error retrieving employee data: " + ex.Message, "Data Retrieval Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return dt;
    }

    // REPLACE the old AddEmployee method with this one
    // ... (rest of DatabaseManager.cs)


    public DataRow GetEmployeeById(int employeeId)
    {
        DataTable dt = new DataTable();
        string query = "SELECT * FROM Employees WHERE EmployeeID = @employeeId;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@employeeId", employeeId);
                    adapter.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0];
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error retrieving employee data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return null;
    }

    public bool AddEmployee(string firstName, string lastName, string email, string phoneNumber, string position, DateTime hireDate, decimal salary, int departmentId, byte[] profileImage, string username, string tempPassword, int roleId) // <-- Add roleId parameter
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                // Insert into Employees table (this part is unchanged)
                string employeeQuery = "INSERT INTO Employees (FirstName, LastName, Email, PhoneNumber, Position, HireDate, Salary, DepartmentID, ProfileImage) VALUES (@firstName, @lastName, @email, @phoneNumber, @position, @hireDate, @salary, @departmentId, @profileImage);";
                using (SqlCommand command = new SqlCommand(employeeQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue("@firstName", firstName);
                    command.Parameters.AddWithValue("@lastName", lastName);
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@phoneNumber", phoneNumber);
                    command.Parameters.AddWithValue("@position", position);
                    command.Parameters.AddWithValue("@hireDate", hireDate);
                    command.Parameters.AddWithValue("@salary", salary);
                    command.Parameters.AddWithValue("@departmentId", departmentId);
                    SqlParameter imageParam = new SqlParameter("@profileImage", SqlDbType.VarBinary, -1) { Value = (object)profileImage ?? DBNull.Value };
                    command.Parameters.Add(imageParam);
                    command.ExecuteNonQuery();
                }

                // --- THIS PART IS CHANGED ---
                // The hard-coded logic for 'Standard User' is removed.
                // We now use the roleId passed directly from the EmployeesControl form.
                string hashedPassword = HashPassword(tempPassword);
                string userQuery = "INSERT INTO Users (Username, PasswordHash, RoleID) VALUES (@username, @passwordHash, @roleId);";
                using (SqlCommand userCommand = new SqlCommand(userQuery, connection, transaction))
                {
                    userCommand.Parameters.AddWithValue("@username", username);
                    userCommand.Parameters.AddWithValue("@passwordHash", hashedPassword);
                    userCommand.Parameters.AddWithValue("@roleId", roleId); // Use the roleId from the method parameter
                    userCommand.ExecuteNonQuery();
                }
                // ---------------------------

                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                // ... (keep the existing catch block) ...
                transaction.Rollback();
                SqlException sqlEx = ex as SqlException;
                if (sqlEx != null && sqlEx.Number == 2627)
                {
                    MessageBox.Show("Error: This username is already taken. Please choose another.", "User Creation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("An error occurred: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return false;
            }
        }
    }


    public DataTable SearchEmployees(string searchTerm)
    {
        DataTable dt = new DataTable();
        // This query searches multiple columns for the user's input
        string query = @"SELECT EmployeeID, ProfileImage, FirstName, LastName, Email, PhoneNumber, Position, HireDate, Salary, DepartmentID 
                     FROM Employees 
                     WHERE FirstName LIKE @searchTerm 
                        OR LastName LIKE @searchTerm 
                        OR Email LIKE @searchTerm 
                        OR Position LIKE @searchTerm";

        // We also check if the search term is a number to search by EmployeeID
        if (int.TryParse(searchTerm, out _))
        {
            query += " OR EmployeeID = @employeeId";
        }

        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    // Add wildcards to the search term for partial matches
                    adapter.SelectCommand.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");

                    if (int.TryParse(searchTerm, out int employeeId))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@employeeId", employeeId);
                    }

                    adapter.Fill(dt);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error searching employees: " + ex.Message, "Data Retrieval Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return dt;
    }

    public bool UpdateEmployee(int employeeId, string firstName, string lastName, string email, string phoneNumber, string position, DateTime hireDate, decimal salary, int departmentId, byte[] profileImage)
    {
        string query = @"UPDATE Employees SET 
                        FirstName = @firstName, LastName = @lastName, Email = @email, PhoneNumber = @phoneNumber, 
                        Position = @position, HireDate = @hireDate, Salary = @salary, DepartmentID = @departmentId, ProfileImage = @profileImage
                        WHERE EmployeeID = @employeeId;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@employeeId", employeeId);
                    command.Parameters.AddWithValue("@firstName", firstName);
                    command.Parameters.AddWithValue("@lastName", lastName);
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@phoneNumber", phoneNumber);
                    command.Parameters.AddWithValue("@position", position);
                    command.Parameters.AddWithValue("@hireDate", hireDate);
                    command.Parameters.AddWithValue("@salary", salary);
                    command.Parameters.AddWithValue("@departmentId", departmentId);
                    SqlParameter imageParam = new SqlParameter("@profileImage", SqlDbType.VarBinary, -1) { Value = (object)profileImage ?? DBNull.Value };
                    command.Parameters.Add(imageParam);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            // Message box should ideally be handled by the UI layer (EmployeesControl)
            // MessageBox.Show("Employee updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error updating employee: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    // =================================================================================
    // NEW Delete Methods
    // =================================================================================

    public bool DeleteRecord(int id, string tableName, string idColumnName)
    {
        string query = $"DELETE FROM {tableName} WHERE {idColumnName} = @id;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            // Message box should ideally be handled by the UI layer (EmployeesControl)
            // MessageBox.Show("Record deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }
        catch (SqlException ex)
        {
            // Error 547 is for foreign key constraint violations
            if (ex.Number == 547)
            {
                MessageBox.Show("Cannot delete this record because it is being used by other parts of the system.", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Error deleting record: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }
    }

    // ... (rest of DatabaseManager.cs)


    public bool AddRole(string roleName)
    {
        string query = "INSERT INTO Roles (RoleName) VALUES (@roleName);";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@roleName", roleName);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Role added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }
        catch (SqlException ex)
        {
            if (ex.Number == 2627) // Unique constraint violation
            {
                MessageBox.Show("Error: This role name already exists.", "Creation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Database error adding role: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }
    }

    // --- Department Methods ---
    public DataTable GetDepartments()
    {
        DataTable dt = new DataTable();
        string query = "SELECT DepartmentID, DepartmentName, ManagerID, Location FROM Departments;";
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
            MessageBox.Show("Error retrieving department data: " + ex.Message, "Data Retrieval Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return dt;
    }



    public DataRow GetDepartmentById(int departmentId)
    {
        DataTable dt = new DataTable();
        string query = "SELECT * FROM Departments WHERE DepartmentID = @departmentId;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@departmentId", departmentId);
                    adapter.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0];
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error retrieving department data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return null;
    }

    public bool UpdateDepartment(int departmentId, string departmentName, int? managerId, string location)
    {
        string query = "UPDATE Departments SET DepartmentName = @name, ManagerID = @managerId, Location = @location WHERE DepartmentID = @id;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", departmentId);
                    command.Parameters.AddWithValue("@name", departmentName);
                    command.Parameters.AddWithValue("@managerId", (object)managerId ?? DBNull.Value);
                    command.Parameters.AddWithValue("@location", location);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error updating department: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }


    public void AddDepartment(string departmentName, int? managerId, string location)
    {
        string query = "INSERT INTO Departments (DepartmentName, ManagerID, Location) VALUES (@departmentName, @managerId, @location);";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@departmentName", departmentName);
                    command.Parameters.AddWithValue("@managerId", (object)managerId ?? DBNull.Value);
                    command.Parameters.AddWithValue("@location", location);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Department added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error adding department: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }



    public DataTable SearchDepartments(string searchTerm)
    {
        DataTable dt = new DataTable();
        // This query joins with Employees to allow searching by the manager's name
        string query = @"SELECT d.DepartmentID, d.DepartmentName, d.ManagerID, d.Location 
                     FROM Departments d
                     LEFT JOIN Employees e ON d.ManagerID = e.EmployeeID
                     WHERE d.DepartmentName LIKE @searchTerm 
                        OR d.Location LIKE @searchTerm
                        OR e.FirstName LIKE @searchTerm
                        OR e.LastName LIKE @searchTerm";

        // Also search by DepartmentID if the search term is a valid number
        if (int.TryParse(searchTerm, out _))
        {
            query += " OR d.DepartmentID = @departmentId";
        }

        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");

                    if (int.TryParse(searchTerm, out int departmentId))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@departmentId", departmentId);
                    }

                    adapter.Fill(dt);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error searching departments: " + ex.Message, "Data Retrieval Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return dt;
    }


    // --- Project Methods ---
    public DataTable GetProjects()
    {
        DataTable dt = new DataTable();
        string query = "SELECT ProjectID, ProjectName, DepartmentID, StartDate, EndDate, Budget, Status FROM Projects;";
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
            MessageBox.Show("Error retrieving project data: " + ex.Message, "Data Retrieval Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return dt;
    }



    public DataRow GetProjectById(int projectId)
    {
        DataTable dt = new DataTable();
        string query = "SELECT * FROM Projects WHERE ProjectID = @projectId;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@projectId", projectId);
                    adapter.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0];
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error retrieving project data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return null;
    }

    public bool UpdateProject(int projectId, string projectName, int departmentId, DateTime startDate, DateTime endDate, decimal budget, string status)
    {
        string query = @"UPDATE Projects SET 
                        ProjectName = @projectName, DepartmentID = @departmentId, StartDate = @startDate, 
                        EndDate = @endDate, Budget = @budget, Status = @status
                        WHERE ProjectID = @projectId;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@projectId", projectId);
                    command.Parameters.AddWithValue("@projectName", projectName);
                    command.Parameters.AddWithValue("@departmentId", departmentId);
                    command.Parameters.AddWithValue("@startDate", startDate);
                    command.Parameters.AddWithValue("@endDate", endDate);
                    command.Parameters.AddWithValue("@budget", budget);
                    command.Parameters.AddWithValue("@status", status);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error updating project: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }



    public DataTable SearchProjects(string searchTerm)
    {
        DataTable dt = new DataTable();
        // This query joins with Departments to allow searching by the department's name
        string query = @"SELECT p.ProjectID, p.ProjectName, p.StartDate, p.EndDate, p.Budget, p.Status, p.DepartmentID 
                     FROM Projects p
                     LEFT JOIN Departments d ON p.DepartmentID = d.DepartmentID
                     WHERE p.ProjectName LIKE @searchTerm 
                        OR p.Status LIKE @searchTerm
                        OR d.DepartmentName LIKE @searchTerm";

        // Also search by ProjectID if the search term is a valid number
        if (int.TryParse(searchTerm, out _))
        {
            query += " OR p.ProjectID = @projectId";
        }

        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");

                    if (int.TryParse(searchTerm, out int projectId))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@projectId", projectId);
                    }

                    adapter.Fill(dt);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error searching projects: " + ex.Message, "Data Retrieval Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return dt;
    }



    public void AddProject(string projectName, int departmentId, DateTime startDate, DateTime endDate, decimal budget, string status)
    {
        string query = "INSERT INTO Projects (ProjectName, DepartmentID, StartDate, EndDate, Budget, Status) VALUES (@projectName, @departmentId, @startDate, @endDate, @budget, @status);";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@projectName", projectName);
                    command.Parameters.AddWithValue("@departmentId", departmentId);
                    command.Parameters.AddWithValue("@startDate", startDate);
                    command.Parameters.AddWithValue("@endDate", endDate);
                    command.Parameters.AddWithValue("@budget", budget);
                    command.Parameters.AddWithValue("@status", status);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Project added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error adding project: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // --- Task Methods ---
    public DataTable GetTasks()
    {
        DataTable dt = new DataTable();
        string query = "SELECT TaskID, TaskName, Description, ProjectID, AssignedToEmployeeID, DueDate, Status FROM Tasks;";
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
            MessageBox.Show("Error retrieving task data: " + ex.Message, "Data Retrieval Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return dt;
    }


    public DataRow GetTaskById(int taskId)
    {
        DataTable dt = new DataTable();
        string query = "SELECT * FROM Tasks WHERE TaskID = @taskId;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@taskId", taskId);
                    adapter.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0];
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error retrieving task data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return null;
    }

    public bool UpdateTask(int taskId, string taskName, string description, int projectId, int assignedToEmployeeId, DateTime dueDate, string status)
    {
        string query = @"UPDATE Tasks SET 
                        TaskName = @taskName, Description = @description, ProjectID = @projectId, 
                        AssignedToEmployeeID = @assignedToEmployeeId, DueDate = @dueDate, Status = @status
                        WHERE TaskID = @taskId;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@taskId", taskId);
                    command.Parameters.AddWithValue("@taskName", taskName);
                    command.Parameters.AddWithValue("@description", description);
                    command.Parameters.AddWithValue("@projectId", projectId);
                    command.Parameters.AddWithValue("@assignedToEmployeeId", assignedToEmployeeId);
                    command.Parameters.AddWithValue("@dueDate", dueDate);
                    command.Parameters.AddWithValue("@status", status);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error updating task: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }



    public DataTable SearchTasks(string searchTerm)
    {
        DataTable dt = new DataTable();
        // This query joins with Projects and Employees to allow searching by their names
        string query = @"SELECT t.TaskID, t.TaskName, t.Description, t.DueDate, t.Status, t.ProjectID, t.AssignedToEmployeeID 
                     FROM Tasks t
                     LEFT JOIN Projects p ON t.ProjectID = p.ProjectID
                     LEFT JOIN Employees e ON t.AssignedToEmployeeID = e.EmployeeID
                     WHERE t.TaskName LIKE @searchTerm 
                        OR t.Status LIKE @searchTerm
                        OR p.ProjectName LIKE @searchTerm
                        OR e.FirstName LIKE @searchTerm
                        OR e.LastName LIKE @searchTerm";

        // Also search by TaskID if the search term is a valid number
        if (int.TryParse(searchTerm, out _))
        {
            query += " OR t.TaskID = @taskId";
        }

        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");

                    if (int.TryParse(searchTerm, out int taskId))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@taskId", taskId);
                    }

                    adapter.Fill(dt);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error searching tasks: " + ex.Message, "Data Retrieval Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return dt;
    }





    public void AddTask(string taskName, string description, int projectId, int assignedToEmployeeId, DateTime dueDate, string status)
    {
        string query = "INSERT INTO Tasks (TaskName, Description, ProjectID, AssignedToEmployeeID, DueDate, Status) VALUES (@taskName, @description, @projectId, @assignedToEmployeeId, @dueDate, @status);";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@taskName", taskName);
                    command.Parameters.AddWithValue("@description", description);
                    command.Parameters.AddWithValue("@projectId", projectId);
                    command.Parameters.AddWithValue("@assignedToEmployeeId", assignedToEmployeeId);
                    command.Parameters.AddWithValue("@dueDate", dueDate);
                    command.Parameters.AddWithValue("@status", status);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Task added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error adding task: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public DataTable GetCustomers()
    {
        DataTable dt = new DataTable();
        string query = "SELECT CustomerID, ProfileImage, CustomerName, ContactName, Email, PhoneNumber, Address FROM Customers;";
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
        catch (Exception ex) { MessageBox.Show("Error retrieving customer data: " + ex.Message); }
        return dt;
    }



    public DataRow GetCustomerById(int customerId)
    {
        DataTable dt = new DataTable();
        string query = "SELECT * FROM Customers WHERE CustomerID = @customerId;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@customerId", customerId);
                    adapter.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0];
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error retrieving customer data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return null;
    }

    public bool UpdateCustomer(int customerId, string customerName, string contactName, string email, string phoneNumber, string address, byte[] selectedImageBytes)
    {
        string query = @"UPDATE Customers SET 
                    CustomerName = @customerName, ContactName = @contactName, Email = @email, 
                    PhoneNumber = @phoneNumber, Address = @address
                    WHERE CustomerID = @customerId;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@customerId", customerId);
                    command.Parameters.AddWithValue("@customerName", customerName);
                    command.Parameters.AddWithValue("@contactName", contactName);
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@phoneNumber", phoneNumber);
                    command.Parameters.AddWithValue("@address", address);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error updating customer: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }




    public DataTable SearchCustomers(string searchTerm)
    {
        DataTable dt = new DataTable();
        string query = @"SELECT CustomerID, ProfileImage, CustomerName, ContactName, Email, PhoneNumber, Address 
                     FROM Customers
                     WHERE CustomerName LIKE @searchTerm 
                        OR ContactName LIKE @searchTerm
                        OR Email LIKE @searchTerm
                        OR PhoneNumber LIKE @searchTerm
                        OR Address LIKE @searchTerm";

        // Also search by CustomerID if the search term is a valid number
        if (int.TryParse(searchTerm, out _))
        {
            query += " OR CustomerID = @customerId";
        }

        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");

                    if (int.TryParse(searchTerm, out int customerId))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@customerId", customerId);
                    }

                    adapter.Fill(dt);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error searching customers: " + ex.Message, "Data Retrieval Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return dt;
    }




    public void AddCustomer(string customerName, string contactName, string email, string phoneNumber, string address, byte[] profileImage)
    {
        string query = "INSERT INTO Customers (CustomerName, ContactName, Email, PhoneNumber, Address, ProfileImage) VALUES (@customerName, @contactName, @email, @phoneNumber, @address, @profileImage);";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@customerName", customerName);
                    command.Parameters.AddWithValue("@contactName", contactName);
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@phoneNumber", phoneNumber);
                    command.Parameters.AddWithValue("@address", address);
                    SqlParameter imageParam = new SqlParameter("@profileImage", SqlDbType.VarBinary, -1) { Value = (object)profileImage ?? DBNull.Value };
                    command.Parameters.Add(imageParam);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Customer added successfully!");
        }
        catch (Exception ex) { MessageBox.Show("Error adding customer: " + ex.Message); }
    }

    // --- UPDATED Supplier Methods ---
    public DataTable GetSuppliers()
    {
        DataTable dt = new DataTable();
        string query = "SELECT SupplierID, LogoImage, SupplierName, ContactName, Email, PhoneNumber, Address FROM Suppliers;";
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
        catch (Exception ex) { MessageBox.Show("Error retrieving supplier data: " + ex.Message); }
        return dt;
    }



    // --- Supplier Methods ---

    public DataRow GetSupplierById(int supplierId)
    {
        DataTable dt = new DataTable();
        string query = "SELECT * FROM Suppliers WHERE SupplierID = @supplierId;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@supplierId", supplierId);
                    adapter.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0];
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error retrieving supplier data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return null;
    }

    public bool UpdateSupplier(int supplierId, string supplierName, string contactName, string email, string phoneNumber, string address, byte[] logoImage)
    {
        string query = @"UPDATE Suppliers SET 
                    SupplierName = @supplierName, 
                    ContactName = @contactName, 
                    Email = @email, 
                    PhoneNumber = @phoneNumber, 
                    Address = @address, 
                    LogoImage = @logoImage
                    WHERE SupplierID = @supplierId;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@supplierId", supplierId);
                    command.Parameters.AddWithValue("@supplierName", supplierName);
                    command.Parameters.AddWithValue("@contactName", contactName);
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@phoneNumber", phoneNumber);
                    command.Parameters.AddWithValue("@address", address);
                    SqlParameter imageParam = new SqlParameter("@logoImage", SqlDbType.VarBinary, -1) { Value = (object)logoImage ?? DBNull.Value };
                    command.Parameters.Add(imageParam);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error updating supplier: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }



    public DataTable SearchSuppliers(string searchTerm)
    {
        DataTable dt = new DataTable();
        string query = @"SELECT SupplierID, LogoImage, SupplierName, ContactName, Email, PhoneNumber, Address 
                     FROM Suppliers
                     WHERE SupplierName LIKE @searchTerm 
                        OR ContactName LIKE @searchTerm
                        OR Email LIKE @searchTerm
                        OR PhoneNumber LIKE @searchTerm
                        OR Address LIKE @searchTerm";

        // Also search by SupplierID if the search term is a valid number
        if (int.TryParse(searchTerm, out _))
        {
            query += " OR SupplierID = @supplierId";
        }

        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");

                    if (int.TryParse(searchTerm, out int supplierId))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@supplierId", supplierId);
                    }

                    adapter.Fill(dt);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error searching suppliers: " + ex.Message, "Data Retrieval Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return dt;
    }




    public void AddSupplier(string supplierName, string contactName, string email, string phoneNumber, string address, byte[] logoImage)
    {
        string query = "INSERT INTO Suppliers (SupplierName, ContactName, Email, PhoneNumber, Address, LogoImage) VALUES (@supplierName, @contactName, @email, @phoneNumber, @address, @logoImage);";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@supplierName", supplierName);
                    command.Parameters.AddWithValue("@contactName", contactName);
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@phoneNumber", phoneNumber);
                    command.Parameters.AddWithValue("@address", address);
                    SqlParameter imageParam = new SqlParameter("@logoImage", SqlDbType.VarBinary, -1) { Value = (object)logoImage ?? DBNull.Value };
                    command.Parameters.Add(imageParam);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Supplier added successfully!");
        }
        catch (Exception ex) { MessageBox.Show("Error adding supplier: " + ex.Message); }
    }

    // --- UPDATED Product Methods ---
    public DataTable GetProducts()
    {
        DataTable dt = new DataTable();
        string query = "SELECT ProductID, ProductImage, ProductName, Category, Description, SupplierID, Price, StockQuantity FROM Products;";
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
        catch (Exception ex) { MessageBox.Show("Error retrieving product data: " + ex.Message); }
        return dt;
    }



    // --- Product Methods ---

    public DataRow GetProductById(int productId)
    {
        DataTable dt = new DataTable();
        string query = "SELECT * FROM Products WHERE ProductID = @productId;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@productId", productId);
                    adapter.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0];
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error retrieving product data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return null;
    }

    public bool UpdateProduct(int productId, string productName, string category, string description, int supplierId, decimal price, int stockQuantity, byte[] productImage)
    {
        string query = @"UPDATE Products SET 
                    ProductName = @productName, 
                    Category = @category, 
                    Description = @description, 
                    SupplierID = @supplierId, 
                    Price = @price, 
                    StockQuantity = @stockQuantity, 
                    ProductImage = @productImage
                    WHERE ProductID = @productId;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@productId", productId);
                    command.Parameters.AddWithValue("@productName", productName);
                    command.Parameters.AddWithValue("@category", category);
                    command.Parameters.AddWithValue("@description", description);
                    command.Parameters.AddWithValue("@supplierId", supplierId);
                    command.Parameters.AddWithValue("@price", price);
                    command.Parameters.AddWithValue("@stockQuantity", stockQuantity);
                    SqlParameter imageParam = new SqlParameter("@productImage", SqlDbType.VarBinary, -1) { Value = (object)productImage ?? DBNull.Value };
                    command.Parameters.Add(imageParam);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error updating product: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }





    public DataTable SearchProducts(string searchTerm)
    {
        DataTable dt = new DataTable();
        // This query joins with Suppliers to allow searching by the supplier's name
        string query = @"SELECT p.ProductID, p.ProductImage, p.ProductName, p.Category, p.Description, p.SupplierID, p.Price, p.StockQuantity 
                     FROM Products p
                     LEFT JOIN Suppliers s ON p.SupplierID = s.SupplierID
                     WHERE p.ProductName LIKE @searchTerm 
                        OR p.Category LIKE @searchTerm
                        OR s.SupplierName LIKE @searchTerm";

        // Also search by ProductID if the search term is a valid number
        if (int.TryParse(searchTerm, out _))
        {
            query += " OR p.ProductID = @productId";
        }

        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");

                    if (int.TryParse(searchTerm, out int productId))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@productId", productId);
                    }

                    adapter.Fill(dt);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error searching products: " + ex.Message, "Data Retrieval Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return dt;
    }




    public void AddProduct(string productName, string category, string description, int supplierId, decimal price, int stockQuantity, byte[] productImage)
    {
        string query = "INSERT INTO Products (ProductName, Category, Description, SupplierID, Price, StockQuantity, ProductImage) VALUES (@productName, @category, @description, @supplierId, @price, @stockQuantity, @productImage);";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@productName", productName);
                    command.Parameters.AddWithValue("@category", category);
                    command.Parameters.AddWithValue("@description", description);
                    command.Parameters.AddWithValue("@supplierId", supplierId);
                    command.Parameters.AddWithValue("@price", price);
                    command.Parameters.AddWithValue("@stockQuantity", stockQuantity);
                    SqlParameter imageParam = new SqlParameter("@productImage", SqlDbType.VarBinary, -1) { Value = (object)productImage ?? DBNull.Value };
                    command.Parameters.Add(imageParam);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Product added successfully!");
        }
        catch (Exception ex) { MessageBox.Show("Error adding product: " + ex.Message); }
    }

    // --- Order Methods ---
    public DataTable GetOrders()
    {
        DataTable dt = new DataTable();
        string query = "SELECT OrderID, CustomerID, OrderDate, ShippingAddress, TotalAmount, Status FROM Orders;";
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
            MessageBox.Show("Error retrieving order data: " + ex.Message, "Data Retrieval Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return dt;
    }


    // --- Order Methods ---

    public DataRow GetOrderById(int orderId)
    {
        DataTable dt = new DataTable();
        string query = "SELECT * FROM Orders WHERE OrderID = @orderId;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@orderId", orderId);
                    adapter.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0];
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error retrieving order data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return null;
    }

    public bool UpdateOrder(int orderId, int customerId, DateTime orderDate, string shippingAddress, decimal totalAmount, string status)
    {
        string query = @"UPDATE Orders SET 
                    CustomerID = @customerId, 
                    OrderDate = @orderDate, 
                    ShippingAddress = @shippingAddress, 
                    TotalAmount = @totalAmount, 
                    Status = @status 
                    WHERE OrderID = @orderId;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@orderId", orderId);
                    command.Parameters.AddWithValue("@customerId", customerId);
                    command.Parameters.AddWithValue("@orderDate", orderDate);
                    command.Parameters.AddWithValue("@shippingAddress", shippingAddress);
                    command.Parameters.AddWithValue("@totalAmount", totalAmount);
                    command.Parameters.AddWithValue("@status", status);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error updating order: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }



    public DataTable SearchOrders(string searchTerm)
    {
        DataTable dt = new DataTable();
        // This query joins with Customers to allow searching by the customer's name
        string query = @"SELECT o.OrderID, o.CustomerID, o.OrderDate, o.ShippingAddress, o.TotalAmount, o.Status 
                     FROM Orders o
                     INNER JOIN Customers c ON o.CustomerID = c.CustomerID
                     WHERE c.CustomerName LIKE @searchTerm 
                        OR o.Status LIKE @searchTerm";

        // Also search by OrderID if the search term is a valid number
        if (int.TryParse(searchTerm, out _))
        {
            query += " OR o.OrderID = @orderId";
        }

        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");

                    if (int.TryParse(searchTerm, out int orderId))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@orderId", orderId);
                    }

                    adapter.Fill(dt);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error searching orders: " + ex.Message, "Data Retrieval Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return dt;
    }



    public void AddOrder(int customerId, DateTime orderDate, string shippingAddress, decimal totalAmount, string status)
    {
        string query = "INSERT INTO Orders (CustomerID, OrderDate, ShippingAddress, TotalAmount, Status) VALUES (@customerId, @orderDate, @shippingAddress, @totalAmount, @status);";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@customerId", customerId);
                    command.Parameters.AddWithValue("@orderDate", orderDate);
                    command.Parameters.AddWithValue("@shippingAddress", shippingAddress);
                    command.Parameters.AddWithValue("@totalAmount", totalAmount);
                    command.Parameters.AddWithValue("@status", status);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Order added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error adding order: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // --- Invoice Methods ---
    public DataTable GetInvoices()
    {
        DataTable dt = new DataTable();
        string query = "SELECT InvoiceID, OrderID, InvoiceDate, DueDate, PaymentDate, Amount, Status FROM Invoices;";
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
            MessageBox.Show("Error retrieving invoice data: " + ex.Message, "Data Retrieval Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return dt;
    }




    // --- Invoice Methods ---

    public DataRow GetInvoiceById(int invoiceId)
    {
        DataTable dt = new DataTable();
        string query = "SELECT * FROM Invoices WHERE InvoiceID = @invoiceId;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@invoiceId", invoiceId);
                    adapter.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0];
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error retrieving invoice data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return null;
    }

    public bool UpdateInvoice(int invoiceId, int orderId, DateTime invoiceDate, DateTime dueDate, DateTime? paymentDate, decimal amount, string status)
    {
        string query = @"UPDATE Invoices SET 
                    OrderID = @orderId, 
                    InvoiceDate = @invoiceDate, 
                    DueDate = @dueDate, 
                    PaymentDate = @paymentDate, 
                    Amount = @amount, 
                    Status = @status
                    WHERE InvoiceID = @invoiceId;";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@invoiceId", invoiceId);
                    command.Parameters.AddWithValue("@orderId", orderId);
                    command.Parameters.AddWithValue("@invoiceDate", invoiceDate);
                    command.Parameters.AddWithValue("@dueDate", dueDate);
                    // Handle nullable DateTime correctly
                    command.Parameters.AddWithValue("@paymentDate", (object)paymentDate ?? DBNull.Value);
                    command.Parameters.AddWithValue("@amount", amount);
                    command.Parameters.AddWithValue("@status", status);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error updating invoice: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }





    public DataTable SearchInvoices(string searchTerm)
    {
        DataTable dt = new DataTable();
        // This query joins across three tables to allow searching by customer name
        string query = @"SELECT i.InvoiceID, i.OrderID, i.InvoiceDate, i.DueDate, i.PaymentDate, i.Amount, i.Status 
                     FROM Invoices i
                     INNER JOIN Orders o ON i.OrderID = o.OrderID
                     INNER JOIN Customers c ON o.CustomerID = c.CustomerID
                     WHERE i.Status LIKE @searchTerm 
                        OR c.CustomerName LIKE @searchTerm";

        // Also search by ID if the search term is a valid number
        if (int.TryParse(searchTerm, out _))
        {
            query += " OR i.InvoiceID = @id OR i.OrderID = @id";
        }

        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@searchTerm", "%" + searchTerm + "%");

                    if (int.TryParse(searchTerm, out int id))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@id", id);
                    }

                    adapter.Fill(dt);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error searching invoices: " + ex.Message, "Data Retrieval Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return dt;
    }

    public void AddInvoice(int orderId, DateTime invoiceDate, DateTime dueDate, DateTime? paymentDate, decimal amount, string status)
    {
        string query = "INSERT INTO Invoices (OrderID, InvoiceDate, DueDate, PaymentDate, Amount, Status) VALUES (@orderId, @invoiceDate, @dueDate, @paymentDate, @amount, @status);";
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@orderId", orderId);
                    command.Parameters.AddWithValue("@invoiceDate", invoiceDate);
                    command.Parameters.AddWithValue("@dueDate", dueDate);
                    command.Parameters.AddWithValue("@paymentDate", (object)paymentDate ?? DBNull.Value);
                    command.Parameters.AddWithValue("@amount", amount);
                    command.Parameters.AddWithValue("@status", status);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Invoice added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error adding invoice: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public bool ChangeUserPassword(string username, string oldPassword, string newPassword)
    {
        // First, validate that the old password is correct
        if (!ValidateUser(username, oldPassword))
        {
            MessageBox.Show("The 'Old Password' you entered is incorrect.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        // If the old password is correct, hash the new one and update the database
        string newHashedPassword = HashPassword(newPassword);
        string query = "UPDATE Users SET PasswordHash = @newPasswordHash WHERE Username = @username;";

        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@newPasswordHash", newHashedPassword);
                    command.Parameters.AddWithValue("@username", username);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Your password has been changed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show("An error occurred while updating your password: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }
}