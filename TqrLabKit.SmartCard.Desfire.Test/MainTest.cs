using System.Diagnostics.CodeAnalysis;

namespace TqrLabKit.SmartCard.Desfire.Test;

[ExcludeFromCodeCoverage]
public class MainTest
{
    [Fact]
    public void Main()
    {
        Runner.Runner.Run();
        Assert.True(true);
    }
}