using ado.net.console.employees.Configs;
using ado.net.console.employees.Data;
using ado.net.console.employees.Models;

Console.Clear();

ConfigurationProgram configurationProgram = new ConfigurationProgram();

IEmployeeRepository repository = new EmployeeRepository(configurationProgram.GetConnectionString());

List<Employee> employees = await repository.Select();


foreach (var e in employees)
{
    Console.WriteLine("=================");
    Console.WriteLine($"Id: {e.Id}");
    Console.WriteLine($"Name: {e.Name}");
    Console.WriteLine($"Role: {e.Role}");
    Console.WriteLine($"Salary: R${e.Salary}");
}