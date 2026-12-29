using EmployeeAPI.Controllers;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace EmployeeAPI.tests;

public class EmployeeTheoryTest
{
    [Theory]
    [InlineData(1, true)]
    [InlineData(2, true)]
    [InlineData(99999, false)]
    [InlineData(-1, false)]
    public void GetById_ReturnsExpectedStatus(int id, bool shouldExist)
    {
        // Arrange
        var controller = new EmployeeController();

        // Act
        var result = controller.GetById(id);

        // Assert
        if (shouldExist)
        {
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var employee = Assert.IsType<Employee>(ok.Value);
            Assert.Equal(id, employee.EmployeeId);
        }
        else
        {
            Assert.IsType<NotFoundResult>(result.Result);
        }
    }

    [Theory]
    [InlineData("Charlie", "Finance", "charlie@example.com", 68000)]
    [InlineData("Diana", "QA", "diana@example.com", 62000)]
    public void Create_AddsEmployee_AndReturnsCreatedAtAction(
        string name,
        string dept,
        string email,
        decimal salary)
    {
        // Arrange
        var controller = new EmployeeController();
        var employee = new Employee
        {
            Name = name,
            Dept = dept,
            Email = email,
            Salary = salary
        };

        // Act
        var result = controller.Create(employee);

        // Assert
        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var saved = Assert.IsType<Employee>(created.Value);
        Assert.Equal(name, saved.Name);
        Assert.Equal(dept, saved.Dept);
        Assert.Equal(email, saved.Email);
        Assert.Equal(salary, saved.Salary);
        Assert.True(saved.EmployeeId > 0);
    }

    [Theory]
    [InlineData(99999)]
    [InlineData(-5)]
    public void Delete_MissingId_ReturnsNotFound(int id)
    {
        // Arrange
        var controller = new EmployeeController();

        // Act
        var result = controller.Delete(id);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}