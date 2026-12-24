using System;
using System.Diagnostics;
using Credfeto.Notification.Bot.Twitch.Helix;

namespace Credfeto.Notification.Bot.Twitch.Services;

[DebuggerDisplay("{Channel}: {Stream.Title}")]
public sealed class LiveStreamEventArgs : EventArgs
{
    public LiveStreamEventArgs(string channel, HelixStreamInfo stream)
    {
        this.Channel = channel;
        this.Stream = stream;
    }

    public string Channel { get; }

    public HelixStreamInfo Stream { get; }
}
