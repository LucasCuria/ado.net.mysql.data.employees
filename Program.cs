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

Employee newEmployee = new Employee
{
    Id = employee.Id,
    Name = "Peter",
    Role = "Programador",
    Salary = 9000.0m
};

// var saved = await repository.Create(employee);

List<Employee> employees = await repository.Select();

foreach (var e in employees)
{
    Console.WriteLine("=================");
    Console.WriteLine($"Id: {e.Id}");
    Console.WriteLine($"Name: {e.Name}");
    Console.WriteLine($"Role: {e.Role}");
    Console.WriteLine($"Salary: R${e.Salary}");
}

Console.WriteLine($"O ID É {employee.Id}");

var employeee = await repository.SelectById(1);
Console.WriteLine(employeee.Id);
Console.WriteLine(employeee.Name);
Console.WriteLine(employeee.Role);

await repository.Update(newEmployee, employeee.Id);

foreach (var e in employees)
{
    Console.WriteLine("=================");
    Console.WriteLine($"Id: {e.Id}");
    Console.WriteLine($"Name: {e.Name}");
    Console.WriteLine($"Role: {e.Role}");
    Console.WriteLine($"Salary: R${e.Salary}");
}

