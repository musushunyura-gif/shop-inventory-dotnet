using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace ShopInventory.Services
{
    public record AgentResult(string Answer, List<string> Actions);

    public class AgentService
    {
        private readonly IChatClient _chat;
        private readonly AgentTools _tools;

        public AgentService(IChatClient chat, AgentTools tools)
        {
            // the framework runs the agent loop; we limit it to 5 steps
            _chat = chat.AsBuilder()
                .UseFunctionInvocation(configure: f =>
                    f.MaximumIterationsPerRequest = 5)
                .Build();
            _tools = tools;
        }

        public async Task<AgentResult> RunAsync(string instructions, string userText)
        {
            if (string.IsNullOrWhiteSpace(userText))
            {
                return new AgentResult("Будь ласка, введіть запит.", new List<string>());
            }

            AIAgent agent = new ChatClientAgent(_chat,
                instructions: instructions,
                tools:
                [
                    AIFunctionFactory.Create(_tools.GetToday, "get_today"),
                    AIFunctionFactory.Create(_tools.ListLowStock, "list_low_stock"),
                    AIFunctionFactory.Create(_tools.UpdateQuantity, "update_quantity")
                ]);

            AgentResponse response = await agent.RunAsync(userText);
            return new AgentResult(response.Text, _tools.Actions);
        }
    }
}