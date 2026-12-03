using ado.net.console.employees.Configs;
using ado.net.console.employees.Data;
using ado.net.console.employees.Models;
using ado.net.console.employees.UI;

Console.Clear();

ConfigurationProgram configurationProgram = new ConfigurationProgram();

EmployeeRepository repository = new EmployeeRepository(configurationProgram.GetConnectionString());

ConfigurationUI UI = new ConfigurationUI(repository);

await UI.Menu();