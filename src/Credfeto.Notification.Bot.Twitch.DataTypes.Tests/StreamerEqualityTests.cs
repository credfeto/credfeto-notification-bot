using Credfeto.Notification.Bot.Twitch.DataTypes;
using FunFair.Test.Common;
using Xunit;

namespace Credfeto.Notification.Bot.Twitch.DataTypes.Tests;

public sealed class StreamerEqualityTests : TestBase
{
    private static readonly Streamer TestStreamer = Streamer.FromString("teststreamer");
    private static readonly Streamer OtherStreamer = Streamer.FromString("anotherstreamer");

    [Fact]
    public void Equals_SameValue_IsTrue()
    {
        Streamer other = Streamer.FromString("teststreamer");

        Assert.True(TestStreamer.Equals(other), userMessage: "Streamers with the same value should be equal");
    }

    [Fact]
    public void Equals_DifferentValue_IsFalse()
    {
        Assert.False(
            TestStreamer.Equals(OtherStreamer),
            userMessage: "Streamers with different values should not be equal"
        );
    }

    [Fact]
    public void Equals_Object_SameValue_IsTrue()
    {
        object other = Streamer.FromString("teststreamer");

        Assert.True(
            TestStreamer.Equals(other),
            userMessage: "Streamer should equal boxed Streamer with the same value"
        );
    }

    [Fact]
    public void Equals_Object_DifferentType_IsFalse()
    {
        object? stringObject = "teststreamer";

        Assert.False(TestStreamer.Equals(stringObject), userMessage: "Streamer should not equal a string");
    }

    [Fact]
    public void GetHashCode_SameValue_ReturnsSameHash()
    {
        Streamer other = Streamer.FromString("teststreamer");

        Assert.Equal(expected: TestStreamer.GetHashCode(), actual: other.GetHashCode());
    }

    [Fact]
    public void OperatorEquals_SameValue_IsTrue()
    {
        Streamer other = Streamer.FromString("teststreamer");

        Assert.True(TestStreamer == other, userMessage: "Streamers with the same value should be equal via ==");
    }

    [Fact]
    public void OperatorNotEquals_DifferentValue_IsTrue()
    {
        Assert.True(
            TestStreamer != OtherStreamer,
            userMessage: "Streamers with different values should not be equal via !="
        );
    }
}
