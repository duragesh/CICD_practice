using EmployeeManagement.Api.Models;
using EmployeeManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;
namespace EmployeeManagement.Api.Controllers;
[ApiController]
[Route("api/employees")]
public class EmployeesController(IEmployeeService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyCollection<Employee>> GetAll() => Ok(service.GetAll());
    [HttpGet("{id:int}")]
    public ActionResult<Employee> Get(int id) => service.Get(id) is { } employee ? Ok(employee) : NotFound();
    [HttpPost]
    public ActionResult<Employee> Create(EmployeeRequest request)
    {
        if (!Valid(request)) return BadRequest("Name and department are required.");
        var employee = service.Create(request);
        return CreatedAtAction(nameof(Get), new { id = employee.Id }, employee);
    }
    [HttpPut("{id:int}")]
    public ActionResult<Employee> Update(int id, EmployeeRequest request)
    {
        if (!Valid(request)) return BadRequest("Name and department are required.");
        return service.Update(id, request) is { } employee ? Ok(employee) : NotFound();
    }
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) => service.Delete(id) ? NoContent() : NotFound();
    private static bool Valid(EmployeeRequest request) =>
        !string.IsNullOrWhiteSpace(request.Name) && !string.IsNullOrWhiteSpace(request.Department);
}
