using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models;

[Table("Department")]
public partial class Department
{
    [Key]
    [Column("Dept_id")]
    public int DeptId { get; set; }

    [Column("Dept_Name")]
    [StringLength(50)]
    [Unicode(false)]
    public string DeptName { get; set; } = null!;

    [InverseProperty("Dept")]
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
