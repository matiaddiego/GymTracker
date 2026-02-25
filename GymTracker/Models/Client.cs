using System.ComponentModel.DataAnnotations;

namespace GymTracker.Models;

public class Client
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string FullName { get; set; } = "";

    [Required, EmailAddress, StringLength(120)]
    public string Email { get; set; } = "";

    public bool IsActive { get; set; } = true;

    public int? PlanId { get; set; }
    public Plan? Plan { get; set; }
}