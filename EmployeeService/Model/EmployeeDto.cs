// EmployeeService/Model/EmployeeDto.cs
namespace EmployeeTrainingApp.EmployeeService.Model;

public record EmployeeDto(
    int Id, string Name, int DepartmentId, string DepartmentName,
    string? EmergencyContactName, List<EnrollmentDto> Courses);

public record EnrollmentDto(int CourseId, string Title, DateTime EnrolledAtUtc);