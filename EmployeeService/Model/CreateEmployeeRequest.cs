// EmployeeService/Model/CreateEmployeeRequest.cs
using System.ComponentModel.DataAnnotations;

namespace EmployeeTrainingApp.EmployeeService.Model;

public class CreateEmployeeRequest
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int DepartmentId { get; set; }

    [StringLength(100)]
    public string? EmergencyContactName { get; set; }
}