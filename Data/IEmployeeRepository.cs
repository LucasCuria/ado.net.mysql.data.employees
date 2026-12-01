using ado.net.console.employees.Models;

namespace ado.net.console.employees.Data;

public interface IEmployeeRepository
{
    Task<List<Employee>> Select();
    Task Create(string name, string role, decimal salary);
    Task Update(int id, string name, string role, decimal salary);
    Task Delete(int id);
}