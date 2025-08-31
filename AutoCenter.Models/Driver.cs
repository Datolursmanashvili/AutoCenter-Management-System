using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace AutoCenter.Models;

public class Driver : Employee
{

    [Required]
    public ulong? LicenseNumber { get; set; }

    [Required]
    public string? LicenseCategory { get; set; }

    [Required, NotNull]
    public ICollection<Car>? Cars { get; set; }
}
