// EmployeeService/Model/EnrollEmployeeRequest.cs
using System.ComponentModel.DataAnnotations;

namespace EmployeeTrainingApp.EmployeeService.Model;

public class EnrollEmployeeRequest
{
    [Range(1, int.MaxValue)]
    public int CourseId { get; set; }
}