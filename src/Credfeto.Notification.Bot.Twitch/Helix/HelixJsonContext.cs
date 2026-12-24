using System.Text.Json.Serialization;

namespace Credfeto.Notification.Bot.Twitch.Helix;

// Source-generated so the Native AOT build deserializes Helix responses without reflection
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower)]
[JsonSerializable(typeof(HelixUsersResponse))]
[JsonSerializable(typeof(HelixStreamsResponse))]
[JsonSerializable(typeof(HelixTokenResponse))]
internal sealed partial class HelixJsonContext : JsonSerializerContext;
