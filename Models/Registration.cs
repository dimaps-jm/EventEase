using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class Registration
{
    public const int MaxAttendees = 10;

    public Guid Id { get; set; } = Guid.NewGuid();

    public int EventId { get; set; }

    [Required(ErrorMessage = "Please enter your name.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(254, ErrorMessage = "Email must be at most 254 characters.")]
    public string Email { get; set; } = string.Empty;

    [Range(1, MaxAttendees, ErrorMessage = "You can register between 1 and 10 attendees.")]
    public int Attendees { get; set; } = 1;

    public DateTime RegisteredAt { get; set; }

    /// <summary>True once the party has been checked in at the event.</summary>
    public bool Attended { get; set; }
}
