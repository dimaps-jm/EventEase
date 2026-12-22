using System.Text.Json.Serialization;
using EventEase.Models;

namespace EventEase.Services;

/// <summary>
/// Source-generated JSON metadata for the types kept in browser storage,
/// so serialization keeps working when the app is trimmed for publishing.
/// </summary>
[JsonSerializable(typeof(List<Registration>))]
[JsonSerializable(typeof(UserSession))]
internal partial class AppJsonContext : JsonSerializerContext;
