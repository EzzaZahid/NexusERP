
using System.Data;
using Microsoft.Data.SqlClient;

namespace NexusERP_D2.Repositories
{
    public class ADODisconnectedRepository
    {
        private readonly string _connectionString;

        public ADODisconnectedRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Database connection string not found.");
        }

        // 1. Retrieve records into a DataSet.
        // The connection is automatically closed after Fill().
        public DataSet GetEmployees()
        {
            const string query = @"
                SELECT Id, EmployeeNumber, FullName,
                       Department, Designation, JoiningDate,
                       EmploymentStatus, ApplicationUserId
                FROM dbo.Employees";

            using var connection =
                new SqlConnection(_connectionString);

            using var adapter =
                new SqlDataAdapter(query, connection);

            // Include primary key information in the DataTable.
            adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;

            var dataSet = new DataSet();

            adapter.Fill(dataSet, "Employees");

            return dataSet;
        }

        // 2. Update a record using a disconnected DataTable.
        public int UpdateEmployeeStatus(int employeeId, string newStatus)
        {
            const string query = @"
                SELECT Id, EmployeeNumber, FullName,
                       Department, Designation, JoiningDate,
                       EmploymentStatus, ApplicationUserId
                FROM dbo.Employees";

            using var connection =
                new SqlConnection(_connectionString);

            using var adapter =
                new SqlDataAdapter(query, connection);

            adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;

            var table = new DataTable("Employees");

            // Retrieve data. The adapter closes the connection afterward.
            adapter.Fill(table);

            // Work with the in-memory data while disconnected.
            DataRow? employee = table.Rows.Find(employeeId);

            if (employee == null)
                return 0;

            employee["EmploymentStatus"] = newStatus;

            // Generate INSERT, UPDATE and DELETE commands
            // from the SELECT statement.
            using var commandBuilder =
                new SqlCommandBuilder(adapter);

            // Send the modified DataRow back to SQL Server.
            return adapter.Update(table);
        }
    }
}
