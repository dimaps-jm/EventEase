using EventEase.Models;

namespace EventEase.Services;

/// <summary>
/// In-memory event store with mock data. Replace with HTTP calls when a backend exists.
/// </summary>
public class EventService
{
    private readonly List<EventItem> _events =
    [
        new()
        {
            Id = 1,
            Capacity = 150,
            Name = "Nordic Tech Leadership Summit",
            Date = new DateTime(2027, 2, 11, 9, 0, 0),
            Location = "Copenhagen, Denmark",
            Category = "Corporate",
            Description = "A full-day summit for technology leaders, with keynotes on scaling teams, panel discussions and an evening networking reception."
        },
        new()
        {
            Id = 2,
            Capacity = 80,
            Name = "Spring Charity Gala",
            Date = new DateTime(2027, 3, 20, 18, 30, 0),
            Location = "Aarhus, Denmark",
            Category = "Social",
            Description = "A black-tie dinner with live music and a silent auction, raising funds for local children's charities."
        },
        new()
        {
            Id = 3,
            Capacity = 24,
            Name = "Product Launch Workshop",
            Date = new DateTime(2027, 4, 8, 10, 0, 0),
            Location = "Odense, Denmark",
            Category = "Corporate",
            Description = "A hands-on workshop covering launch planning, positioning and go-to-market execution for product teams."
        },
        new()
        {
            Id = 4,
            Capacity = 40,
            Name = "Summer Company Retreat",
            Date = new DateTime(2027, 6, 17, 8, 0, 0),
            Location = "Skagen, Denmark",
            Category = "Corporate",
            Description = "Three days of team-building activities, strategy sessions and beach dinners at the northern tip of Denmark."
        },
        new()
        {
            Id = 5,
            Capacity = 60,
            Name = "Harbour Food & Wine Evening",
            Date = new DateTime(2027, 8, 27, 17, 0, 0),
            Location = "Aalborg, Denmark",
            Category = "Social",
            Description = "An open-air tasting evening with local chefs and winemakers along the waterfront."
        }
    ];

    public IReadOnlyList<EventItem> GetEvents() =>
        _events.OrderBy(e => e.Date).ToList();

    public EventItem? GetEvent(int id) =>
        _events.FirstOrDefault(e => e.Id == id);
}
