namespace EmployeeManagement.Api.Models;
public record Employee(int Id, string Name, string Department);
public record EmployeeRequest(string Name, string Department);
