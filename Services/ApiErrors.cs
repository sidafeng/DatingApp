using Dating.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace Dating.Services
{
    public static class ApiErrors
    {
        public static async Task<string> ReadAsync(HttpResponseMessage response, CancellationToken cancellationToken = default)
        {
            const string fallback = "The request could not be completed. Please try again.";
            if ((int)response.StatusCode >= 500) return fallback;
            try
            {
                var problem = await response.Content.ReadFromJsonAsync<ApiProblemResponse>(cancellationToken: cancellationToken);
                if (!string.IsNullOrWhiteSpace(problem?.Detail)) return problem.Detail;
                var errors = problem?.Errors?.Values.SelectMany(values => values).Where(value => !string.IsNullOrWhiteSpace(value)).Distinct();
                if (errors is not null)
                {
                    string text = string.Join(Environment.NewLine, errors);
                    if (!string.IsNullOrWhiteSpace(text)) return text;
                }
            }
            catch (JsonException) { }
            catch (NotSupportedException) { }
            return fallback;
        }
    }
}
