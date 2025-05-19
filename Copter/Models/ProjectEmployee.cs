namespace Copter.Models;

public class ProjectEmployee
{
    public int ProjectEmployeeId { get; set; }
    public int EmployeeId { get; set; }
    public int ProjectId { get; set; }

    public Employee? Employee { get; set; }
    public Project? Project { get; set; }
}