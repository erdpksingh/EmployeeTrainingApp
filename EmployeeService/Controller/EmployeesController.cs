using EmployeeTrainingApp.EmployeeService.Model;
using EmployeeTrainingApp.EmployeeService.Repository;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTrainingApp.EmployeeService.Controller;

[ApiController]
[Route("api/employees")]
public class EmployeesController(IEmployeeRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<EmployeeDto>>> GetAll(CancellationToken ct) =>
        Ok(await repository.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeeDto>> GetById(int id, CancellationToken ct)
    {
        var employee = await repository.GetByIdAsync(id, ct);
        if (employee is null)
            return NotFound();

        return Ok(employee);
    }

    [HttpPost]
    public async Task<ActionResult<EmployeeDto>> Create(
        CreateEmployeeRequest request, CancellationToken ct)
    {
        if (!await repository.DepartmentExistsAsync(request.DepartmentId, ct))
            return BadRequest("Department does not exist.");

        var id = await repository.CreateAsync(request, ct);
        var employee = await repository.GetByIdAsync(id, ct);

        return CreatedAtAction(nameof(GetById), new { id }, employee);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, UpdateEmployeeRequest request, CancellationToken ct)
    {
        if (!await repository.DepartmentExistsAsync(request.DepartmentId, ct))
            return BadRequest("Department does not exist.");

        if (!await repository.UpdateAsync(id, request, ct))
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        if (!await repository.DeleteAsync(id, ct))
            return NotFound();

        return NoContent();
    }

    [HttpPost("{id:int}/enrolments")]
    public async Task<IActionResult> Enroll(
        int id, EnrollEmployeeRequest request, CancellationToken ct)
    {
        if (id <= 0)
            return BadRequest("Employee ID must be positive.");

        var result = await repository.EnrollAsync(id, request.CourseId, ct);

        return result.Status switch
        {
            EnrollStatus.NotFound => NotFound("Employee or course not found."),
            EnrollStatus.Duplicate => Conflict("Employee is already enrolled."),
            _ => StatusCode(StatusCodes.Status201Created, result.Enrollment)
        };
    }
}