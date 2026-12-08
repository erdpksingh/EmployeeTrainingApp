using EmployeeTrainingApp.DbContexts;
using EmployeeTrainingApp.EmployeeService.Model;
using EmployeeTrainingApp.Entity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTrainingApp.EmployeeService.Repository;

public class EmployeeRepository(TrainingDbContext db) : IEmployeeRepository
{
    private IQueryable<EmployeeDto> Project(IQueryable<Employee> employees) =>
        employees.Select(e => new EmployeeDto(
            e.Id,
            e.Name,
            e.DepartmentId,
            e.Department.Name,
            e.Profile == null ? null : e.Profile.EmergencyContactName,
            e.Enrollments.OrderBy(x => x.CourseId)
                .Select(x => new EnrollmentDto(
                    x.CourseId, x.Course.Title, x.EnrolledAtUtc))
                .ToList()));

    public Task<List<EmployeeDto>> GetAllAsync(CancellationToken ct) =>
        Project(db.Employees.AsNoTracking().OrderBy(e => e.Id)).ToListAsync(ct);

    public Task<EmployeeDto?> GetByIdAsync(int id, CancellationToken ct) =>
        Project(db.Employees.AsNoTracking().Where(e => e.Id == id))
            .SingleOrDefaultAsync(ct);

    public Task<bool> DepartmentExistsAsync(int id, CancellationToken ct) =>
        db.Departments.AnyAsync(d => d.Id == id, ct);

    public async Task<int> CreateAsync(CreateEmployeeRequest request, CancellationToken ct)
    {
        var employee = new Employee
        {
            Name = request.Name.Trim(),
            DepartmentId = request.DepartmentId
        };

        if (!string.IsNullOrWhiteSpace(request.EmergencyContactName))
        {
            employee.Profile = new EmployeeProfile
            {
                EmergencyContactName = request.EmergencyContactName.Trim()
            };
        }

        db.Employees.Add(employee);
        await db.SaveChangesAsync(ct);
        return employee.Id;
    }

    public async Task<bool> UpdateAsync(
        int id, UpdateEmployeeRequest request, CancellationToken ct)
    {
        var employee = await db.Employees.Include(e => e.Profile)
            .SingleOrDefaultAsync(e => e.Id == id, ct);

        if (employee is null)
            return false;

        employee.Name = request.Name.Trim();
        employee.DepartmentId = request.DepartmentId;
        var contact = request.EmergencyContactName?.Trim();

        if (string.IsNullOrEmpty(contact))
        {
            if (employee.Profile is not null)
            {
                db.EmployeeProfiles.Remove(employee.Profile);
                employee.Profile = null;
            }
        }
        else if (employee.Profile is null)
        {
            employee.Profile = new EmployeeProfile
            {
                EmployeeId = employee.Id,
                EmergencyContactName = contact
            };
        }
        else
        {
            employee.Profile.EmergencyContactName = contact;
        }

        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct) =>
        await db.Employees.Where(e => e.Id == id).ExecuteDeleteAsync(ct) > 0;

    public async Task<(EnrollStatus Status, EnrollmentDto? Enrollment)> EnrollAsync(
        int employeeId, int courseId, CancellationToken ct)
    {
        if (!await db.Employees.AnyAsync(e => e.Id == employeeId, ct))
            return (EnrollStatus.NotFound, null);

        var course = await db.Courses.AsNoTracking()
            .SingleOrDefaultAsync(c => c.Id == courseId, ct);

        if (course is null)
            return (EnrollStatus.NotFound, null);

        var enrollment = new Enrollment
        {
            EmployeeId = employeeId,
            CourseId = courseId,
            EnrolledAtUtc = DateTime.UtcNow
        };

        db.Enrollments.Add(enrollment);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when
            (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return (EnrollStatus.Duplicate, null);
        }
        catch (DbUpdateException ex) when
            (ex.InnerException is SqlException { Number: 547 })
        {
            // Employee was deleted after the existence check.
            return (EnrollStatus.NotFound, null);
        }

        return (EnrollStatus.Created,
            new EnrollmentDto(course.Id, course.Title, enrollment.EnrolledAtUtc));
    }
}