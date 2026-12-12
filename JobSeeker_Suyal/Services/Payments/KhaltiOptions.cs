namespace JobSeeker_Suyal.Services.Payments;

public class KhaltiOptions
{
    public const string SectionName = "Khalti";

    public string SecretKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://dev.khalti.com/api/v2/";
    public string WebsiteUrl { get; set; } = "http://localhost:5208/";
    public int PostingFeePaisa { get; set; } = 1;
    public int FreeJobPosts { get; set; } = 3;
}
