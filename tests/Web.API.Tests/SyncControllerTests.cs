using Xunit;

namespace Web.API.Tests;

public class SyncControllerTests
{
    [Fact]
    public void TesteBasico()
    {
        Assert.True(true);
    }

    [Fact]
    public void TesteSoma()
    {
        Assert.Equal(4, 2 + 2);
    }
}


