using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EntityDataBaseFirst.Models;

public partial class Employee
{
    [DisplayName("Employee Id")]
    [Required]
    public int? EmployeeId { get; set; }
    [DisplayName("Employee Name")]
    [Required]
    public string? EmployeeName { get; set; }
    [Required]
    public int? EmployeeAge { get; set; }

    public int? Employeesalary { get; set; }
}
