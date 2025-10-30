using System.Text.Json;

namespace PlantScheduler.Api.Services
{
    public class FreeChatService
    {
        public async Task<string> CallFreeChatApi(string chatMessage)
        {

            var apiUrl = "https://apifreellm.com/api/chat";

            using var client = new HttpClient();
            
            var requestBody = new
            {
                message = chatMessage
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            try
            {
                var response = await client.PostAsync(apiUrl, content);

                var responseData = await response.Content.ReadAsStringAsync();
                return responseData;
                
            }
            catch (Exception e)
            {
                return $"Error calling Free Chat API: {e.Message}";
            }
        
        }
    }
}