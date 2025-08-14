using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models;

[Table("Employee")]
public partial class Employee
{
    [Key]
    public int Empid { get; set; }

    [Column("Emp_name")]
    [StringLength(50)]
    [Unicode(false)]
    public string? EmpName { get; set; }

    [StringLength(256)]
    [Unicode(false)]
    public string? Address { get; set; }

    public long? Phone { get; set; }

    [Column("Dept_id")]
    public int? DeptId { get; set; }

    [ForeignKey("DeptId")]
    [InverseProperty("Employees")]
    public virtual Department? Dept { get; set; }
}
