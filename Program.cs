using ado.net.console.employees.Configs;
using ado.net.console.employees.Data;
using ado.net.console.employees.Models;

Console.Clear();

ConfigurationProgram configurationProgram = new ConfigurationProgram();

IEmployeeRepository repository = new EmployeeRepository(configurationProgram.GetConnectionString());



Employee employee = new Employee
{
    Name = "Mark",
    Role = "Atendente",
    Salary = 1900.0m
};

var saved = await repository.Create(employee);

List<Employee> employees = await repository.Select();

foreach (var e in employees)
{
    Console.WriteLine("=================");
    Console.WriteLine($"Id: {e.Id}");
    Console.WriteLine($"Name: {e.Name}");
    Console.WriteLine($"Role: {e.Role}");
    Console.WriteLine($"Salary: R${e.Salary}");
}

Console.WriteLine("Usuario salvo foi: " + saved.Name);