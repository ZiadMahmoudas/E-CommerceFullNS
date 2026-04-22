// API/Services/GeminiService.cs - ✅ Using Google Gemini
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;

namespace API.Services
{
    public class GeminiService
    {
        private readonly ILogger<GeminiService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiKey;

        public GeminiService(
            ILogger<GeminiService> logger, 
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _apiKey = configuration["Gemini:ApiKey"] ?? throw new Exception("Gemini API Key is missing!");

            _logger.LogInformation($"✨ Gemini AI initialized successfully");
        }

        public async Task<string> GetChatResponseAsync(string userMessage, string? systemPrompt = null)
        {
            try
            {
                var shortMessage = userMessage.Length > 50 
                    ? userMessage.Substring(0, 50) + "..." 
                    : userMessage;
                
                _logger.LogInformation($"🤖 Gemini Request: {shortMessage}");

                var defaultSystemPrompt = 
                    "أنت مساعد ذكي لمتجر إلكتروني. " +
                    "رد بطريقة ودية ومختصرة (2-3 أسطر فقط). " +
                    "استخدم الإيموجي المناسبة. " +
                    "تكلم بالعربية دائماً.";

                var fullPrompt = $"{systemPrompt ?? defaultSystemPrompt}\n\nالسؤال: {userMessage}";

                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = fullPrompt }
                            }
                        }
                    }
                };

                var json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                using var httpClient = _httpClientFactory.CreateClient();
                httpClient.Timeout = TimeSpan.FromSeconds(30);

                var url = $"https://generativelanguage.googleapis.com/v1/models/gemini-2.5-flash:generateContent?key={_apiKey}";

                _logger.LogInformation($"🚀 Sending request to Gemini API...");

                var response = await httpClient.PostAsync(url, content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"❌ Gemini API Error ({response.StatusCode}): {responseBody}");
                    return "عذراً، حدث خطأ في الاتصال بالذكاء الاصطناعي. يرجى المحاولة مرة أخرى.";
                }

                var result = JsonConvert.DeserializeObject<GeminiResponse>(responseBody);

                var aiResponse = result?.Candidates?.FirstOrDefault()
                    ?.Content?.Parts?.FirstOrDefault()
                    ?.Text?.Trim()
                    ?? "عذراً، لم أستطع الحصول على رد.";

                var shortResponse = aiResponse.Length > 50 
                    ? aiResponse.Substring(0, 50) + "..." 
                    : aiResponse;

                _logger.LogInformation($"✅ Gemini Response: {shortResponse}");

                return aiResponse;
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError($"❌ Gemini timeout: {ex.Message}");
                return "عذراً، استغرق الرد وقتاً طويلاً. يرجى المحاولة مرة أخرى.";
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError($"❌ Gemini network error: {ex.Message}");
                return "عذراً، حدث خطأ في الاتصال بالشبكة. يرجى المحاولة مرة أخرى.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Gemini unexpected error: {ex.Message}\n{ex.StackTrace}");
                return "عذراً، حدث خطأ. يرجى المحاولة مرة أخرى أو التواصل مع الدعم.";
            }
        }

        public async Task<string> GetProductRecommendationAsync(string userQuery)
        {
            var systemPrompt =
                "أنت خبير في التوصية بالمنتجات لمتجر إلكتروني. " +
                "منتجاتنا المتاحة:\n" +
                "- iPhone 15 Pro: $999 (هاتف ذكي متطور)\n" +
                "- Samsung Galaxy S24: $899 (هاتف أندرويد قوي)\n" +
                "- MacBook Pro M3: $1999 (لابتوب احترافي)\n" +
                "- AirPods Pro: $249 (سماعات لاسلكية)\n\n" +
                "وفقاً لطلب العميل، اقترح المنتج الأنسب بطريقة مختصرة وجذابة (3-4 أسطر فقط). " +
                "استخدم إيموجي مناسبة واذكر السعر والمميزات الرئيسية.";

            return await GetChatResponseAsync(userQuery, systemPrompt);
        }

        // Response Models
        private class GeminiResponse
        {
            public List<Candidate>? Candidates { get; set; }
        }

        private class Candidate
        {
            public ContentData? Content { get; set; }
        }

        private class ContentData
        {
            public List<Part>? Parts { get; set; }
        }

        private class Part
        {
            public string? Text { get; set; }
        }
    }
}