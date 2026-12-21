using System.Diagnostics;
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
        private readonly ILogger<AiService> _logger;

        public AiService(IChatClient chat, ILogger<AiService> logger)
        {
            _chat = chat;
            _logger = logger;
            _ai1Prompt = File.ReadAllText(
                Path.Combine(AppContext.BaseDirectory, "Prompts", "ai1-system.txt"));
        }

        public async Task<string> AskAsync(string instructions,
            string userText, string feature = "ai")
        {
            var agent = new ChatClientAgent(_chat, new ChatClientAgentOptions
            {
                ChatOptions = new ChatOptions
                {
                    Instructions = instructions,
                    MaxOutputTokens = 500
                }
            });

            var timer = Stopwatch.StartNew();
            AgentResponse response = await agent.RunAsync(userText);
            _logger.LogInformation(
                "AI {Feature}: {Ms} ms, input {In} tokens, output {Out} tokens",
                feature, timer.ElapsedMilliseconds,
                response.Usage?.InputTokenCount ?? 0,
                response.Usage?.OutputTokenCount ?? 0);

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
                        Temperature = 0.2f,
                        MaxOutputTokens = 500
                    }
                });

                string message = PromptData.Wrap("user_text", invoiceText);

                var timer = Stopwatch.StartNew();
                AgentResponse<InvoiceResult> response =
                    await agent.RunAsync<InvoiceResult>(message);
                _logger.LogInformation(
                    "AI {Feature}: {Ms} ms, input {In} tokens, output {Out} tokens",
                    "ai-1", timer.ElapsedMilliseconds,
                    response.Usage?.InputTokenCount ?? 0,
                    response.Usage?.OutputTokenCount ?? 0);

                InvoiceResult? result = response.Result;

                if (!IsValidResult(result))
                    return null;

                return result;
            }
            catch (HttpRequestException)
            {
                return null;
            }
            catch (TaskCanceledException)
            {
                return null;
            }
            catch (JsonException)
            {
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