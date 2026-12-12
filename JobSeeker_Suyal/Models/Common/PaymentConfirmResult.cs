namespace JobSeeker_Suyal.Models.Common;

public sealed record PaymentConfirmResult(bool Success, string Message, int? JobId = null)
{
    public static PaymentConfirmResult Failed(string message) => new(false, message);
    public static PaymentConfirmResult Ok(string message, int jobId) => new(true, message, jobId);
}
