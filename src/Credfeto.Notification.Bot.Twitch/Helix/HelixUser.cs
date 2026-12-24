using System;
using System.Diagnostics;

namespace Credfeto.Notification.Bot.Twitch.Helix;

[DebuggerDisplay("{Login}: {Id}")]
public sealed class HelixUser
{
    public required string Id { get; init; }

    public required string Login { get; init; }

    public required string BroadcasterType { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }
}
