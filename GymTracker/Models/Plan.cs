using System.ComponentModel.DataAnnotations;

namespace GymTracker.Models;

public class Plan
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = "";

    [Range(0, 999999)]
    public decimal Price { get; set; }

    [Range(1, 3650)]
    public int DurationDays { get; set; } = 30;
}