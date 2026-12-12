using JobSeeker_Suyal.Models.Entities;

namespace JobSeeker_Suyal.Models.Common;

public sealed record ApplicationResult(bool Success, string? Error, JobApplication? Application)
{
    public static ApplicationResult Failed(string error) => new(false, error, null);
    public static ApplicationResult Ok(JobApplication application) => new(true, null, application);
}
