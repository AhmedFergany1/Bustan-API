using Bustan.Application.AI.Analysis.IServices;
using Bustan.Application.AI.RAG.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;


namespace Bustan.Infrastructure.AI.Analysis.Services
{
    public class AIService : IAIService
    {
        private readonly HttpClient _httpClient;
        
        private string _model;
        private readonly string _apiKey;
        private readonly string _generationUrl;

        private ILogger<AIService> _logger;
        public AIService(
            HttpClient httpClient, IConfiguration config,
            ILogger<AIService> logger)
        {
            _logger = logger;
            _httpClient = httpClient;

            _model = config["Gemini:Model"] ?? "gemini-2.5-flash";
            _apiKey = config["Gemini:ApiKey"]!;
            _generationUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent";
        }

        public async Task<string> ConvertToSql(string question)
        {
            //_model = _config["Gemini:Model"] ?? "gemini-2.5-flash";
            //var apiKey = _config["Gemini:ApiKey"]!;

            var prompt = $@"
            You are an expert SQL Server Query Generator.

            Database schema:
            Products(Id, Name, PurchasePrice, SellingPrice, InStock, SoldQuantity)
            Orders(Id, ProductId, TotalOrder, FinalOrder, OrderDate, Status)
            OrderItems(Id, Quantity, UnitPrice, FinalUnitPrice,
                SubTotal, FinalSubTotal, OrderId, ProductId)

            Status is an enum (stored as a string) with the following values:
                Pending,      
                Confirmed,    
                Preparing,    
                Shipped,      
                Delivered,    
                Cancelled,
                Returned

            Convert the following question into a safe SELECT SQL query only:

            Question: {question}

            Important:
            - Only return SQL
            - No explanation
            - Must start with SELECT
            ";

            var body = new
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

            var requestUrl = $"{_generationUrl}?key={_apiKey}";

            var jsonBody = JsonSerializer.Serialize(body);
            var content = new StringContent(
                jsonBody, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(requestUrl, content);

            var json = await response.Content.ReadAsStringAsync();
            Console.WriteLine(json);

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.TryGetProperty("error", out var error))
            {
                return $"Error: {error.GetProperty("message").GetString()!}";
            }

            if (root.TryGetProperty("candidates", out var candidates))
            {
                if (candidates.GetArrayLength() > 0)
                {
                    var contentResult = candidates[0]
                        .GetProperty("content")
                        .GetProperty("parts")[0]
                        .GetProperty("text")
                        .GetString();

                    return CleanSqlQuery(contentResult) ?? "";
                }
            }

            return "Failed to get a valid response from Gemini.";
        }
        public async Task<string> ExplainResult(string question, object data)
        {
            //_model = _config["Gemini:Model"]!;
            //var apiKey = _config["Gemini:ApiKey"]!;

            var prompt = $@"
                Explain the following SQL result in friendly
                Arabic or English depends on Question for the question:

                Question: {question}

                Result:
                {JsonSerializer.Serialize(data)}
            ";

            var body = new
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

            var requestUrl = $"{_generationUrl}?key={_apiKey}";

            var jsonBody = JsonSerializer.Serialize(body);
            var content = new StringContent(
                jsonBody, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(requestUrl, content);

            var json = await response.Content.ReadAsStringAsync();
            Console.WriteLine(json);

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.TryGetProperty("error", out var error))
            {
                return $"Error: {error.GetProperty("message").GetString()!}";
            }

            if (root.TryGetProperty("candidates", out var candidates))
            {
                if (candidates.GetArrayLength() > 0)
                {
                    var contentResult = candidates[0]
                        .GetProperty("content")
                        .GetProperty("parts")[0]
                        .GetProperty("text")
                        .GetString();

                    return contentResult ?? "";
                }
            }

            return "Failed to get a valid response from Gemini.";
        }


        private string CleanSqlQuery(string sqlQuery)
        {
            if (string.IsNullOrWhiteSpace(sqlQuery))
            {
                return string.Empty;
            }

            const string START_MARKER = "```sql";
            const string END_MARKER = "```";

            var cleanedQuery = sqlQuery.Trim();

            if (cleanedQuery.StartsWith(START_MARKER,
                StringComparison.OrdinalIgnoreCase))
            {
                cleanedQuery = cleanedQuery
                    .Substring(START_MARKER.Length).TrimStart();

                if (cleanedQuery.StartsWith('\n'))
                {
                    cleanedQuery = cleanedQuery.Substring(1).TrimStart();
                }
            }

            if (cleanedQuery.EndsWith(END_MARKER))
            {
                cleanedQuery = cleanedQuery.Substring(0, cleanedQuery.Length - END_MARKER.Length).TrimEnd();
            }

            return cleanedQuery.Trim();
        }


        // AIChat Messages
        public async Task<IntentDto> ExtractIntentAsync(
            List<ChatMessageDto> history)
        {
            var contents = new List<object>();

            var systemPrompt = "You are an intent extractor for product recommendations. Your only task is to analyze the user's current message and conversation history to fill out the following JSON object. Return the JSON object ONLY, with no extra text or explanation: { \"intent\", \"category\", \"budget\", \"features\", \"targetPerson\" }.";

            foreach (var msg in history)
            {
                var role = msg.Role.ToLower() == "user" ? "user" : "model";

                contents.Add(new
                {
                    role,
                    parts = new[] { new { text = msg.Content } }
                });
            }

            if (contents.Count == 0 || (string)((dynamic)contents.Last()).role != "user")
            {
                return new IntentDto { Intent = "unknown" };
            }

            var payload = new
            {
                systemInstruction = new
                {
                    parts = new[] { new { text = systemPrompt } }
                },
                contents = contents,
                generationConfig = new
                {
                    temperature = 0.0, // صفر عشان الدقة
                    maxOutputTokens = 512,
                    responseMimeType = "application/json",

                    // الإضافة السحرية: تعريف شكل الـ JSON المتوقع
                    responseSchema = new
                    {
                        type = "OBJECT",
                        properties = new
                        {
                            intent = new { type = "STRING" },
                            category = new { type = "STRING" },
                            budget = new { type = "NUMBER" },
                            features = new { type = "ARRAY", items = new { type = "STRING" } },
                            targetPerson = new { type = "STRING" }
                        },
                        required = new[] { "intent", "category" } // الحقول الإجبارية
                    }
                },
            };

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

            var jsonBody = JsonSerializer.Serialize(payload);

            var content = new StringContent(
                jsonBody, Encoding.UTF8, "application/json");

            var url = $"{_generationUrl}?key={_apiKey}";

            var res = await _httpClient.PostAsync(url, content);
            res.EnsureSuccessStatusCode();

            var txt = await res.Content.ReadAsStringAsync();

            try
            {
                using var doc = JsonDocument.Parse(txt);
                var root = doc.RootElement;

                if (root.TryGetProperty("candidates", out var candidates) &&
                    candidates.GetArrayLength() > 0)
                {
                    var c0 = candidates[0];
                    if (c0.TryGetProperty("content", out var contentElement) &&
                        contentElement.TryGetProperty("parts", out var parts) && 
                        parts.GetArrayLength() > 0)
                    {
                        var text = parts[0].GetProperty("text").GetString() ?? "";

                        // 3. محاولة التصحيح لو النص مقطوع (محاولة إغلاق القوس يدوياً كحل مؤقت)
                        if (text.Trim().EndsWith("\"") || text.Trim().EndsWith(","))
                        {
                            text += "}"; // محاولة ترقيع النص المقطوع
                        }

                        var parsed = TryDeserializeIntentFromFreeText(text);
                        if (parsed != null) return parsed;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Failed to parse intent from AI response: {Response}", txt);
            }

            return new IntentDto { Intent = "unknown" };
        }

        private IntentDto? TryDeserializeIntentFromFreeText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;

            var cleanedText = text.Replace("```json", string.Empty)
                                  .Replace("```", string.Empty)
                                  .Trim();

            var start = cleanedText.IndexOf('{');
            var end = cleanedText.LastIndexOf('}');

            if (start >= 0 && end > start)
            {
                cleanedText = cleanedText.Substring(start, end - start + 1);
                try
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        ReadCommentHandling = JsonCommentHandling.Skip, 
                        AllowTrailingCommas = true 
                    };

                    return JsonSerializer.Deserialize<IntentDto>(cleanedText, options);
                }
                catch (JsonException ex)
                {
                    return null;
                }
            }

            return null;
        }

        public async Task<string> GenerateRecommendationAsync(
            IntentDto intent, List<ProductRagDto> candidates,
            List<ChatMessageDto> history)
        {
            var systemPrompt = "You are a professional product recommender assistant. Be concise and explain reasons for your recommendation based ONLY on the provided product candidates and user intent. If no candidates are available, apologize politely and ask the user a clarifying question to refine the search.";

            var promptContent = new StringBuilder();
            promptContent.AppendLine("--- Intent and Candidates ---");
            promptContent.AppendLine($"Intent: {JsonSerializer.Serialize(intent)}");
            promptContent.AppendLine("Available Candidates:");

            if (candidates.Any())
            {
                foreach (var p in candidates)
                {
                    var descriptionSnippet = p.Description.Length > 150 ? 
                        p.Description.Substring(0, 150) + "..." : p.Description;

                    promptContent.AppendLine($"ID: {p.Id} | Name: {p.Name} | Price: {p.Price:C} | Stock: {p.InStock} | Details: {descriptionSnippet}");
                }
            }
            else
            {
                promptContent.AppendLine("No candidates found matching the current intent criteria.");
            }

            promptContent.AppendLine("--- Recommendation Request ---");
            promptContent.AppendLine("Generate the customer-facing recommendation now, considering the conversation history and the intent.");


            var contents = new List<object>();

            contents.Add(new
            {
                role = "user",
                parts = new[] { new { text = "Conversation Context and Product Data:\n" + promptContent.ToString() } }
            });

            foreach (var msg in history)
            {
                var role = msg.Role.ToLower() == "user" ? "user" : "model";
                contents.Add(new
                {
                    role,
                    parts = new[] { new { text = msg.Content } }
                });
            }

            var payload = new
            {
                systemInstruction = new
                {
                    parts = new[] { new { text = systemPrompt } }
                },
                contents = contents,
                generationConfig = new
                {
                    temperature = 0.2,
                    maxOutputTokens = 512,
                    responseMimeType = "application/json"
                },
            };

            var jsonBody = JsonSerializer.Serialize(payload);
            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            var url = $"{_generationUrl}?key={_apiKey}";

            var res = await _httpClient.PostAsync(url, content);

            res.EnsureSuccessStatusCode();

            var txt = await res.Content.ReadAsStringAsync();

            try
            {
                using var doc = JsonDocument.Parse(txt);
                var root = doc.RootElement;

                if (root.TryGetProperty("candidates", out var candidatesRoot) && candidatesRoot.GetArrayLength() > 0)
                {
                    var c0 = candidatesRoot[0];
                    if (c0.TryGetProperty("content", out var contentElement) &&
                        contentElement.TryGetProperty("parts", out var parts) && parts.GetArrayLength() > 0)
                    {
                        return parts[0].GetProperty("text").GetString() ??
                            "Recommendation service is currently unavailable.";
                    }
                }
            }
            catch (Exception)
            {
                // في حال فشل تحليل JSON، نعود بنص عام
            }

            return "Could not generate a recommendation based on the current data.";
        }
    }

}
