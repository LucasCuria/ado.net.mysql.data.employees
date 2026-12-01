using MySql.Data.MySqlClient;

namespace ado.net.console.employees.Data;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly string _connectionString; 

    public EmployeeRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
    
    async public Task Select()
    {
        string query = "SELECT name, role, salary FROM employees";

        using (var connection = new MySqlConnection(_connectionString))
        using (var command = new MySqlCommand(query, connection))
        {
            try
            {
                await connection.OpenAsync();

                using (var employees = await command.ExecuteReaderAsync())
                {
                    while (await employees.ReadAsync())
                    {
                        Console.WriteLine($"=================");
                        Console.WriteLine($"Name: {employees["name"]}");
                        Console.WriteLine($"Role: {employees["role"]}");
                        Console.WriteLine($"Salary: R${employees["salary"]}");
                        Console.WriteLine($"=================");
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
        }
        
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