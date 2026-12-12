using JobSeeker_Suyal.Models.Entities;

namespace JobSeeker_Suyal.Data.Repositories;

public interface IApplicationRepository
{
    Task<JobApplication?> GetByIdAsync(int id, bool track = true);
    Task<JobApplication?> GetByJobAndSeekerAsync(int jobId, string jobSeekerId);
    Task<IReadOnlyList<JobApplication>> GetBySeekerAsync(string jobSeekerId);
    Task<IReadOnlyList<JobApplication>> GetByCompanyAsync(string companyId);
    Task<IReadOnlyList<JobApplication>> GetByJobAsync(int jobId);
    Task<IReadOnlyList<JobApplication>> GetRecentByCompanyAsync(string companyId, int count);
    Task<IReadOnlyList<JobApplication>> GetRecentAsync(int count);
    Task<int> CountAsync();
    Task<int> CountBySeekerAsync(string jobSeekerId);
    Task<int> CountByCompanyAsync(string companyId);
    Task<int> CountByJobAsync(int jobId);
    Task AddAsync(JobApplication application);
    Task UpdateAsync(JobApplication application);
    Task<IReadOnlyList<string>> GetCvPathsByJobAsync(int jobId);
}
