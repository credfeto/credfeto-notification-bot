using System;
using System.Diagnostics;

namespace Credfeto.Notification.Bot.Twitch.Helix;

[DebuggerDisplay("{UserLogin}: {Title} ({GameName})")]
public sealed class HelixStreamInfo
{
    public required string UserId { get; init; }

    public required string UserLogin { get; init; }

    public required string Title { get; init; }

    public required string GameName { get; init; }

    public required DateTime StartedAt { get; init; }
}
