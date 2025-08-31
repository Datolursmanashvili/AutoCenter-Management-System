using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace AutoCenter.Models;

public class Car
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string? Brand { get; set; }

    [Required]
    public string? CarModel { get; set; }

    [Required]
    public string? Color { get; set; }

    [ForeignKey("CarClass"), NotNull]
    public int CarClassId { get; set; }

    [Required, NotNull]
    public CarClass? CarClass { get; set; }
    [Required]
    public string? GovernmentNumber { get; set; }

    [Required]
    public double? OneDayRentPrice { get; set; }

}
