using EmployeeAPI.Controllers;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace EmployeeAPI.tests;

public class EmployeeControllerTests
{
    [Fact]
    public void GetAll_ReturnsEmployees()
    {
        var controller = new EmployeeController();

        var result = controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var employees = Assert.IsAssignableFrom<IEnumerable<Employee>>(ok.Value);
        Assert.NotEmpty(employees);
    }

    [Fact]
    public void GetById_ExistingId_ReturnsOk()
    {
        var controller = new EmployeeController();

        var result = controller.GetById(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var employee = Assert.IsType<Employee>(ok.Value);
        Assert.Equal(1, employee.EmployeeId);
    }

    [Fact]
    public void GetById_MissingId_ReturnsNotFound()
    {
        var controller = new EmployeeController();

        var result = controller.GetById(99999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public void Create_AddsEmployee_AndReturnsCreatedAtAction()
    {
        var controller = new EmployeeController();
        var newEmployee = new Employee
        {
            Name = "Diana",
            Dept = "QA",
            Email = "diana@example.com",
            Salary = 62000m
        };

        var result = controller.Create(newEmployee);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var saved = Assert.IsType<Employee>(created.Value);
        Assert.Equal("Diana", saved.Name);
    }
}