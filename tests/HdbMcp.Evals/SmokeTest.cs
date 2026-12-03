using Microsoft.Extensions.AI;
using Xunit;
using Xunit.Abstractions;

namespace HdbMcp.Evals;

[Trait("Category", "Eval")]
public sealed class SmokeTest(ITestOutputHelper output)
{
    [Fact]
    public async Task Model_responds()
    {
        var client = EvalConfig.CreateChatClient(EvalConfig.ModelName);

        var response = await client.GetResponseAsync(
            "Reply with exactly the word: pong");

        output.WriteLine($"Model: {EvalConfig.ModelName}");
        output.WriteLine($"Response: {response.Text}");

        Assert.False(string.IsNullOrWhiteSpace(response.Text));
    }
}