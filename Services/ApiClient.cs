using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Dating.Services
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly SessionService _sessionService;

        public ApiClient(HttpClient httpClient, SessionService sessionService)
        {
            _httpClient = httpClient;
            _sessionService = sessionService;
        }

        public async Task<T> SendAsync<T>(HttpMethod method, string path, object? body = null)
        {
            using var response = await SendRequestAsync(method, path, body);
            return await response.Content.ReadFromJsonAsync<T>()
                ?? throw new InvalidOperationException("The server returned an empty response.");
        }

        public async Task SendAsync(HttpMethod method, string path, object? body = null)
        {
            using var response = await SendRequestAsync(method, path, body);
        }

        public async Task<byte[]> GetBytesAsync(string path)
        {
            using var response = await SendRequestAsync(HttpMethod.Get, path, null);
            return await response.Content.ReadAsByteArrayAsync();
        }

        private async Task<HttpResponseMessage> SendRequestAsync(HttpMethod method, string path, object? body)
        {
            var session = await _sessionService.GetAsync()
                ?? throw new UnauthorizedAccessException("Your session expired. Please log in again.");
            using var request = new HttpRequestMessage(method, path);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);
            if (body is HttpContent content) request.Content = content;
            else if (body is not null) request.Content = JsonContent.Create(body, body.GetType());
            var response = await _httpClient.SendAsync(request);
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                response.Dispose();
                _sessionService.Clear();
                throw new UnauthorizedAccessException("Your session expired. Please log in again.");
            }
            if (!response.IsSuccessStatusCode)
            {
                using (response)
                {
                    string message = await ApiErrors.ReadAsync(response);
                    throw new HttpRequestException(message, null, response.StatusCode);
                }
            }
            return response;
        }
    }
}
