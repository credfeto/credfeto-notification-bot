using System;
using System.Collections.Generic;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Credfeto.Notification.Bot.Twitch.Extensions;

public static class AsyncEnumerableObservableExtensions
{
    public static IObservable<T> ToObservable<T>(this IAsyncEnumerable<T> source)
    {
        return Observable.Create<T>(
            (observer, cancellationToken) =>
                PumpAsync(source: source, observer: observer, cancellationToken: cancellationToken)
        );
    }

    private static async Task PumpAsync<T>(
        IAsyncEnumerable<T> source,
        IObserver<T> observer,
        CancellationToken cancellationToken
    )
    {
        await foreach (T item in source.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            observer.OnNext(item);
        }
    }
}
