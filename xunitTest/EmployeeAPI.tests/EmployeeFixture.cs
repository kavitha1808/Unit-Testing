using EmployeeAPI.Controllers;
using EmployeeAPI.Models;

namespace EmployeeAPI.tests;

public class EmployeeFixture
{
    public EmployeeController Controller { get; }

    public EmployeeFixture()
    {
        Controller = new EmployeeController();
    }

    public Employee CreateSampleEmployee(
        string name = "Charlie",
        string dept = "Engineering",
        string email = "charlie@example.com",
        decimal salary = 70000m) => new()
    {
        Name = name,
        Dept = dept,
        Email = email,
        Salary = salary
    };
}