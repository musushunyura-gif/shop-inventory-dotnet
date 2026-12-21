using Microsoft.Extensions.AI;
using OllamaSharp;

namespace ShopInventory.Services
{
    public class EmbeddingService
    {
        private readonly IEmbeddingGenerator<string, Embedding<float>> _gen;

        public EmbeddingService(IConfiguration config, IHttpClientFactory factory)
        {
            _gen = new OllamaApiClient(
                factory.CreateClient("ollama"),
                config["Ollama:EmbeddingModel"]!);
        }

        public async Task<float[]> CreateAsync(string text)
        {
            ReadOnlyMemory<float> vector =
                await _gen.GenerateVectorAsync(text);
            return vector.ToArray();
        }
    }
}