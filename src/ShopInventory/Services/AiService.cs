namespace ShopInventory.Services
{
    public interface IAiService
    {
        Task<string> ParseInvoiceAsync(string invoiceText);
        Task<string> AskQuestionAsync(string question);
        Task<string> GenerateOrderAsync();
    }

    public class AiService : IAiService
    {
        public Task<string> ParseInvoiceAsync(string invoiceText)
            => Task.FromResult("AI-1: Товари з накладної розпізнано (заглушка)");

        public Task<string> AskQuestionAsync(string question)
            => Task.FromResult("AI-2: Відповідь на запитання (заглушка)");

        public Task<string> GenerateOrderAsync()
            => Task.FromResult("AI-3: Замовлення створено (заглушка)");
    }
}