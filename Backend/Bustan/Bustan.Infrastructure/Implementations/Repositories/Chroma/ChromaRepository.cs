using Bustan.Application.Interfaces.IRepositories.Chroma;
using Bustan.Domain.Entities;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;

namespace Bustan.Infrastructure.Implementations.Repositories.Chroma
{
    public class ChromaRepository : IChromaRepository
    {
        private readonly HttpClient _http;

        private readonly string _baseUrl;
        private readonly string _collectionName = "products";

        public ChromaRepository(HttpClient http, IConfiguration config)
        {
            _http = http;
            _baseUrl = config["Chroma:BaseUrl"] ?? "http://localhost:8000";
        }

        public async Task EnsureCollectionExistsAsync(string name)
        {
            var url = $"{_baseUrl}/api/v2/tenants/default_tenant/" +
                $"databases/default_database/collections/{name}";

            var exists = await _http.GetAsync(url);

            if (exists.IsSuccessStatusCode)
                return;

            var createUrl = $"{_baseUrl}/api/v2/tenants/default_tenant/" +
                $"databases/default_database/collections";

            var body = new
            {
                name,
                metadata = new { description = "Product embeddings collection" }
            };

            await _http.PostAsJsonAsync(createUrl, body);
        }

        public async Task AddOrUpdateProductAsync(Product p)
        {
            await EnsureCollectionExistsAsync(_collectionName);

            var url = $"{_baseUrl}/api/v2/tenants/default_tenant/databases/" +
                $"default_database/collections/{_collectionName}/upsert";

            var document = new
            {
                ids = new[] { p.Id.ToString() },
                documents = new[]
                {
                    $"{p.Name}. {p.Description}. {p.Category}. " +
                    $"InStock: {p.InStock}. Price: {p.SellingPrice}"
                },
                metadatas = new[]
                {
                    new {
                        productId = p.Id,
                        name = p.Name,
                        price = p.SellingPrice,
                        category = p.Category,
                        inStock = p.InStock,
                    }
                }
            };

            await _http.PostAsJsonAsync(url, document);
        }

        public async Task<List<string>> SearchAsync(string query, int limit = 5)
        {
            await EnsureCollectionExistsAsync(_collectionName);

            var url = $"{_baseUrl}/api/v2/tenants/default_tenant/databases/" +
                $"default_database/collections/{_collectionName}/query";

            var body = new
            {
                query_texts = new[] { query },
                n_results = limit
            };

            var res = await _http.PostAsJsonAsync(url, body);
            var json = await res.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);

            var ids = doc.RootElement
                .GetProperty("ids")[0]
                .EnumerateArray()
                .Select(x => x.GetString()!)
                .ToList();

            return ids;
        }
    }
}
