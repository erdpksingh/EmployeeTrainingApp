// EmployeeService/Repository/IEmployeeRepository.cs
using EmployeeTrainingApp.EmployeeService.Model;

namespace EmployeeTrainingApp.EmployeeService.Repository;

public enum EnrollStatus { Created, NotFound, Duplicate }

public interface IEmployeeRepository
{
    Task<List<EmployeeDto>> GetAllAsync(CancellationToken ct);
    Task<EmployeeDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> DepartmentExistsAsync(int id, CancellationToken ct);
    Task<int> CreateAsync(CreateEmployeeRequest request, CancellationToken ct);
    Task<bool> UpdateAsync(int id, UpdateEmployeeRequest request, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
    Task<(EnrollStatus Status, EnrollmentDto? Enrollment)> EnrollAsync(
        int employeeId, int courseId, CancellationToken ct);
}