using System.Diagnostics;
using System.Text.Json.Serialization;

namespace Credfeto.Notification.Bot.Twitch.Helix;

[DebuggerDisplay("Expires in {ExpiresIn} seconds")]
public sealed class HelixTokenResponse
{
    [JsonConstructor]
    public HelixTokenResponse(string accessToken, int expiresIn)
    {
        this.AccessToken = accessToken;
        this.ExpiresIn = expiresIn;
    }

    public string AccessToken { get; }

    public int ExpiresIn { get; }
}
