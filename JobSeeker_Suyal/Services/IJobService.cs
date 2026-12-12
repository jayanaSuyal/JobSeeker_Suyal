using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.ViewModels;

namespace JobSeeker_Suyal.Services;

/// <summary>Business rules for publishing and maintaining vacancies.</summary>
public interface IJobService
{
    Task<PaginatedList<Job>> SearchAsync(JobQuery query, int pageIndex, int pageSize = 10);
    Task<Job?> GetDetailsAsync(int id);
    Task<Job?> GetOwnedJobAsync(int id, Company company);
    Task<IReadOnlyList<Job>> GetCompanyJobsAsync(string companyId);
    Task<IReadOnlyList<Job>> GetFeaturedAsync(int count);
    Task<IReadOnlyList<Job>> GetSimilarAsync(Job job, int count = 3);
    Task<IReadOnlyList<Category>> GetCategoriesAsync();
    Task<IReadOnlyList<CategoryStat>> GetCategoryStatsAsync();
    Task<IReadOnlyList<string>> GetLocationsAsync();
    Task<int> CountOpenAsync();
    Task<int> CountByCompanyAsync(string companyId);
    Task<bool> RequiresPaymentAsync(Company company);
    Task<Job> CreateAsync(JobFormViewModel form, Company company);
    Task<bool> UpdateAsync(int jobId, JobFormViewModel form, Company company);
    Task<bool> DeleteAsync(int jobId, Company company);
    Task<bool> AdminDeleteAsync(int jobId);
    Task<bool> SetActiveAsync(int jobId, bool isActive);
}
