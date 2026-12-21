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
            return today;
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

            return JsonSerializer.Serialize(products);
        }
    }
}