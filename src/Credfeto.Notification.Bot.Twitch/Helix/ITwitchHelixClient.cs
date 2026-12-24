using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Credfeto.Notification.Bot.Twitch.Helix;

public interface ITwitchHelixClient
{
    Task<IReadOnlyList<HelixUser>> GetUsersAsync(IReadOnlyList<string> logins, CancellationToken cancellationToken);

    Task<IReadOnlyList<HelixStreamInfo>> GetStreamsAsync(
        IReadOnlyList<string> logins,
        CancellationToken cancellationToken
    );
}
