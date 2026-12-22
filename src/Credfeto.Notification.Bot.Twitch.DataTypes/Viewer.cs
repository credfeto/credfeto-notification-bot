using System.Diagnostics;

namespace Credfeto.Notification.Bot.Twitch.DataTypes;

[DebuggerDisplay("{Value}")]
public readonly record struct Viewer(string Value)
{
    public static Viewer FromString(string user)
    {
        return new(user.ToLowerInvariant());
    }

    public Streamer ToStreamer()
    {
        return new(this.Value);
    }

    public override string ToString()
    {
        return this.Value;
    }
}
