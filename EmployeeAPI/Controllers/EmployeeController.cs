using EmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private static readonly List<Employee> Employees =
    [
        new() { EmployeeId = 1, Name = "Alice", Dept = "Engineering", Email = "alice@example.com", Salary = 75000m },
        new() { EmployeeId = 2, Name = "Bob", Dept = "HR", Email = "bob@example.com", Salary = 60000m }
    ];

    [HttpGet]
    public ActionResult<IEnumerable<Employee>> GetAll() => Ok(Employees);

    [HttpGet("{id:int}")]
    public ActionResult<Employee> GetById(int id)
    {
        var employee = Employees.FirstOrDefault(e => e.EmployeeId == id);
        return employee is null ? NotFound() : Ok(employee);
    }

    // POST: api/employee
    [HttpPost]
    public ActionResult<Employee> Create([FromBody] Employee employee)
    {
        var nextId = Employees.Count == 0 ? 1 : Employees.Max(e => e.EmployeeId) + 1;
        employee.EmployeeId = nextId;

        Employees.Add(employee);
        return CreatedAtAction(nameof(GetById), new { id = employee.EmployeeId }, employee);
    }

    // PUT: api/employee/{id}
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Employee updatedEmployee)
    {
        var existing = Employees.FirstOrDefault(e => e.EmployeeId == id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.Name = updatedEmployee.Name;
        existing.Dept = updatedEmployee.Dept;
        existing.Email = updatedEmployee.Email;
        existing.Salary = updatedEmployee.Salary;

        return NoContent();
    }

    // DELETE: api/employee/{id}
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var existing = Employees.FirstOrDefault(e => e.EmployeeId == id);
        if (existing is null)
        {
            return NotFound();
        }

        Employees.Remove(existing);
        return NoContent();
    }
}