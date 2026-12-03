using ado.net.console.employees.Data;

namespace ado.net.console.employees.UI;

public class ConfigurationUI : IConfigurationUI
{
    private readonly EmployeeRepository _repositoryEmployee;

    public ConfigurationUI(EmployeeRepository repository)
    {
        _repositoryEmployee = repository;
    }
    
    public async Task Menu()
    {
        Console.Clear();
        
        Console.WriteLine("================");
        Console.WriteLine("MENU EMPLOYEES");
        Console.WriteLine("1 - List all employees");
        Console.WriteLine("2 - Find employee by id");
        Console.WriteLine("3 - Insert new employee");
        Console.WriteLine("4 - Update a employee");
        Console.WriteLine("5 - Delete a employee");
        Console.WriteLine("0 - Exit program");
        Console.WriteLine("================");
        
        Console.Write("Choose a option: ");
        int option = Convert.ToInt32(Console.ReadLine());
        
        await HandlerMenu(option);
        
    }

    private async Task HandlerMenu(int option)
    {
        switch (option)
        {
            case 1:
                await List();
                break;
            case 2:
                await FindById();
                break;
            case 3:
                await Insert();
                break;
            case 4:
                await Update();
                break;
            case 5:
                await Delete();
                break;
            case 0:
                System.Environment.Exit(0);
                break;
            default:
                await Menu();
                break;
        }
    }

    public async Task List()
    {
        Console.Clear();
        
        Console.WriteLine("================");
        Console.WriteLine("List of Employees:");
        var employees = await _repositoryEmployee.Select();
        foreach (var employee in employees)
        {
            Console.WriteLine($"Id: {employee.Id}"); 
            Console.WriteLine($"Name: {employee.Name}"); 
            Console.WriteLine($"Role: {employee.Role}"); 
            Console.WriteLine($"Salary: {employee.Salary}"); 
            Console.WriteLine("================");
        }

        Console.ReadLine();
        await Menu();
        
    }

    public async Task FindById()
    {
        Console.Clear();
        
        Console.WriteLine("================");
        Console.Write("Write ID of employee: ");
        int prompt = Convert.ToInt32(Console.ReadLine());

        try
        {
            var employee = await _repositoryEmployee.SelectById(prompt) ?? throw new NullReferenceException("Employee not found!");

        
            Console.Clear();
            Console.WriteLine("================");
        
        
            Console.WriteLine($"Id: {employee.Id}");
            Console.WriteLine($"Name: {employee.Name}");
            Console.WriteLine($"Role: {employee.Role}");
            Console.WriteLine($"Salary: {employee.Salary}");
        
            Console.WriteLine("================");

            Console.ReadLine();
            await Menu();
        }
        catch (NullReferenceException e)
        {
            Console.WriteLine(e.Message);
            Console.ReadLine();
            await FindById();
        }
       
    }

    public async Task Insert()
    {
        Console.Clear();
        
        Console.WriteLine("================");
        Console.Write("Write ID of employee: ");
        int prompt = Convert.ToInt32(Console.ReadLine());

        try
        {
            var employee = await _repositoryEmployee.SelectById(prompt) ?? throw new NullReferenceException("Employee not found!");

        
            Console.Clear();
            Console.WriteLine("================");
        
        
            Console.WriteLine($"Id: {employee.Id}");
            Console.WriteLine($"Name: {employee.Name}");
            Console.WriteLine($"Role: {employee.Role}");
            Console.WriteLine($"Salary: {employee.Salary}");
        
            Console.WriteLine("================");

            Console.ReadLine();
            await Menu();
        }
        catch (NullReferenceException e)
        {
            Console.WriteLine(e.Message);
            Console.ReadLine();
            await FindById();
        }
    }

    public Task Update()
    {
        throw new NotImplementedException();
    }

    public Task Delete()
    {
        throw new NotImplementedException();
    }
}