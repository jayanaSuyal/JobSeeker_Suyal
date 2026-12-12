using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.Enums;

namespace JobSeeker_Suyal.Models.Common;

/// <summary>Filter values for the public job list and the admin job table.</summary>
public class JobQuery
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string? Location { get; set; }
    public JobType? JobType { get; set; }
    public string? CompanyId { get; set; }

    /// <summary>When true, only active jobs whose deadline has not passed are returned.</summary>
    public bool OnlyOpen { get; set; } = true;

    public bool HasFilters =>
        !string.IsNullOrWhiteSpace(Search) ||
        CategoryId.HasValue ||
        !string.IsNullOrWhiteSpace(Location) ||
        JobType.HasValue ||
        !string.IsNullOrWhiteSpace(CompanyId);
}

public sealed record CategoryStat(Category Category, int OpenJobCount);
