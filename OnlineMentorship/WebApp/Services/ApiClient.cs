using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace WebApp.Services
{
    public class ApiClient
    {
        private readonly IHttpClientFactory _factory;

        public ApiClient(IHttpClientFactory factory)
        {
            _factory = factory;
        }

        private HttpClient Create(string? token = null)
        {
            var client = _factory.CreateClient("Api");
            if (!string.IsNullOrWhiteSpace(token))
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        public async Task<T?> GetAsync<T>(string url, string? token = null)
        {
            var res = await Create(token).GetAsync(url);
            if (!res.IsSuccessStatusCode) return default;
            var json = await res.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<(bool ok, string? error, TOut? data)> PostAsync<TIn, TOut>(string url, TIn body, string? token = null)
        {
            var json = JsonSerializer.Serialize(body);
            var res = await Create(token).PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));

            var content = await res.Content.ReadAsStringAsync();
            if (!res.IsSuccessStatusCode)
                return (false, string.IsNullOrWhiteSpace(content) ? res.ReasonPhrase : content, default);

            if (typeof(TOut) == typeof(string))
                return (true, null, (TOut)(object)content);

            var data = JsonSerializer.Deserialize<TOut>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return (true, null, data);
        }

        public async Task<(bool ok, string? error)> PutAsync<TIn>(string url, TIn body, string? token = null)
        {
            var json = JsonSerializer.Serialize(body);
            var res = await Create(token).PutAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));

            var content = await res.Content.ReadAsStringAsync();
            if (!res.IsSuccessStatusCode)
                return (false, string.IsNullOrWhiteSpace(content) ? res.ReasonPhrase : content);

            return (true, null);
        }
    }
}
