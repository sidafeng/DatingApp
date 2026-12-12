using System.Text.Json;
using Dating.Models;
using System.Net.Http.Json;

namespace Dating.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<LoginResponse> LoginAsync(
            LoginRequest request,
            CancellationToken cancellationToken = default)
        {
            using var response = await _httpClient.PostAsJsonAsync(
                "api/auth/login",
                request,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                string message = await ReadErrorMessageAsync(
                    response, cancellationToken);

                throw new HttpRequestException(
                    message, null, response.StatusCode);
            }

            var result = await response.Content
                .ReadFromJsonAsync<LoginResponse>(
                    cancellationToken: cancellationToken);

            if (result is null
                || result.AccountId == Guid.Empty
                || string.IsNullOrWhiteSpace(result.AccessToken)
                || result.ExpiresAtUtc <= DateTimeOffset.UtcNow)
            {
                throw new InvalidOperationException(
                    "The server returned an invalid login response.");
            }

            return result;
        }

        public async Task<CreateAccountResponse> RegisterAsync(CreateAccountRequest request)
        {
            using var response = await _httpClient.PostAsJsonAsync("api/accounts", request);
            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(await ApiErrors.ReadAsync(response), null, response.StatusCode);
            return await response.Content.ReadFromJsonAsync<CreateAccountResponse>()
                ?? throw new InvalidOperationException("The server returned an empty registration response.");
        }

        private static async Task<string> ReadErrorMessageAsync(
            HttpResponseMessage response,
            CancellationToken cancellationToken)
        {
            const string fallback = "Unable to log in. Please try again.";

            if ((int)response.StatusCode >= 500)
            {
                return fallback;
            }

            try
            {
                var problem = await response.Content
                    .ReadFromJsonAsync<ApiProblemResponse>(
                        cancellationToken: cancellationToken);

                if (!string.IsNullOrWhiteSpace(problem?.Detail))
                {
                    return problem.Detail;
                }

                if (problem?.Errors is not null)
                {
                    string errors = string.Join(
                        Environment.NewLine,
                        problem.Errors.Values
                            .SelectMany(messages => messages)
                            .Where(message => !string.IsNullOrWhiteSpace(message))
                            .Distinct());

                    if (!string.IsNullOrWhiteSpace(errors))
                    {
                        return errors;
                    }
                }

                return fallback;
            }
            catch (JsonException)
            {
                return fallback;
            }
            catch (NotSupportedException)
            {
                return fallback;
            }
        }
    }
}
