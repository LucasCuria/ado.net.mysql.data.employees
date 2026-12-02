using ado.net.console.employees.Models;

namespace ado.net.console.employees.Data;

public interface IEmployeeRepository
{
    Task<List<Employee>> Select();
    Task<Employee?> SelectById(int employeeId);
    Task<Employee> Create(Employee employee);
    Task<Employee?> Update(Employee employee, int employeeId);
    Task Delete(int employeeId);
}