using EventEase.Models;

namespace EventEase.Services;

/// <summary>
/// Tracks the current visitor's session and keeps it in browser storage,
/// so it survives page refreshes and browser restarts.
/// </summary>
public class UserSessionService(BrowserStorage storage)
{
    private const string StorageKey = "eventease.session";

    public UserSession? Current { get; private set; }

    /// <summary>Raised whenever the session starts, changes or ends.</summary>
    public event Action? Changed;

    public async Task InitializeAsync()
    {
        var stored = await storage.GetAsync(StorageKey, AppJsonContext.Default.UserSession);
        Current = stored is { Email.Length: > 0 } ? stored : null;
    }

    /// <summary>Starts a session, or updates the name and email of the running one.</summary>
    public async Task StartOrUpdateAsync(string fullName, string email)
    {
        Current = new UserSession
        {
            FullName = fullName,
            Email = email,
            StartedAt = Current?.StartedAt ?? DateTime.Now
        };
        await storage.SetAsync(StorageKey, Current, AppJsonContext.Default.UserSession);
        Changed?.Invoke();
    }

    public async Task EndAsync()
    {
        Current = null;
        await storage.RemoveAsync(StorageKey);
        Changed?.Invoke();
    }
}
