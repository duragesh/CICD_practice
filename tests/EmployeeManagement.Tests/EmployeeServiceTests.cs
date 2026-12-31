using EmployeeManagement.Api.Models;
using EmployeeManagement.Api.Services;
using Xunit;
namespace EmployeeManagement.Tests;
public class EmployeeServiceTests
{
    [Fact]
    public void CreateAndGet_ReturnsEmployee()
    {
        var service = new EmployeeService();
        var created = service.Create(new EmployeeRequest("Asha", "ITS"));
        Assert.Equal("Asha", service.Get(created.Id)?.Name);
    }
    [Fact]
    public void Update_ChangesDepartment()
    {
        var service = new EmployeeService();
        var employee = service.Create(new EmployeeRequest("Asha", "IT"));
        var updated = service.Update(employee.Id, new EmployeeRequest("Asha", "HR"));
        Assert.Equal("HR", updated?.Department);
    }
    [Fact]
    public void Delete_RemovesEmployee()
    {
        var service = new EmployeeService();
        var employee = service.Create(new EmployeeRequest("Asha", "IT"));
        Assert.True(service.Delete(employee.Id));
        Assert.Null(service.Get(employee.Id));
    }
    [Fact]
    public void MissingEmployee_ReturnsNull()
    {
        Assert.Null(new EmployeeService().Get(999));
    }
}
