namespace ado.net.console.employees.UI;

public interface IConfigurationUI
{
    public Task Menu();
    public Task List();
    public Task FindById();
    public Task Insert();
    public Task Update();
    public Task Delete();
}