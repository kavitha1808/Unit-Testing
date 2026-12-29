using EmployeeAPI.Controllers;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace EmployeeAPI.tests;

public class EmployeeControllerTests
{
    [Fact]
    public void GetAll_ReturnsSeededEmployees()
    {
        // Arrange
        var controller = new EmployeeController();

        // Act
        var result = controller.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var employees = Assert.IsAssignableFrom<IEnumerable<Employee>>(ok.Value);
        Assert.NotEmpty(employees);
    }

    [Fact]
    public void GetById_ExistingId_ReturnsOk()
    {
        // Arrange
        var controller = new EmployeeController();

        // Act
        var result = controller.GetById(1);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var employee = Assert.IsType<Employee>(ok.Value);
        Assert.NotNull(employee);
        Assert.Equal(1, employee.EmployeeId);
        Assert.NotEqual("Invalid", employee.Name);
    }

    [Fact]
    public void GetById_MissingId_ReturnsNotFound()
    {
        // Arrange
        var controller = new EmployeeController();

        // Act
        var result = controller.GetById(99999);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public void Create_AddsEmployee_AndReturnsCreatedAtAction()
    {
        // Arrange
        var controller = new EmployeeController();
        var newEmployee = new Employee
        {
            Name = "Diana",
            Dept = "QA",
            Email = "diana@example.com",
            Salary = 62000m
        };

        // Act
        var result = controller.Create(newEmployee);

        // Assert
        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var saved = Assert.IsType<Employee>(created.Value);
        Assert.Equal("Diana", saved.Name);
        Assert.True(saved.EmployeeId > 0);
    }

    [Fact]
    public void Update_ExistingId_ReturnsNoContent()
    {
        // Arrange
        var controller = new EmployeeController();
        var updated = new Employee
        {
            EmployeeId = 1,
            Name = "Alice Test",
            Dept = "Engineering",
            Email = "alice.test@example.com",
            Salary = 80000m
        };

        // Act
        var result = controller.Update(1, updated);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void Delete_MissingId_ReturnsNotFound()
    {
        // Arrange
        var controller = new EmployeeController();

        // Act
        var result = controller.Delete(99999);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void AssertCheatSheet_Examples()
    {
        // Arrange
        var emptyList = new List<Employee>();
        var departments = new[] { "Engineering", "HR", "QA" };
        bool isValidSalary = 75000m > 0;
        bool isNegativeId = -1 > 0;

        // Act & Assert
        Assert.True(isValidSalary);
        Assert.False(isNegativeId);
        Assert.Empty(emptyList);
        Assert.NotEmpty(departments);
        Assert.Contains("HR", departments);
        Assert.DoesNotContain("Finance", departments);
        Assert.Throws<DivideByZeroException>(() =>
        {
            int zero = 0;
            _ = 10 / zero;
        });
    }
}