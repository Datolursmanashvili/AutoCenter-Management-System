using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoCenter.Models;

public class Technician : Employee
{

    [Required]
    public string? Education { get; set; }

    [Required]
    public string? Experience { get; set; }

    [NotNull, Required]
    public bool CarResponsibility { get; set; } = false;

    [NotNull, Required]
    public virtual CarClass? CarClass { get; set; }

}
