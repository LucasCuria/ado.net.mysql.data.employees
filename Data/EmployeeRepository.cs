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
    
    public async Task<List<Employee>> Select()
    {
        string query = "SELECT id, name, role, salary FROM employees";
        List<Employee> employees = new List<Employee>();

        using var connection = new MySqlConnection(_connectionString) ;
        using var command = new MySqlCommand(query, connection);
        await connection.OpenAsync();

        using var reader = (MySqlDataReader) await command.ExecuteReaderAsync() ;
        
        while (await reader.ReadAsync())
        {
            var employee = Map(reader);
            
            employees.Add(employee);
        }

        return employees;
    }

    public async Task<Employee?> SelectById(int employeeId)
    {
        string query = "SELECT id, name, role, salary FROM employees WHERE id = @id";
        
        using var connection = new MySqlConnection(_connectionString) ;
        using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@id", employeeId);
        
        await connection.OpenAsync();

        using var reader = (MySqlDataReader) await command.ExecuteReaderAsync() ;
        
        if (await reader.ReadAsync())
        {
            return Map(reader);
        }

        return null;
    }

    public async Task<Employee> Create(Employee employee)
    {
        string query = "INSERT INTO employees (name, role, salary) VALUES (@name, @role, @salary)";

        using var connection = new MySqlConnection(_connectionString) ;
        using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@name", employee.Name);
        command.Parameters.AddWithValue("@role", employee.Role);
        command.Parameters.AddWithValue("@salary", employee.Salary);
        
        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();

        employee.Id = (int)command.LastInsertedId;

        return employee;
    }

    public async Task<Employee?> Update(Employee employee)
    {
        string query = "UPDATE employees SET name = @name, role = @role, salary = @salary WHERE id = @id";

        using var connection = new MySqlConnection(_connectionString);
        using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@name", employee.Name);
        command.Parameters.AddWithValue("@role", employee.Role);
        command.Parameters.AddWithValue("@salary", employee.Salary);
        command.Parameters.AddWithValue("@id", employee.Id);

        await connection.OpenAsync();
        int lines = await command.ExecuteNonQueryAsync();

        return lines > 0 ? employee : null;
    }

    public async Task<bool> Delete(int employeeId)
    {
        string query = "DELETE FROM employees WHERE id = @id";
        
        using var connection = new MySqlConnection(_connectionString);
        using var command = new MySqlCommand(query, connection);

        command.Parameters.AddWithValue("@id", employeeId);

        await connection.OpenAsync();
        int lines = await command.ExecuteNonQueryAsync();
        
        return lines > 0;
    }
    
    private static Employee Map(MySqlDataReader reader) => new Employee
    {
        Id = reader.GetInt32("id"),
        Name = reader.GetString("name"),
        Role = reader.GetString("role"),
        Salary = reader.IsDBNull(reader.GetOrdinal("salary")) ? null : reader.GetDecimal("salary")
    };
}