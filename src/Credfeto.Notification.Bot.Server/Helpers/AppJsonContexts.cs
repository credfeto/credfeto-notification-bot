using System.Text.Json.Serialization;
using Credfeto.Notification.Bot.Server.Endpoints;

namespace Credfeto.Notification.Bot.Server.Helpers;

[JsonSerializable(typeof(PongDto))]
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
internal sealed partial class AppJsonContexts : JsonSerializerContext;
