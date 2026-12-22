using EventEase.Models;

namespace EventEase.Services;

public enum RegistrationResult
{
    Success,
    EventNotFound,
    AlreadyRegistered,
    NotEnoughPlaces
}

/// <summary>
/// Stores registrations and tracks attendance per event. Data is kept in
/// browser storage; replace with HTTP calls when a backend exists.
/// </summary>
public class RegistrationService(BrowserStorage storage, EventService events)
{
    private const string StorageKey = "eventease.registrations";

    private List<Registration> _registrations = [];

    /// <summary>Raised whenever a registration is added or its attendance changes.</summary>
    public event Action? Changed;

    public async Task InitializeAsync()
    {
        var stored = await storage.GetAsync(StorageKey, AppJsonContext.Default.ListRegistration);
        _registrations = stored?
            .Where(r => r is not null && events.GetEvent(r.EventId) is not null)
            .ToList() ?? [];
    }

    public IReadOnlyList<Registration> GetForEvent(int eventId) =>
        _registrations.Where(r => r.EventId == eventId).OrderBy(r => r.RegisteredAt).ToList();

    public IReadOnlyList<Registration> GetForEmail(string email) =>
        _registrations.Where(r => SameEmail(r.Email, email)).OrderBy(r => r.RegisteredAt).ToList();

    /// <summary>Number of places booked for the event.</summary>
    public int PlacesTaken(int eventId) =>
        _registrations.Where(r => r.EventId == eventId).Sum(r => r.Attendees);

    /// <summary>Number of booked places whose party has been checked in.</summary>
    public int PlacesAttended(int eventId) =>
        _registrations.Where(r => r.EventId == eventId && r.Attended).Sum(r => r.Attendees);

    public int PlacesLeft(EventItem item) =>
        Math.Max(0, item.Capacity - PlacesTaken(item.Id));

    public async Task<RegistrationResult> RegisterAsync(Registration registration)
    {
        var item = events.GetEvent(registration.EventId);
        if (item is null)
        {
            return RegistrationResult.EventNotFound;
        }

        if (_registrations.Any(r => r.EventId == registration.EventId && SameEmail(r.Email, registration.Email)))
        {
            return RegistrationResult.AlreadyRegistered;
        }

        if (registration.Attendees > PlacesLeft(item))
        {
            return RegistrationResult.NotEnoughPlaces;
        }

        registration.RegisteredAt = DateTime.Now;
        _registrations.Add(registration);
        await SaveAsync();
        return RegistrationResult.Success;
    }

    public async Task SetAttendedAsync(Guid registrationId, bool attended)
    {
        var registration = _registrations.FirstOrDefault(r => r.Id == registrationId);
        if (registration is null || registration.Attended == attended)
        {
            return;
        }

        registration.Attended = attended;
        await SaveAsync();
    }

    private async Task SaveAsync()
    {
        await storage.SetAsync(StorageKey, _registrations, AppJsonContext.Default.ListRegistration);
        Changed?.Invoke();
    }

    private static bool SameEmail(string a, string b) =>
        string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
}
