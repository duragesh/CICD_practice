using System.Collections.Concurrent;
using EmployeeManagement.Api.Models;
namespace EmployeeManagement.Api.Services;
public interface IEmployeeService
{
    IReadOnlyCollection<Employee> GetAll();
    Employee? Get(int id);
    Employee Create(EmployeeRequest request);
    Employee? Update(int id, EmployeeRequest request);
    bool Delete(int id);
}
public class EmployeeService : IEmployeeService
{
    private readonly ConcurrentDictionary<int, Employee> _employees = new();
    private int _nextId;
    public IReadOnlyCollection<Employee> GetAll() => _employees.Values.OrderBy(e => e.Id).ToArray();
    public Employee? Get(int id) => _employees.TryGetValue(id, out var e) ? e : null;
    public Employee Create(EmployeeRequest request)
    {
        var employee = new Employee(Interlocked.Increment(ref _nextId), request.Name.Trim(), request.Department.Trim());
        _employees[employee.Id] = employee;
        return employee;
    }
    public Employee? Update(int id, EmployeeRequest request)
    {
        while (_employees.TryGetValue(id, out var current))
        {
            var updated = new Employee(id, request.Name.Trim(), request.Department.Trim());
            if (_employees.TryUpdate(id, updated, current)) return updated;
        }
        return null;
    }
    public bool Delete(int id) => _employees.TryRemove(id, out _);
}
