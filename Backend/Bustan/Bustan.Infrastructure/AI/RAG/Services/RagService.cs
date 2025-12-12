using Bustan.Application.AI.RAG.DTOs;
using Bustan.Application.AI.RAG.IServices;
using Bustan.Application.Common.Exceptions;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Text;
using System.Text.Json;

namespace Bustan.Infrastructure.AI.RAG.Services
{
    public class RagService : IRagService
    {
        private readonly HttpClient _httpClient;
        private readonly string _chromaBaseAddress = "http://localhost:8000";
        private readonly string _apiKey;
        private readonly string _geminiEmbedding = "https://generativelanguage.googleapis.com/v1beta/models/text-embedding-004:embedContent";
        private readonly string _geminiGeneration = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent";

        private readonly string _tenant = "default_tenant";
        private readonly string _database = "default_database";
        public RagService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["Gemini:ApiKey"]!;
        }

        private async Task<List<float>> GetEmbeddingAsync(string text)
        {
            var url = $"{_geminiEmbedding}?key={_apiKey}";

            var body = new
            {
                content = new
                {
                    parts = new[] { new { text } }
                }
            };

            var jsonBody = JsonSerializer.Serialize(body);
            var content = new StringContent(
                jsonBody, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.TryGetProperty("embedding", out var embeddingElement) &&
                embeddingElement.TryGetProperty("values", out var values))
            {
                return values.EnumerateArray()
                    .Select(v => v.GetSingle()).ToList();
            }

            throw new Exception("Failed to extract embedding vector from Gemini response.");
        }

        private static List<string> ChunkText(
            string text, int chunkSize = 1000, int overlap = 200)
        {
            var chunks = new List<string>();
            if (string.IsNullOrEmpty(text)) return chunks;

            int start = 0;
            while (start < text.Length)
            {
                int length = Math.Min(chunkSize, text.Length - start);
                chunks.Add(text.Substring(start, length));
                if (start + length == text.Length) break;
                start += Math.Max(1, length - overlap);
            }

            return chunks;
        }

        public async Task IndexDocumentAsync(
            Stream stream, string fileName, string collectionName)
        {
            //61fae4c1-61b3-4f03-97dc-8f8ff274f60a
            string CollectionId = await CreateCollectionIfNotExistsAsync(
                collectionName);

            using var reader = new StreamReader(stream);
            var fileContent = await reader.ReadToEndAsync();

            var chunks = ChunkText(fileContent, 1000, 200);

            var texts = new List<string>();
            var metadatas = new List<Dictionary<string, object>>();
            var embeddings = new List<List<float>>();
            var ids = new List<string>();

            for (int i = 0; i < chunks.Count; i++)
            {
                var chunk = chunks[i];
                var vector = await GetEmbeddingAsync(chunk);

                texts.Add(chunk);
                embeddings.Add(vector);
                metadatas.Add(new Dictionary<string, object> {
                    { "source", fileName },
                    { "chunk_index", i }
                });
                ids.Add(Guid.NewGuid().ToString());
            }

            var payload = new
            {
                ids,
                embeddings,
                metadatas,
                documents = texts
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(
                json, Encoding.UTF8, "application/json");

            var addUrl = $"{_chromaBaseAddress}/api/v2/tenants/{_tenant}/" +
                $"databases/{_database}/collections/{CollectionId}/add";

            var addResp = await _httpClient.PostAsync(addUrl, content);

            if (!addResp.IsSuccessStatusCode)
            {
                var body = await addResp.Content.ReadAsStringAsync();
                throw new Exception($"Failed to add vectors to Chroma. Status: {addResp.StatusCode}, Body: {body}");
            }
        }

        public async Task<string> CreateCollectionIfNotExistsAsync(
            string collectionName)
        {

            var collectionId = await GetCollectionIdAsync(collectionName);

            if (collectionId != null)
            {
                return collectionId;
            }

            // 2) Create collection
            var baseUrl = $"{_chromaBaseAddress}/api/v2/tenants/{_tenant}" +
                            $"/databases/{_database}/collections";

            var createPayload = new
            {
                name = collectionName,
                metadata = new { description = "Collection for " + collectionName },
                get_or_create = true
            };

            var content = new StringContent(
                JsonSerializer.Serialize(createPayload),
                Encoding.UTF8,
                "application/json"
            );

            var createResp = await _httpClient.PostAsync(baseUrl, content);

            if (!createResp.IsSuccessStatusCode)
            {
                var raw = await createResp.Content.ReadAsStringAsync();
                throw new Exception($"Failed to create collection '{collectionName}'. Status: {createResp.StatusCode}, Body: {raw}");
            }

            // 3) Read ID from create response
            var createBody = await createResp.Content.ReadAsStringAsync();
            using (var doc2 = JsonDocument.Parse(createBody))
            {
                if (doc2.RootElement.TryGetProperty("id", out var idProp))
                    return idProp.GetString() ?? throw new Exception("Collection ID not returned in create response.");
            }

            throw new Exception("No ID returned from Chroma after collection creation.");
        }

        private async Task<string?> GetCollectionIdAsync(string collectionName)
        {
            var baseUrl = $"{_chromaBaseAddress}/api/v2/tenants/{_tenant}/databases/{_database}/collections";
            var encoded = Uri.EscapeDataString(collectionName);

            var getUrl = $"{baseUrl}/{encoded}";
            var check = await _httpClient.GetAsync(getUrl);

            if (check.StatusCode == HttpStatusCode.OK)
            {
                var body = await check.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(body);

                if (doc.RootElement.TryGetProperty("id", out var idProp))
                    return idProp.GetString() ?? throw new NotFoundException("CollectionIDNotFound.");

            }
            return null;
        }
        public async Task<string> AskWithRAGAsync(
            string question, string collectionName)
        {
            var colId = await GetCollectionIdAsync(collectionName) ??
                throw new BadRequestException("NoCollectionWithThisName");

            var qEmbedding = await GetEmbeddingAsync(question);

            var queryPayload = new
            {
                query_embeddings = new[] { qEmbedding },
                n_results = 4,
                include = new[] { "documents", "metadatas", "distances" }
            };

            var qJson = JsonSerializer.Serialize(queryPayload);
            var content = new StringContent(qJson, Encoding.UTF8, "application/json");

            var queryUrl = $"{_chromaBaseAddress}/api/v2/tenants/{_tenant}/databases/{_database}/collections/{colId}/query";

            var resp = await _httpClient.PostAsync(queryUrl, content);

            try
            {
                resp.EnsureSuccessStatusCode();
            }
            catch
            {
                throw new BadRequestException("InternalServerError");
            }

            var json = await resp.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // Chroma returns arrays for documents/metadatas per query. We provided a single query so take [0]
            var sb = new StringBuilder();

            if (root.TryGetProperty("documents", out var documentsElement)
                && documentsElement.ValueKind == JsonValueKind.Array)
            {
                var first = documentsElement[0];
                if (first.ValueKind == JsonValueKind.Array)
                {
                    foreach (var d in first.EnumerateArray())
                    {
                        sb.AppendLine(d.GetString());
                        sb.AppendLine("\n---\n");
                    }
                }
            }

            if (sb.Length == 0)
            {
                return string.Empty;
            }

            var context = sb.ToString();

            var systemPrompt = "أنت مساعد آلي ذكي ومتخصص. مهمتك هي الإجابة على سؤال المستخدم بدقة بناءً على 'السياق' المرفق فقط. وباستخدام لغة السؤال المرفق. لا تستخدم معلومات خارج السياق. إذا لم تجد الإجابة في السياق، أجب بأن المعلومات غير متوفرة.";

            var prompt = $@"
                {systemPrompt}

                السياق:
                {context}

                سؤال المستخدم: {question}

                الإجابة:
            ";

            var generationUrl = $"{_geminiGeneration}?key={_apiKey}";

            var generationBody = new
            {
                contents = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                }
            };

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

            var genJsonBody = JsonSerializer.Serialize(generationBody);
            var genContent = new StringContent(
                genJsonBody, Encoding.UTF8, "application/json");

            var genResponse = await _httpClient.PostAsync(generationUrl, genContent);
            genResponse.EnsureSuccessStatusCode();

            var genJson = await genResponse.Content.ReadAsStringAsync();
            using var genDoc = JsonDocument.Parse(genJson);
            var genRoot = genDoc.RootElement;

            if (genRoot.TryGetProperty("candidates", out var candidates) && candidates.GetArrayLength() > 0)
            {
                var candidate = candidates[0];
                if (candidate.TryGetProperty("content", out var contentElement) &&
                    contentElement.TryGetProperty("parts", out var parts) && parts.GetArrayLength() > 0)
                {
                    return parts[0].GetProperty("text").GetString() ?? "فشل الذكاء الاصطناعي في صياغة الإجابة.";
                }
            }

            return "فشل في تحليل استجابة الذكاء الاصطناعي.";

        }


        // AIChatMessages
        public async Task UpsertProductAsync(ProductRagDto product)
        {
            string documentText =
                $"{product.Name}. {product.Description}. Price: {product.Price}. InStock: {product.InStock}";

            var chunks = ChunkText(documentText, 1000, 200);

            var embeddings = new List<List<float>>();
            foreach (var chunk in chunks)
            {
                var emb = await GetEmbeddingAsync(chunk);
                embeddings.Add(emb);
            }

            var doc = new
            {
                ids = chunks.Select((_, index) => $"{product.Id}_{index}").ToArray(),
                documents = chunks.ToArray(),
                embeddings = embeddings.ToArray(),
                metadatas = chunks.Select(_ => new
                {
                    price = product.Price,
                    inStock = product.InStock
                }).ToArray()
            };

            var json = JsonSerializer.Serialize(doc);

            string colId = await CreateCollectionIfNotExistsAsync("products");

            var res = await _httpClient.PostAsync(
                $"{_chromaBaseAddress}/api/v2/tenants/{_tenant}/databases/{_database}/collections/{colId}/upsert",
                new StringContent(json, Encoding.UTF8, "application/json"));

            res.EnsureSuccessStatusCode();
        }

        public async Task<List<ProductRagDto>> SemanticSearchAsync(string query, int topK = 5)
        {
            string? colId = await GetCollectionIdAsync("products");
            if (colId == null)
                return new List<ProductRagDto>();

            var queryEmbedding = await GetEmbeddingAsync(query);

            var payload = new
            {
                query_embeddings = new[] { queryEmbedding },
                n_results = topK,
                include = new[] { "documents", "metadatas", "distances" }
            };

            var qJson = JsonSerializer.Serialize(payload);
            var content = new StringContent(qJson, Encoding.UTF8, "application/json");

            var queryUrl = $"{_chromaBaseAddress}/api/v2/tenants/{_tenant}/databases/{_database}/collections/{colId}/query";

            var res = await _httpClient.PostAsync(queryUrl, content);

            if (!res.IsSuccessStatusCode)
                return new List<ProductRagDto>();

            var txt = await res.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(txt);
            var root = doc.RootElement;

            var list = new List<ProductRagDto>();

            if (root.TryGetProperty("ids", out var idsOuter) &&
                root.TryGetProperty("documents", out var docsOuter) &&
                root.TryGetProperty("metadatas", out var metasOuter))
            {
                if (idsOuter.GetArrayLength() > 0)
                {
                    var ids = idsOuter[0];
                    var docs = docsOuter[0];
                    var metas = metasOuter[0];

                    for (int i = 0; i < ids.GetArrayLength(); i++)
                    {
                        string id = ids[i].GetString() ?? "";
                        string document = docs[i].GetString() ?? "";
                        var metadata = metas[i]; 

                        decimal price = 0m;
                        int inStock = 0;

                        // قراءة الـ Price
                        if (metadata.TryGetProperty("price", out var priceProp))
                        {
                            if (priceProp.ValueKind == JsonValueKind.Number && priceProp.TryGetDecimal(out var pDec))
                            {
                                price = pDec;
                            }
                            else if (priceProp.ValueKind == JsonValueKind.String &&
                                     decimal.TryParse(priceProp.GetString(), out var pParsed))
                            {
                                price = pParsed;
                            }
                        }

                        // قراءة الـ InStock
                        if (metadata.TryGetProperty("inStock", out var stockProp))
                        {
                            if (stockProp.ValueKind == JsonValueKind.Number && stockProp.TryGetInt32(out var sInt))
                            {
                                inStock = sInt;
                            }
                            else if (stockProp.ValueKind == JsonValueKind.String &&
                                     int.TryParse(stockProp.GetString(), out var sParsed))
                            {
                                inStock = sParsed;
                            }
                        }

                        list.Add(new ProductRagDto
                        {
                            Id = id,
                            // بنحاول نفصل الاسم من النص لو هو أول جملة، أو نحط النص كله
                            Name = document.Split('.').FirstOrDefault() ?? document,
                            Description = document,
                            Price = price,
                            InStock = inStock
                        });
                    }
                }
            }

            return list;
        }
    }
}