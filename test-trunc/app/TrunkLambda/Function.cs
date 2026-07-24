using System.Text.Json;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace TrunkLambda;

public class Function
{
    public APIGatewayProxyResponse FunctionHandler(APIGatewayProxyRequest request, ILambdaContext context)
    {
        var greetingV2 = IsEnabled(Environment.GetEnvironmentVariable("FEATURE_GREETING_V2"));
        var name = request.QueryStringParameters is not null && request.QueryStringParameters.TryGetValue("name", out var requestName)
            ? requestName
            : "world";
        var message = greetingV2 ? $"Welcome, {name}!" : $"Hello, {name}!";

        return new APIGatewayProxyResponse
        {
            StatusCode = 200,
            Headers = new Dictionary<string, string> { ["content-type"] = "application/json" },
            Body = JsonSerializer.Serialize(new { message, featureGreetingV2 = greetingV2, release = Environment.GetEnvironmentVariable("RELEASE_VERSION") })
        };
    }

    private static bool IsEnabled(string? value) =>
        value is not null && new[] { "1", "true", "yes", "on" }.Contains(value.Trim(), StringComparer.OrdinalIgnoreCase);
}
