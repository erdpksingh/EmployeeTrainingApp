namespace EmployeeTrainingApp.Entity;

public class EmployeeProfile
{
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    public string EmergencyContactName { get; set; } = string.Empty;
}