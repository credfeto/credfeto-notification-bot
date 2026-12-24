using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json.Serialization;

namespace Credfeto.Notification.Bot.Twitch.Helix;

[DebuggerDisplay("Streams: {Data.Count}")]
public sealed class HelixStreamsResponse
{
    [JsonConstructor]
    public HelixStreamsResponse(IReadOnlyList<HelixStreamInfo> data)
    {
        this.Data = data;
    }

    public IReadOnlyList<HelixStreamInfo> Data { get; }
}
