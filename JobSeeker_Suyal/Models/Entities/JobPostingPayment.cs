using System.ComponentModel.DataAnnotations;

namespace JobSeeker_Suyal.Models.Entities;

public enum JobPostingPaymentStatus
{
    Pending = 0,
    Completed = 1,
    Failed = 2,
    Canceled = 3,
    Expired = 4
}

/// <summary>
/// Tracks a Khalti payment used to unlock a job posting after the free quota is used.
/// </summary>
public class JobPostingPayment
{
    public int Id { get; set; }

    [Required]
    public string CompanyId { get; set; } = string.Empty;

    public Company? Company { get; set; }

    [Required]
    [StringLength(100)]
    public string Pidx { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string PurchaseOrderId { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string PurchaseOrderName { get; set; } = string.Empty;

    public int AmountPaisa { get; set; }

    public JobPostingPaymentStatus Status { get; set; } = JobPostingPaymentStatus.Pending;

    [StringLength(100)]
    public string? TransactionId { get; set; }

    /// <summary>Serialized JobFormViewModel data to create the job after payment is verified.</summary>
    [Required]
    public string PendingJobJson { get; set; } = string.Empty;

    public int? CreatedJobId { get; set; }

    public Job? CreatedJob { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? PaidAt { get; set; }
}
