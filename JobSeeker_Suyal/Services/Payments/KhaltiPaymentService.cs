using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace JobSeeker_Suyal.Services.Payments;

public interface IKhaltiPaymentService
{
    Task<KhaltiInitiateResponse> InitiateAsync(KhaltiInitiateRequest request, CancellationToken cancellationToken = default);
    Task<KhaltiLookupResponse> LookupAsync(string pidx, CancellationToken cancellationToken = default);
}

public class KhaltiPaymentService : IKhaltiPaymentService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _httpClient;
    private readonly KhaltiOptions _options;
    private readonly ILogger<KhaltiPaymentService> _logger;

    public KhaltiPaymentService(HttpClient httpClient, IOptions<KhaltiOptions> options, ILogger<KhaltiPaymentService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<KhaltiInitiateResponse> InitiateAsync(KhaltiInitiateRequest request, CancellationToken cancellationToken = default)
    {
        var response = await SendAsync<KhaltiInitiateResponse>("epayment/initiate/", request, cancellationToken);
        if (string.IsNullOrWhiteSpace(response.Pidx) || string.IsNullOrWhiteSpace(response.PaymentUrl))
        {
            throw new InvalidOperationException("Khalti did not return a payment URL.");
        }

        return response;
    }

    public Task<KhaltiLookupResponse> LookupAsync(string pidx, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(pidx))
        {
            throw new ArgumentException("Payment identifier is required.", nameof(pidx));
        }

        return SendAsync<KhaltiLookupResponse>("epayment/lookup/", new KhaltiLookupRequest { Pidx = pidx }, cancellationToken);
    }

    private async Task<T> SendAsync<T>(string relativePath, object payload, CancellationToken cancellationToken)
    {
        var secretKey = NormalizeSecretKey(_options.SecretKey);
        if (string.IsNullOrWhiteSpace(secretKey))
        {
            throw new InvalidOperationException("Khalti secret key is not configured. Set Khalti:SecretKey in appsettings.");
        }

        var baseUrl = _options.BaseUrl.EndsWith('/') ? _options.BaseUrl : _options.BaseUrl + "/";
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(new Uri(baseUrl), relativePath))
        {
            Content = new StringContent(JsonSerializer.Serialize(payload, JsonOptions), Encoding.UTF8, "application/json")
        };
        // Khalti expects: Authorization: Key <secret_key>
        request.Headers.Authorization = new AuthenticationHeaderValue("Key", secretKey);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Khalti request to {Path} failed with {StatusCode}: {Body}", relativePath, (int)response.StatusCode, body);
            throw new InvalidOperationException(ExtractErrorMessage(body) ?? "Khalti request failed. Please try again.");
        }

        var result = JsonSerializer.Deserialize<T>(body, JsonOptions);
        if (result is null)
        {
            throw new InvalidOperationException("Khalti returned an empty response.");
        }

        return result;
    }

    private static string NormalizeSecretKey(string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return string.Empty;
        }

        var trimmed = key.Trim();
        // Allow users to paste either the raw key or the full "Key xxx" value.
        if (trimmed.StartsWith("Key ", StringComparison.OrdinalIgnoreCase))
        {
            trimmed = trimmed[4..].Trim();
        }

        return trimmed;
    }

    private static string? ExtractErrorMessage(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }

        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.Object)
            {
                if (root.TryGetProperty("detail", out var detail) && detail.ValueKind == JsonValueKind.String)
                {
                    return detail.GetString();
                }

                foreach (var property in root.EnumerateObject())
                {
                    if (property.Value.ValueKind == JsonValueKind.Array && property.Value.GetArrayLength() > 0)
                    {
                        var first = property.Value[0];
                        if (first.ValueKind == JsonValueKind.String)
                        {
                            return first.GetString();
                        }
                    }
                    else if (property.Value.ValueKind == JsonValueKind.String && property.Name != "error_key")
                    {
                        return property.Value.GetString();
                    }
                }
            }
        }
        catch (JsonException)
        {
            // Ignore parse errors and fall back to generic message.
        }

        return null;
    }
}
