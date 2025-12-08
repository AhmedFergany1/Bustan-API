using Bustan.Application.AI.IServices;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;


namespace Bustan.Infrastructure.AI.Services
{
    public class AIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly string _baseUrl =
          "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent";

        private string _model;

        public AIService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<string> ConvertToSql(string question)
        {
            _model = _config["Gemini:Model"] ?? "gemini-2.5-flash";
            var apiKey = _config["Gemini:ApiKey"]!;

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

            var requestUrl = $"{_baseUrl}?key={apiKey}";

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
            _model = _config["Gemini:Model"]!;
            var apiKey = _config["Gemini:ApiKey"]!;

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

            var requestUrl = $"{_baseUrl}?key={apiKey}";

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
    }
}
