using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace AutoCenter.Models;

public class Administrator : Employee
{
    [Required]
    public string? Position { get; set; }

    [Required]
    public string? Education { get; set; }

    [NotNull, Required]
    public Order? Order { get; set; }
}
