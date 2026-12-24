using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.Notification.Bot.Twitch.Helix;
using Credfeto.Notification.Bot.Twitch.Services;
using FunFair.Test.Common;
using NSubstitute;
using Xunit;

namespace Credfeto.Notification.Bot.Twitch.Tests.Services;

public sealed class LiveStreamMonitorTests : TestBase
{
    private const string CHANNEL = "teststreamer1";
    private const string CHANNEL_ID = "1001";

    private static readonly DateTime StartedAt = new(
        year: 2020,
        month: 1,
        day: 1,
        hour: 0,
        minute: 0,
        second: 0,
        kind: DateTimeKind.Utc
    );

    private static readonly DateTimeOffset CreatedAt = new(
        year: 2015,
        month: 6,
        day: 1,
        hour: 0,
        minute: 0,
        second: 0,
        offset: TimeSpan.Zero
    );

    private readonly ITwitchHelixClient _helixClient;
    private readonly LiveStreamMonitor _monitor;
    private readonly List<LiveStreamEventArgs> _offline;
    private readonly List<LiveStreamEventArgs> _online;

    public LiveStreamMonitorTests()
    {
        this._helixClient = GetSubstitute<ITwitchHelixClient>();
        this._helixClient.GetUsersAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns([
                new HelixUser
                {
                    Id = CHANNEL_ID,
                    Login = CHANNEL,
                    BroadcasterType = "affiliate",
                    CreatedAt = CreatedAt,
                },
            ]);

        this._monitor = new(this._helixClient);
        this._online = [];
        this._offline = [];
        this._monitor.OnStreamOnline += (_, e) => this._online.Add(e);
        this._monitor.OnStreamOffline += (_, e) => this._offline.Add(e);
    }

    [Fact]
    public async Task UpdateWithNoChannelsDoesNotCallTwitchAsync()
    {
        await this._monitor.UpdateLiveStreamersAsync();

        Assert.Empty(this._helixClient.ReceivedCalls());
    }

    [Fact]
    public void SetChannelsRejectsAnEmptyList()
    {
        Assert.Throws<ArgumentException>(() => this._monitor.SetChannelsByName([]));
    }

    [Fact]
    public async Task ChannelGoingLiveRaisesOnlineOnceAsync()
    {
        this._monitor.SetChannelsByName([CHANNEL]);
        this.StreamsAre(CreateStream("First"), CreateStream("Second"));

        await this._monitor.UpdateLiveStreamersAsync();
        await this._monitor.UpdateLiveStreamersAsync();

        LiveStreamEventArgs online = Assert.Single(this._online);
        Assert.Equal(expected: CHANNEL, actual: online.Channel);
        Assert.Equal(expected: "First", actual: online.Stream.Title);
        Assert.Empty(this._offline);
    }

    [Fact]
    public async Task ChannelGoingOfflineRaisesOfflineWithTheLastStreamAsync()
    {
        this._monitor.SetChannelsByName([CHANNEL]);
        this.StreamsAre(CreateStream("First"), CreateStream("Latest"), null, null);

        await this._monitor.UpdateLiveStreamersAsync();
        await this._monitor.UpdateLiveStreamersAsync();
        await this._monitor.UpdateLiveStreamersAsync();
        await this._monitor.UpdateLiveStreamersAsync();

        LiveStreamEventArgs offline = Assert.Single(this._offline);
        Assert.Equal(expected: CHANNEL, actual: offline.Channel);
        Assert.Equal(expected: "Latest", actual: offline.Stream.Title);
    }

    [Fact]
    public async Task OfflineChannelThatWasNeverLiveRaisesNothingAsync()
    {
        this._monitor.SetChannelsByName([CHANNEL]);
        this.StreamsAre(null);

        await this._monitor.UpdateLiveStreamersAsync();

        Assert.Empty(this._online);
        Assert.Empty(this._offline);
    }

    [Fact]
    public async Task StreamForAnotherUserIdIsIgnoredAsync()
    {
        this._monitor.SetChannelsByName([CHANNEL]);
        this._helixClient.GetStreamsAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns([
                new HelixStreamInfo
                {
                    UserId = "9999",
                    UserLogin = "other",
                    Title = "Other",
                    GameName = "Game",
                    StartedAt = StartedAt,
                },
            ]);

        await this._monitor.UpdateLiveStreamersAsync();

        Assert.Empty(this._online);
    }

    [Fact]
    public async Task ChannelIdIsLookedUpOnlyOnceAsync()
    {
        this._monitor.SetChannelsByName([CHANNEL]);
        this.StreamsAre(null);

        await this._monitor.UpdateLiveStreamersAsync();
        await this._monitor.UpdateLiveStreamersAsync();

        await this
            ._helixClient.Received(1)
            .GetUsersAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UnknownChannelFailsWithTheMessageTwitchStreamStatusMatchesAsync()
    {
        this._helixClient.GetUsersAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>()).Returns([]);
        this._monitor.SetChannelsByName(["missing"]);
        this.StreamsAre(null);

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            this._monitor.UpdateLiveStreamersAsync
        );

        Assert.Equal(expected: "No channel with the name \"missing\" could be found.", actual: exception.Message);
    }

    private void StreamsAre(HelixStreamInfo? first, params HelixStreamInfo?[] rest)
    {
        this._helixClient.GetStreamsAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(Streams(first), [.. rest.Select(Streams)]);
    }

    private static IReadOnlyList<HelixStreamInfo> Streams(HelixStreamInfo? stream)
    {
        return stream is null ? [] : [stream];
    }

    private static HelixStreamInfo CreateStream(string title)
    {
        return new()
        {
            UserId = CHANNEL_ID,
            UserLogin = CHANNEL,
            Title = title,
            GameName = "Test Game",
            StartedAt = StartedAt,
        };
    }
}
