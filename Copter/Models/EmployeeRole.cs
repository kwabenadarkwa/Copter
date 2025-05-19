namespace Copter.Models;

using System.Collections.Generic;

public class EmployeeRole
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;


    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}