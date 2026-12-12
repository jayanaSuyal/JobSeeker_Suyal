using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.Enums;

namespace JobSeeker_Suyal.Services;

/// <summary>Business rules for applying to jobs and processing applications.</summary>
public interface IApplicationService
{
    Task<ApplicationResult> ApplyAsync(int jobId, JobSeeker seeker, string? coverNote, IFormFile? cv);
    Task<bool> WithdrawAsync(int applicationId, JobSeeker seeker);
    Task<bool> UpdateStatusAsync(int applicationId, Company company, ApplicationStatus status);
    Task<JobApplication?> GetByIdAsync(int id);
    Task<JobApplication?> GetByJobAndSeekerAsync(int jobId, string jobSeekerId);
    Task<int> CountByJobAsync(int jobId);
    Task<IReadOnlyList<JobApplication>> GetSeekerApplicationsAsync(string jobSeekerId);
    Task<IReadOnlyList<JobApplication>> GetCompanyApplicationsAsync(string companyId);
    Task<IReadOnlyList<JobApplication>?> GetJobApplicationsAsync(int jobId, Company company);
}
