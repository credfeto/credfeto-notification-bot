using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Credfeto.Notification.Bot.Twitch.Services;

public interface ILiveStreamMonitor
{
    event EventHandler<LiveStreamEventArgs>? OnStreamOnline;
    event EventHandler<LiveStreamEventArgs>? OnStreamOffline;
    void SetChannelsByName(List<string> channelsToMonitor);
    Task UpdateLiveStreamersAsync();
}
