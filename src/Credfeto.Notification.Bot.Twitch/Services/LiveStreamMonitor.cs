using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.Notification.Bot.Twitch.Helix;

namespace Credfeto.Notification.Bot.Twitch.Services;

// Same behaviour as TwitchLib.Api's name-based LiveStreamMonitorService: a channel raises OnStreamOnline the first
// time it is seen live and OnStreamOffline when it is no longer live. Callers serialise the calls (TwitchStreamStatus
// holds a lock around them).
[DebuggerDisplay("Channels: {_channels.Count}, Live: {_liveStreams.Count}")]
public sealed class LiveStreamMonitor : ILiveStreamMonitor
{
    private readonly Dictionary<string, string> _channelIds = [with(StringComparer.OrdinalIgnoreCase)];
    private readonly ITwitchHelixClient _helixClient;
    private readonly Dictionary<string, HelixStreamInfo> _liveStreams = [with(StringComparer.OrdinalIgnoreCase)];

    private IReadOnlyList<string> _channels;

    public LiveStreamMonitor(ITwitchHelixClient helixClient)
    {
        this._helixClient = helixClient;
        this._channels = [];
    }

    public event EventHandler<LiveStreamEventArgs>? OnStreamOnline;

    public event EventHandler<LiveStreamEventArgs>? OnStreamOffline;

    public void SetChannelsByName(List<string> channelsToMonitor)
    {
        ArgumentNullException.ThrowIfNull(channelsToMonitor);

        if (channelsToMonitor is [])
        {
            throw new ArgumentException(message: "The provided list is empty.", nameof(channelsToMonitor));
        }

        this._channels = [.. channelsToMonitor];
    }

    public async Task UpdateLiveStreamersAsync()
    {
        IReadOnlyList<string> channels = this._channels;

        if (channels is [])
        {
            return;
        }

        IReadOnlyList<HelixStreamInfo> streams = await this._helixClient.GetStreamsAsync(
            logins: channels,
            cancellationToken: CancellationToken.None
        );

        foreach (string channel in channels)
        {
            string channelId = await this.GetChannelIdAsync(channel);
            HelixStreamInfo? liveStream = streams.FirstOrDefault(stream =>
                StringComparer.Ordinal.Equals(x: stream.UserId, y: channelId)
            );

            if (liveStream is null)
            {
                this.HandleOffline(channel);
            }
            else
            {
                this.HandleOnline(channel: channel, liveStream: liveStream);
            }
        }
    }

    private async ValueTask<string> GetChannelIdAsync(string channel)
    {
        if (this._channelIds.TryGetValue(key: channel, out string? channelId))
        {
            return channelId;
        }

        IReadOnlyList<HelixUser> users = await this._helixClient.GetUsersAsync(
            logins: [channel],
            cancellationToken: CancellationToken.None
        );

        // TwitchStreamStatus matches this message (TwitchStreamStatusRegex) to drop channels that do not exist
        channelId = users.FirstOrDefault()?.Id
            ?? throw new InvalidOperationException($"No channel with the name \"{channel}\" could be found.");
        this._channelIds[channel] = channelId;

        return channelId;
    }

    private void HandleOnline(string channel, HelixStreamInfo liveStream)
    {
        bool wasAlreadyLive = this._liveStreams.ContainsKey(channel);
        this._liveStreams[channel] = liveStream;

        if (!wasAlreadyLive)
        {
            this.OnStreamOnline?.Invoke(sender: this, new(channel: channel, stream: liveStream));
        }
    }

    private void HandleOffline(string channel)
    {
        if (this._liveStreams.Remove(key: channel, out HelixStreamInfo? lastStream))
        {
            this.OnStreamOffline?.Invoke(sender: this, new(channel: channel, stream: lastStream));
        }
    }
}
