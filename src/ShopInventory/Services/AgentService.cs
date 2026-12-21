using System.Diagnostics;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace ShopInventory.Services
{
    public record AgentResult(string Answer, List<string> Actions);

    public class AgentService
    {
        private readonly IChatClient _chat;
        private readonly AgentTools _tools;
        private readonly ILogger<AgentService> _logger;

        public AgentService(IChatClient chat, AgentTools tools, ILogger<AgentService> logger)
        {
            // the framework runs the agent loop; we limit it to 5 steps
            _chat = chat.AsBuilder()
                .UseFunctionInvocation(configure: f =>
                    f.MaximumIterationsPerRequest = 5)
                .Build();
            _tools = tools;
            _logger = logger;
        }

        public async Task<AgentResult> RunAsync(string instructions, string userText)
        {
            if (string.IsNullOrWhiteSpace(userText))
            {
                return new AgentResult("Будь ласка, введіть запит.", new List<string>());
            }

            AIAgent agent = new ChatClientAgent(_chat, new ChatClientAgentOptions
            {
                ChatOptions = new ChatOptions
                {
                    Instructions = instructions,
                    MaxOutputTokens = 500,
                    Tools = new List<AITool>
                    {
                        AIFunctionFactory.Create(_tools.GetToday, "get_today"),
                        AIFunctionFactory.Create(_tools.ListLowStock, "list_low_stock"),
                        AIFunctionFactory.Create(_tools.UpdateQuantity, "update_quantity")
                    }
                }
            });

            string message = PromptData.Wrap("user_request", userText);

            var timer = Stopwatch.StartNew();
            AgentResponse response = await agent.RunAsync(message);
            _logger.LogInformation(
                "AI {Feature}: {Ms} ms, input {In} tokens, output {Out} tokens",
                "ai-3", timer.ElapsedMilliseconds,
                response.Usage?.InputTokenCount ?? 0,
                response.Usage?.OutputTokenCount ?? 0);

            return new AgentResult(response.Text, _tools.Actions);
        }
    }
}