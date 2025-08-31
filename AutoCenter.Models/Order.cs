using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace AutoCenter.Models;

public class Order
{
    [Key]
    public int Id { get; set; }

    [Required]
    public double OrderPrice { get; set; }

    [Required, NotNull]
    public Car? Cars { get; set; }

    [ForeignKey("Car"), NotNull]
    public int CarId { get; set; }
    [Required]
    public DateTime StartOrder { get; set; }

    [Required]
    public DateTime EndOrder { get; set; }

    [NotNull, Required]
    public int AdministratorId { get; set; }

    [NotNull, Required]
    public Administrator? Administrator { get; set; }
}
