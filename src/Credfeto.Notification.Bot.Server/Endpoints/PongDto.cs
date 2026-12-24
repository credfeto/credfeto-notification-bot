using System.Diagnostics;
using System.Text.Json.Serialization;

namespace Credfeto.Notification.Bot.Server.Endpoints;

[DebuggerDisplay(value: "{Value}")]
internal readonly record struct PongDto
{
    [JsonConstructor]
    public PongDto(string value)
    {
        this.Value = value;
    }

    public string Value { get; }
}
