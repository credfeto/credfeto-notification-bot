using System.Diagnostics;

namespace Credfeto.Notification.Bot.Twitch.DataTypes;

[DebuggerDisplay("{Value}")]
public readonly record struct Streamer(string Value)
{
    public static Streamer FromString(string username)
    {
        return new(username.ToLowerInvariant());
    }

    public Viewer ToViewer()
    {
        return new(this.Value);
    }

    public override string ToString()
    {
        return this.Value;
    }
}
