using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.Notification.Bot.Twitch.DataTypes;
using Credfeto.Notification.Bot.Twitch.Helix;
using Credfeto.Notification.Bot.Twitch.Interfaces;
using Credfeto.Notification.Bot.Twitch.Services.LoggingExtensions;
using Microsoft.Extensions.Logging;

namespace Credfeto.Notification.Bot.Twitch.Services;

public sealed class UserInfoService : IUserInfoService
{
    private readonly ITwitchHelixClient _helixClient;
    private readonly ILogger<UserInfoService> _logger;

    public UserInfoService(ITwitchHelixClient helixClient, ILogger<UserInfoService> logger)
    {
        this._helixClient = helixClient;
        this._logger = logger;
    }

    public Task<TwitchUser?> GetUserAsync(in Streamer userName, in CancellationToken cancellationToken)
    {
        return this.GetUserAsync(userName.ToViewer(), cancellationToken: cancellationToken);
    }

    public async Task<TwitchUser?> GetUserAsync(Viewer userName, CancellationToken cancellationToken)
    {
        try
        {
            this._logger.GettingUserInfo(userName);
            IReadOnlyList<HelixUser> users = await this._helixClient.GetUsersAsync(
                logins: [userName.Value],
                cancellationToken: cancellationToken
            );

            return users is [] ? null : ConvertUser(users[0]);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            this._logger.FailedToGetUserInformation(
                userName: userName,
                message: exception.Message,
                exception: exception
            );

            throw;
        }
    }

    private static TwitchUser ConvertUser(HelixUser user)
    {
        return new(
            Convert.ToInt32(value: user.Id, provider: CultureInfo.InvariantCulture),
            Viewer.FromString(user.Login),
            !string.IsNullOrWhiteSpace(user.BroadcasterType),
            user.CreatedAt
        );
    }
}
