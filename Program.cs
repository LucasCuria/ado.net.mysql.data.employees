using ado.net.console.employees.Configs;
using ado.net.console.employees.Data;
using ado.net.console.employees.Models;

Console.Clear();

ConfigurationProgram configurationProgram = new ConfigurationProgram();

IEmployeeRepository repository = new EmployeeRepository(configurationProgram.GetConnectionString());
