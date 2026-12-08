using EmployeeTrainingApp.Entity;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTrainingApp.DbContexts;

public class TrainingDbContext(DbContextOptions<TrainingDbContext> options)
    : DbContext(options)
{
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<EmployeeProfile> EmployeeProfiles => Set<EmployeeProfile>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(e =>
        {
            e.ToTable("Departments", "dbo");
            e.Property(x => x.Name).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Employee>(e =>
        {
            e.ToTable("Employees", "dbo");
            e.Property(x => x.Name).IsRequired().HasMaxLength(100);

            e.HasOne(x => x.Department)
                .WithMany(x => x.Employees)
                .HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<EmployeeProfile>(e =>
        {
            e.ToTable("EmployeeProfiles", "dbo");
            e.HasKey(x => x.EmployeeId);
            e.Property(x => x.EmergencyContactName).IsRequired().HasMaxLength(100);

            e.HasOne(x => x.Employee)
                .WithOne(x => x.Profile)
                .HasForeignKey<EmployeeProfile>(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Course>(e =>
        {
            e.ToTable("Courses", "dbo");
            e.Property(x => x.Title).IsRequired().HasMaxLength(150);
        });

        modelBuilder.Entity<Enrollment>(e =>
        {
            e.ToTable("Enrollments", "dbo");
            e.HasKey(x => new { x.EmployeeId, x.CourseId });
            e.Property(x => x.EnrolledAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");

            e.HasOne(x => x.Employee)
                .WithMany(x => x.Enrollments)
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Course)
                .WithMany(x => x.Enrollments)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}