using Amazon.Lambda.APIGatewayEvents;
using TrunkLambda;
using Xunit;

namespace TrunkLambda.Tests;

public class FunctionTests
{
    [Fact]
    public void DefaultFlagReturnsOriginalGreeting()
    {
        Environment.SetEnvironmentVariable("FEATURE_GREETING_V2", null);
        var response = new Function().FunctionHandler(new APIGatewayProxyRequest(), null!);
        Assert.Contains("Hello, world!", response.Body);
    }

    [Fact]
    public void EnabledFlagReturnsNewGreeting()
    {
        Environment.SetEnvironmentVariable("FEATURE_GREETING_V2", "true");
        var response = new Function().FunctionHandler(new APIGatewayProxyRequest(), null!);
        Assert.Contains("Welcome, world!", response.Body);
    }
}
