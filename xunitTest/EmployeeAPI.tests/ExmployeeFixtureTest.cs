using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace EmployeeAPI.tests;

public class EmployeeFixtureTests(EmployeeFixture fixture) : IClassFixture<EmployeeFixture>
{
    [Fact]
    public void GetAll_FromFixture_ReturnsEmployees()
    {
        // Act
        var result = fixture.Controller.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var employees = Assert.IsAssignableFrom<IEnumerable<Models.Employee>>(ok.Value);
        Assert.NotEmpty(employees);
    }

    [Fact]
    public void Create_WithFixtureEmployee_ReturnsCreatedAtAction()
    {
        // Arrange
        var employee = fixture.CreateSampleEmployee("Charlie");

        // Act
        var result = fixture.Controller.Create(employee);

        // Assert
        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var saved = Assert.IsType<Models.Employee>(created.Value);
        Assert.Equal("Charlie", saved.Name);
    }

    [Fact]
    public void GetById_MissingId_FromFixture_ReturnsNotFound()
    {
        // Act
        var result = fixture.Controller.GetById(99999);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }
}