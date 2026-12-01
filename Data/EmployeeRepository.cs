using ado.net.console.employees.Models;
using MySql.Data.MySqlClient;

namespace ado.net.console.employees.Data;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly string _connectionString; 

    public EmployeeRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
    
    async public Task<List<Employee>> Select()
    {
        string query = "SELECT id, name, role, salary FROM employees";
        List<Employee> employees = new List<Employee>();

        using var connection = new MySqlConnection(_connectionString) ;
        using var command = new MySqlCommand(query, connection);
        await connection.OpenAsync();

        using var reader = (MySqlDataReader) await command.ExecuteReaderAsync() ;
        
        while (await reader.ReadAsync())
        {
            var employee = new Employee();
            employee.Id = reader.GetInt32("id");
            employee.Name = reader.GetString("name");
            employee.Role = reader.GetString("role");
            employee.Salary = reader.IsDBNull(reader.GetOrdinal("salary")) ? null : reader.GetDecimal("salary");
            
            employees.Add(employee);
        }

        return employees;
    }

    async public Task Create(string name, string role, decimal salary)
    {
        string query = "INSERT INTO employees (name, role, salary) VALUES (@name, @role, @salary)";
        
        using (var connection = new MySqlConnection(_connectionString))
        using (var command = new MySqlCommand(query, connection))
        {

            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@role", role);
            command.Parameters.AddWithValue("@salary", salary);
            
            try
            {
                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
        }
        
    }

    public Task Update(int id, string name, string role, decimal salary)
    {
        throw new NotImplementedException();
    }

    public Task Delete(int id)
    {
        throw new NotImplementedException();
    }
}