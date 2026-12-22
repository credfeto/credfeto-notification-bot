using System;
using System.Collections.Generic;
using System.Reactive.Linq;
using System.Reactive.Threading.Tasks;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.Notification.Bot.Twitch.Extensions;
using FunFair.Test.Common;
using Xunit;

namespace Credfeto.Notification.Bot.Twitch.Tests.Extensions;

public sealed class AsyncEnumerableObservableExtensionsTests : TestBase
{
    [Fact]
    public async Task ToObservablePublishesEveryItemInOrderThenCompletesAsync()
    {
        IList<int> received = await ProduceAsync([1, 2, 3], this.CancellationToken())
            .ToObservable()
            .ToList()
            .ToTask(this.CancellationToken());

        Assert.Equal(expected: [1, 2, 3], actual: received);
    }

    [Fact]
    public async Task ToObservableOfEmptySourceCompletesWithNoItemsAsync()
    {
        IList<int> received = await ProduceAsync([], this.CancellationToken())
            .ToObservable()
            .ToList()
            .ToTask(this.CancellationToken());

        Assert.Empty(received);
    }

    [Fact]
    public async Task ToObservablePropagatesSourceExceptionAsync()
    {
        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            FailAsync(this.CancellationToken()).ToObservable().ToList().ToTask(this.CancellationToken())
        );

        Assert.Equal(expected: "Source failed", actual: exception.Message);
    }

    private static async IAsyncEnumerable<int> ProduceAsync(
        IReadOnlyList<int> items,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        foreach (int item in items)
        {
            await Task.Yield();
            cancellationToken.ThrowIfCancellationRequested();

            yield return item;
        }
    }

    private static async IAsyncEnumerable<int> FailAsync([EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await Task.Yield();
        cancellationToken.ThrowIfCancellationRequested();

        yield return 1;

        throw new InvalidOperationException("Source failed");
    }
}
