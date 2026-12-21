using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ShopInventory.Models;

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

        public async Task<InvoiceResult?> ParseInvoiceAsync(string invoiceText)
        {
            try
            {
                var agent = new ChatClientAgent(_chat, new ChatClientAgentOptions
                {
                    Name = "InvoiceParser",
                    ChatOptions = new ChatOptions
                    {
                        Instructions = _ai1Prompt,
                        Temperature = 0.2f
                    }
                });

                AgentResponse<InvoiceResult> response =
                    await agent.RunAsync<InvoiceResult>(invoiceText);

                InvoiceResult? result = response.Result;

                if (!IsValidResult(result))
                    return null;

                return result;
            }
            catch (HttpRequestException)
            {
                // Ollama не запущена або модель не завантажена
                return null;
            }
            catch (TaskCanceledException)
            {
                // Модель не встигла відповісти (таймаут)
                return null;
            }
            catch (JsonException)
            {
                // Модель повернула невалідний JSON
                return null;
            }
        }

        private static bool IsValidResult(InvoiceResult? result)
        {
            if (result == null || result.Items == null) return false;

            foreach (var item in result.Items)
            {
                if (string.IsNullOrWhiteSpace(item.Name)) return false;
                if (item.Quantity < 0) return false;
                if (item.Price < 0) return false;
            }
            return true;
        }
    }
}