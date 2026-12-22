namespace EventEase.Models;

/// <summary>The visitor's session: who they are and when the session began.</summary>
public class UserSession
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
}
