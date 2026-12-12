using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FoodY.Models;

namespace FoodY.Services
{
    /// <summary>
    /// Thin wrapper around the Khalti e-Payment API. Keeping the HTTP calls here
    /// means controllers never deal with the secret key or JSON soup.
    /// </summary>
    public class KhaltiService
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<KhaltiService> _logger;

        public KhaltiService(HttpClient httpClient, IConfiguration configuration, ILogger<KhaltiService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        private string SecretKey =>
            _configuration["Khalti:SecretKey"]
            ?? throw new KhaltiException("Khalti:SecretKey is not configured.");

        private string BaseUrl =>
            (_configuration["Khalti:BaseUrl"] ?? "https://a.khalti.com/api/v2").TrimEnd('/');

        public async Task<KhaltiInitiateResult> InitiateAsync(
            KhaltiPaymentRequest request,
            CancellationToken cancellationToken = default)
        {
            var response = await PostAsync(
                $"{BaseUrl}/epayment/initiate/",
                JsonSerializer.Serialize(request, JsonOptions),
                cancellationToken);

            if ((int)response.Status < 200 || (int)response.Status >= 300)
            {
                _logger.LogError("Khalti initiation failed ({Status}): {Body}", (int)response.Status, response.Body);
                throw new KhaltiException(response.Body);
            }

            var result = JsonSerializer.Deserialize<KhaltiInitiateResult>(response.Body, JsonOptions);
            if (result is null || string.IsNullOrWhiteSpace(result.payment_url))
            {
                throw new KhaltiException("Khalti did not return a payment URL.");
            }

            return result;
        }

        public async Task<KhaltiLookupResult?> LookupAsync(
            string pidx,
            CancellationToken cancellationToken = default)
        {
            var response = await PostAsync(
                $"{BaseUrl}/epayment/lookup/",
                JsonSerializer.Serialize(new { pidx }, JsonOptions),
                cancellationToken);

            if ((int)response.Status < 200 || (int)response.Status >= 300)
            {
                _logger.LogWarning("Khalti lookup failed ({Status}): {Body}", (int)response.Status, response.Body);
                return null;
            }

            return JsonSerializer.Deserialize<KhaltiLookupResult>(response.Body, JsonOptions);
        }

        private async Task<(System.Net.HttpStatusCode Status, string Body)> PostAsync(
            string url,
            string json,
            CancellationToken cancellationToken)
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            message.Headers.Authorization = new AuthenticationHeaderValue("Key", SecretKey);

            using var response = await _httpClient.SendAsync(message, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            return (response.StatusCode, body);
        }
    }

    public class KhaltiInitiateResult
    {
        public string? pidx { get; set; }
        public string? payment_url { get; set; }
    }

    public class KhaltiLookupResult
    {
        public string? pidx { get; set; }
        public long total_amount { get; set; }
        public string? status { get; set; }
        public string? transaction_id { get; set; }
        public string? purchase_order_id { get; set; }
    }

    public class KhaltiException : Exception
    {
        public KhaltiException(string message) : base(message) { }
    }
}
