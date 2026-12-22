# EventEase

EventEase is a Blazor WebAssembly app for browsing corporate and social events, registering for them and tracking attendance. It runs entirely in the browser; events are mock data and registrations are kept in the browser's local storage.

## Features

- **Browse events**: a card per event with name, date, location and places left.
- **Event card with two-way binding**: the "Places" field on each card is bound with `@bind`; the Register button and the registration form pick up the chosen number.
- **Routing**: pages for the event list, event details (`/events/{id}`), registration (`/events/{id}/register`), attendance and the user's session, plus "not found" handling for unknown pages and unknown event ids.
- **Registration form with validation**: required name and email, email format, 1 to 10 attendees, no duplicate registration per email, and no booking beyond the event's capacity.
- **User session tracking**: registering starts a session that remembers the user's name and email, pre-fills the form and lists their registrations. The session survives a page refresh or browser restart.
- **Attendance tracker**: places booked against capacity for each event, with a check-in box per registration.

## Run it

Requires the .NET 11 SDK.

```powershell
dotnet watch
```

To produce a deployable build, run `dotnet publish -c Release -o publish` and host the `publish/wwwroot` folder on any static web host.

## Project layout

| Folder | Contents |
|---|---|
| `Components/` | `EventCard` and `SessionStatus` (the session display in the top bar) |
| `Pages/` | Home, Events, EventDetails, Register, Attendance, MyRegistrations, NotFound |
| `Models/` | `EventItem`, `Registration` (with validation rules), `UserSession` |
| `Services/` | `EventService` (mock events), `RegistrationService` (registrations and attendance), `UserSessionService`, `BrowserStorage` (local storage wrapper) |

## How the AI assistant helped

This project was built with an AI coding assistant in VS Code. I directed the work and reviewed the results; the assistant wrote and tested the code.

### Activity 1: foundational components

- Generated the `EventCard` component with the event's fields and a two-way bound "Places" input.
- Generated the event model, a mock data service, and the Events, EventDetails and Register pages.
- Set up routing between the pages with typed route parameters (`{Id:int}`) and updated the navigation menu.

### Activity 2: debugging and optimisation

- Set up VS Code debugging for Blazor WebAssembly and diagnosed why the debug session closed at startup: a `dotnet watch` instance was already holding the port.
- Explained where breakpoints can be set (C# lines, not markup) and which ones run before the debugger attaches.
- Added `@key` to list rendering and guarded the form against being reset on re-render.
- Handled routing errors: unknown event ids and unknown pages show a message with a link back, instead of failing.
- Wrote an automated browser test (headless Chrome) covering 41 checks. It found two real bugs, both fixed:
  - the browser's built-in validation pop-ups were hiding the form's own validation messages;
  - a malformed link such as `?attendees=abc` crashed the registration page.

### Activity 3: advanced features and production readiness

- Implemented the user session service, the attendance tracker and local-storage persistence, including recovery from corrupt stored data.
- Extended form validation with duplicate and capacity checks and a guard against double submission.
- Removed unused dependencies: the unused `HttpClient` registration, unused `@using` directives, the template's sample pages and 43 unused Bootstrap files.
- Verified that a Release publish succeeds, using source-generated JSON serialisation so trimming does not break storage.
