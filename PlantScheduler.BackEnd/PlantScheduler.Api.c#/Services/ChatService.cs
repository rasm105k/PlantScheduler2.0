using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace PlantScheduler.BackEnd.Api.Repositories
{
    public class ChatService
    {
        private const string OpenAiBaseUrl = "https://api.openai.com/v1";
        private const string ChatCompletionsEndpoint = "/chat/completions";
        private readonly HttpClient _httpClient;
        private string? _apiKey;

        public ChatService(string apiKey)
        {
            _apiKey = apiKey;
            if (_httpClient == null)
                _httpClient = new HttpClient()
                {
                     BaseAddress = new Uri(OpenAiBaseUrl) 
                };
        }

        public string GetChatAnswer(string prompt)
        {
            var isAuthenticated = IsAuthenticated();

            if (!isAuthenticated)
                throw new InvalidOperationException("Authentication failed. Cannot send message.");

            var requestPayload = new
            {
                model = "gpt-4o-mini",
                messages = new[]
                {
                    new { role = "user", content = prompt }
                }

            };

            var json = JsonSerializer.Serialize(requestPayload);
            using var request = new HttpRequestMessage(HttpMethod.Post, ChatCompletionsEndpoint)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

            using var response = _httpClient.Send(request);
            var responseContent = response.Content.ReadAsStringAsync().ConfigureAwait(false).GetAwaiter().GetResult();

            using var doc = JsonDocument.Parse(responseContent);

            if (doc.RootElement.TryGetProperty("choices", out var choices) &&
                choices.GetArrayLength() > 0 &&
                choices[0].TryGetProperty("message", out var message) &&
                message.TryGetProperty("content", out var content))
            {
                return content.GetString() ?? string.Empty;
            }

            return doc.RootElement.ToString();
        }

        private bool IsAuthenticated()
        {
            const string ModelsEndpoint = "https://api.openai.com/v1/models";

            using var request = new HttpRequestMessage(HttpMethod.Get, ModelsEndpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            using var response = _httpClient.Send(request);
            return response.IsSuccessStatusCode;
        }
    }
}