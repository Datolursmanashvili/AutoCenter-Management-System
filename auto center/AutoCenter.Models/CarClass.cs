using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace AutoCenter.Models;

public class CarClass
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string? AutoClass { get; set; }
    #region ForeignKey("Car")
    //[ForeignKey("Car"), NotNull]
    //public int CarId { get; set; }

    //[Required, NotNull]
    //public Car? Car { get; set; }
    #endregion
    [NotNull, Required]
    public Technician? Technician { get; set; }

    [NotNull, Required]
    public int TechnicianId { get; set; }
}
