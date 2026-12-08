using System;

namespace EmployeeTrainingApp.Entity;

public class Enrollment
{
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public DateTime EnrolledAtUtc { get; set; }
}