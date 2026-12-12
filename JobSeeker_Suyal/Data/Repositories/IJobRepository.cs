using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;

namespace JobSeeker_Suyal.Data.Repositories;

/// <summary>
/// Abstraction over job storage. Services depend on this interface, not on EF Core,
/// so the rules can be tested with a fake repository.
/// </summary>
public interface IJobRepository
{
    Task<PaginatedList<Job>> SearchAsync(JobQuery query, int pageIndex, int pageSize, CancellationToken cancellationToken = default);
    Task<Job?> GetByIdAsync(int id, bool track = true);
    Task<IReadOnlyList<Job>> GetByCompanyAsync(string companyId);
    Task<IReadOnlyList<Job>> GetFeaturedAsync(int count);
    Task<IReadOnlyList<Job>> GetSimilarAsync(int jobId, int categoryId, int count);
    Task<IReadOnlyList<string>> GetLocationsAsync();
    Task<int> CountOpenAsync();
    Task<int> CountAllAsync();
    Task<int> CountByCompanyAsync(string companyId);
    Task AddAsync(Job job);
    Task UpdateAsync(Job job);
    Task DeleteAsync(Job job);
}
