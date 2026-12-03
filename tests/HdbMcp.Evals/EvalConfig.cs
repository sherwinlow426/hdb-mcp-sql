using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using System.ClientModel;

namespace HdbMcp.Evals;

public static class EvalConfig
{
    private static readonly IConfiguration Config =
        new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddUserSecrets<BandOneTwoTests>(optional: true)
            .AddEnvironmentVariables()
            .Build();

    public static string Endpoint =>
        Config["Eval:Endpoint"]
        ?? throw new InvalidOperationException("Eval:Endpoint is not set");

    public static string ModelName =>
        Config["Eval:ModelName"]
        ?? throw new InvalidOperationException("Eval:ModelName is not set");

    public static string GraderModelName =>
        Config["Eval:GraderModelName"] ?? ModelName;

    public static IChatClient CreateChatClient(string modelName)
    {
        var apiKey = Config["Eval:ApiKey"]
            ?? throw new InvalidOperationException(
                "Eval:ApiKey is not set. Run: dotnet user-secrets set \"Eval:ApiKey\" \"<key>\"");

        var options = new OpenAIClientOptions { Endpoint = new Uri(Endpoint) };

        return new OpenAIClient(new ApiKeyCredential(apiKey), options)
            .GetChatClient(modelName)
            .AsIChatClient();
    }
}