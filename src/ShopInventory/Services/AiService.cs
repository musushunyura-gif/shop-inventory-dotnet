using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace ShopInventory.Services
{
    public class AiService
    {
        private readonly IChatClient _chat;
        private readonly string _ai1Prompt;

        public AiService(IChatClient chat)
        {
            _chat = chat;
            _ai1Prompt = File.ReadAllText(
                Path.Combine(AppContext.BaseDirectory, "Prompts", "ai1-system.txt"));
        }

        public async Task<string> AskAsync(string instructions, string userText)
        {
            AIAgent agent = _chat.AsAIAgent(instructions: instructions);
            AgentResponse response = await agent.RunAsync(userText);
            return response.Text;
        }

        public Task<string> AskAi1Async(string userText)
        {
            return AskAsync(_ai1Prompt, userText);
        }
    }
}