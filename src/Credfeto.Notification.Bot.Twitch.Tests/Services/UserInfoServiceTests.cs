using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.Notification.Bot.Mocks;
using Credfeto.Notification.Bot.Twitch.DataTypes;
using Credfeto.Notification.Bot.Twitch.Helix;
using Credfeto.Notification.Bot.Twitch.Interfaces;
using Credfeto.Notification.Bot.Twitch.Services;
using FunFair.Test.Common;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

namespace Credfeto.Notification.Bot.Twitch.Tests.Services;

public sealed class UserInfoServiceTests : LoggingTestBase
{
    private static readonly DateTimeOffset CreatedAt = new(
        year: 2016,
        month: 12,
        day: 14,
        hour: 20,
        minute: 32,
        second: 28,
        offset: TimeSpan.Zero
    );

    private readonly ITwitchHelixClient _helixClient;
    private readonly IUserInfoService _userInfoService;

    public UserInfoServiceTests(ITestOutputHelper output)
        : base(output)
    {
        this._helixClient = GetSubstitute<ITwitchHelixClient>();

        this._userInfoService = new UserInfoService(
            helixClient: this._helixClient,
            this.GetTypedLogger<UserInfoService>()
        );
    }

    [Fact]
    public async Task GetUserConvertsTheHelixUserAsync()
    {
        Viewer viewer = MockReferenceData.Viewer.Next();
        this._helixClient.GetUsersAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns([
                new HelixUser
                {
                    Id = "141981764",
                    Login = viewer.Value,
                    BroadcasterType = "partner",
                    CreatedAt = CreatedAt,
                },
            ]);

        TwitchUser? user = await this._userInfoService.GetUserAsync(userName: viewer, this.CancellationToken());

        Assert.Equal(
            expected: new TwitchUser(Id: 141981764, UserName: viewer, IsStreamer: true, DateCreated: CreatedAt),
            actual: user
        );
        await this
            ._helixClient.Received(1)
            .GetUsersAsync(
                Arg.Is<IReadOnlyList<string>>(logins => logins.Count == 1 && logins[0] == viewer.Value),
                Arg.Any<CancellationToken>()
            );
    }

    [Fact]
    public async Task GetUserTreatsAnEmptyBroadcasterTypeAsNotAStreamerAsync()
    {
        Viewer viewer = MockReferenceData.Viewer.Next();
        this._helixClient.GetUsersAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns([
                new HelixUser
                {
                    Id = "42",
                    Login = viewer.Value,
                    BroadcasterType = string.Empty,
                    CreatedAt = CreatedAt,
                },
            ]);

        TwitchUser? user = await this._userInfoService.GetUserAsync(userName: viewer, this.CancellationToken());

        Assert.NotNull(user);
        Assert.False(condition: user.IsStreamer, userMessage: "An empty broadcaster type is not a streamer");
    }

    [Fact]
    public async Task GetUserReturnsNullWhenTheUserIsNotFoundAsync()
    {
        this._helixClient.GetUsersAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>()).Returns([]);

        TwitchUser? user = await this._userInfoService.GetUserAsync(
            userName: MockReferenceData.Viewer.Next(),
            this.CancellationToken()
        );

        Assert.Null(user);
    }

    [Fact]
    public Task GetUserPropagatesExceptionOnLookupFailureAsync()
    {
        this._helixClient.GetUsersAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("Lookup failed"));

        return Assert.ThrowsAsync<InvalidOperationException>(() =>
            this._userInfoService.GetUserAsync(userName: MockReferenceData.Viewer, this.CancellationToken())
        );
    }

    [Fact]
    public async Task GetUserPropagatesCancellationWhenCallerCancelsAsync()
    {
        using CancellationTokenSource cancellationTokenSource = new();
        await cancellationTokenSource.CancelAsync();

        this._helixClient.GetUsersAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new OperationCanceledException(cancellationTokenSource.Token));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            this._userInfoService.GetUserAsync(userName: MockReferenceData.Viewer, cancellationTokenSource.Token)
        );
    }
}
