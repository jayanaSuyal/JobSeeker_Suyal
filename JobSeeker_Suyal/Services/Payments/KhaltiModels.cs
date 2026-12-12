using System.Text.Json.Serialization;

namespace JobSeeker_Suyal.Services.Payments;

public class KhaltiInitiateRequest
{
    [JsonPropertyName("return_url")]
    public string ReturnUrl { get; set; } = string.Empty;

    [JsonPropertyName("website_url")]
    public string WebsiteUrl { get; set; } = string.Empty;

    [JsonPropertyName("amount")]
    public int Amount { get; set; }

    [JsonPropertyName("purchase_order_id")]
    public string PurchaseOrderId { get; set; } = string.Empty;

    [JsonPropertyName("purchase_order_name")]
    public string PurchaseOrderName { get; set; } = string.Empty;
}

public class KhaltiInitiateResponse
{
    [JsonPropertyName("pidx")]
    public string Pidx { get; set; } = string.Empty;

    [JsonPropertyName("payment_url")]
    public string PaymentUrl { get; set; } = string.Empty;

    [JsonPropertyName("expires_at")]
    public string? ExpiresAt { get; set; }

    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; set; }
}

public class KhaltiLookupRequest
{
    [JsonPropertyName("pidx")]
    public string Pidx { get; set; } = string.Empty;
}

public class KhaltiLookupResponse
{
    [JsonPropertyName("pidx")]
    public string Pidx { get; set; } = string.Empty;

    [JsonPropertyName("total_amount")]
    public int TotalAmount { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("transaction_id")]
    public string? TransactionId { get; set; }

    [JsonPropertyName("fee")]
    public decimal Fee { get; set; }

    [JsonPropertyName("refunded")]
    public bool Refunded { get; set; }
}
