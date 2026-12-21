using System.ComponentModel;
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
    }
}