using System.ComponentModel;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ShopInventory.Data;

namespace ShopInventory.Services
{
    public class AgentTools
    {
        private readonly AppDbContext _context;
        private readonly EmbeddingService _embeddings;
        private readonly VectorStore _store;

        public List<string> Actions { get; } = new();

        public AgentTools(AppDbContext context, EmbeddingService embeddings, VectorStore store)
        {
            _context = context;
            _embeddings = embeddings;
            _store = store;
        }

        [Description("Returns today's date in the format yyyy-MM-dd.")]
        public string GetToday()
        {
            string today = DateTime.Today.ToString("yyyy-MM-dd");
            Actions.Add($"get_today() -> {today}");
            return PromptData.Wrap("tool_result", today);
        }

        [Description("Lists products with quantity less than min_quantity. Returns product id, name, quantity, price as JSON.")]
        public async Task<string> ListLowStock(
            [Description("Minimum quantity threshold (exclusive)")] int minQuantity)
        {
            Actions.Add($"list_low_stock({minQuantity})");

            var products = await _context.Products
                .Where(p => p.Quantity < minQuantity)
                .Select(p => new { p.Id, p.Name, p.Quantity, p.Price })
                .ToListAsync();

            string json = JsonSerializer.Serialize(products);
            return PromptData.Wrap("tool_result", json);
        }

        [Description("Updates the quantity of a product by product_id. Quantity must be non-negative.")]
        public async Task<string> UpdateQuantity(
            [Description("Product identifier (id)")] int productId,
            [Description("New non-negative quantity")] int quantity)
        {
            Actions.Add($"update_quantity({productId}, {quantity})");

            if (quantity < 0)
                return PromptData.Wrap("tool_result", "Error: quantity must be non-negative.");

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId);
            if (product == null)
                return PromptData.Wrap("tool_result", "Error: product not found.");

            product.Quantity = quantity;
            await _context.SaveChangesAsync();

            string content = $"Title: {product.Name}. Text: Кількість: {product.Quantity}, Ціна: {product.Price}";
            float[] vector = await _embeddings.CreateAsync(content);
            await _store.SaveAsync(product.Id, content, vector);

            return PromptData.Wrap("tool_result", $"Updated product {product.Id} ({product.Name}): quantity = {quantity}.");
        }
    }
}