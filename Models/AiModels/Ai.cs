using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Vision_2025__GigHire_.Controllers;
namespace Vision_2025__GigHire_.Models.AiModels
{
    public class Ai
    {
        public async Task<string> CallGroqjobAsync(string prompt , HttpClient _httpClient , ILogger _logger)
        {
            const string apiKey = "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";

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            var requestData = new
            {
                model = "Gemma2-9B-IT",
                messages = new[] { new { role = "user", content = prompt.Trim() } },
                temperature = 0.2,
                max_tokens = 2000
            };

            var json = System.Text.Json.JsonSerializer.Serialize(requestData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://api.groq.com/openai/v1/chat/completions", content);
            var responseString = await response.Content.ReadAsStringAsync();

            _logger.LogInformation("📄 Groq response received.");
            _logger.LogInformation("Full Response: " + responseString);

            try
            {
                var resultObj = System.Text.Json.JsonDocument.Parse(responseString);

                if (resultObj.RootElement.TryGetProperty("choices", out var choices))
                {
                    var message = choices[0].GetProperty("message").GetProperty("content").ToString();
                    return message.Trim();
                }
                else if (resultObj.RootElement.TryGetProperty("error", out var error))
                {
                    return $"❌ LLM Error: {error.GetProperty("message").ToString()}";
                }
                else
                {
                    return $"❌ Unexpected response:\n{responseString}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing Groq response");
                return $"❌ Failed to parse response:\n{responseString}";
            }
        }

        public async Task<string> CallGroqAsync(string prompt, HttpClient _httpClient, ILogger _logger)
        {
            const string apiKey = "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";

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            var requestData = new
            {
                model = "Gemma2-9B-IT",
                messages = new[]
                {
                    new { role = "user", content = prompt.Trim() }
                },
                temperature = 0.2,
                max_tokens = 1000
            };

            var json = System.Text.Json.JsonSerializer.Serialize(requestData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://api.groq.com/openai/v1/chat/completions", content);
            var responseString = await response.Content.ReadAsStringAsync();

            _logger.LogInformation("📄 Groq response received.");

            try
            {
                var resultObj = System.Text.Json.JsonDocument.Parse(responseString);

                if (resultObj.RootElement.TryGetProperty("choices", out var choices))
                {
                    var message = choices[0].GetProperty("message").GetProperty("content").ToString();
                    return message.Trim();
                }
                else if (resultObj.RootElement.TryGetProperty("error", out var error))
                {
                    return $"❌ LLM Error: {error.GetProperty("message").ToString()}";
                }
                else
                {
                    return $"❌ Unexpected response:\n{responseString}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing Groq response");
                return $"❌ Failed to parse response:\n{responseString}";
            }
        }

    }
}
