using ado.net.console.employees.Configs;
using ado.net.console.employees.Data;

Console.Clear();

ConfigurationProgram configurationProgram = new ConfigurationProgram();

IEmployeeRepository repository = new EmployeeRepository(configurationProgram.GetConnectionString());
await repository.Create("Teste", "Programador", 3200.0m);

await repository.Select();
