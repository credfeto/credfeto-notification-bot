using Credfeto.Notification.Bot.Twitch.DataTypes;
using FunFair.Test.Common;
using Xunit;

namespace Credfeto.Notification.Bot.Twitch.DataTypes.Tests;

public sealed class ViewerEqualityTests : TestBase
{
    private static readonly Viewer TestViewer = Viewer.FromString("testviewer");
    private static readonly Viewer OtherViewer = Viewer.FromString("anotherviewer");

    [Fact]
    public void Equals_SameValue_IsTrue()
    {
        Viewer other = Viewer.FromString("testviewer");

        Assert.True(TestViewer.Equals(other), userMessage: "Viewers with the same value should be equal");
    }

    [Fact]
    public void Equals_DifferentValue_IsFalse()
    {
        Assert.False(TestViewer.Equals(OtherViewer), userMessage: "Viewers with different values should not be equal");
    }

    [Fact]
    public void Equals_Object_SameValue_IsTrue()
    {
        object other = Viewer.FromString("testviewer");

        Assert.True(TestViewer.Equals(other), userMessage: "Viewer should equal boxed Viewer with the same value");
    }

    [Fact]
    public void Equals_Object_DifferentType_IsFalse()
    {
        object? stringObject = "testviewer";

        Assert.False(TestViewer.Equals(stringObject), userMessage: "Viewer should not equal a string");
    }

    [Fact]
    public void GetHashCode_SameValue_ReturnsSameHash()
    {
        Viewer other = Viewer.FromString("testviewer");

        Assert.Equal(expected: TestViewer.GetHashCode(), actual: other.GetHashCode());
    }

    [Fact]
    public void OperatorEquals_SameValue_IsTrue()
    {
        Viewer other = Viewer.FromString("testviewer");

        Assert.True(TestViewer == other, userMessage: "Viewers with the same value should be equal via ==");
    }

    [Fact]
    public void OperatorNotEquals_DifferentValue_IsTrue()
    {
        Assert.True(TestViewer != OtherViewer, userMessage: "Viewers with different values should not be equal via !=");
    }
}
