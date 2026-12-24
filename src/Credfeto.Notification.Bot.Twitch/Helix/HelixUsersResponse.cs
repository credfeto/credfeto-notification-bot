using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json.Serialization;

namespace Credfeto.Notification.Bot.Twitch.Helix;

[DebuggerDisplay("Users: {Data.Count}")]
public sealed class HelixUsersResponse
{
    [JsonConstructor]
    public HelixUsersResponse(IReadOnlyList<HelixUser> data)
    {
        this.Data = data;
    }

    public IReadOnlyList<HelixUser> Data { get; }
}
