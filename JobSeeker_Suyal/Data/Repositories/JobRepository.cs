using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobSeeker_Suyal.Data.Repositories;

public class JobRepository : IJobRepository
{
    private readonly AppDbContext _context;

    public JobRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedList<Job>> SearchAsync(
        JobQuery query,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;
        var jobs = _context.Jobs
            .AsNoTracking()
            .Include(j => j.Company)
            .Include(j => j.Category)
            .AsQueryable();

        if (query.OnlyOpen)
        {
            jobs = jobs.Where(j => j.IsActive && j.Deadline >= today);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            jobs = jobs.Where(j =>
                j.Title.Contains(term) ||
                j.Description.Contains(term) ||
                j.Location.Contains(term) ||
                (j.Company != null && j.Company.CompanyName.Contains(term)));
        }

        if (query.CategoryId.HasValue)
        {
            jobs = jobs.Where(j => j.CategoryId == query.CategoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Location))
        {
            var location = query.Location.Trim();
            jobs = jobs.Where(j => j.Location == location);
        }

        if (query.JobType.HasValue)
        {
            jobs = jobs.Where(j => j.JobType == query.JobType.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.CompanyId))
        {
            jobs = jobs.Where(j => j.CompanyId == query.CompanyId);
        }

        jobs = jobs.OrderByDescending(j => j.CreatedAt).ThenByDescending(j => j.Id);

        return await PaginatedList<Job>.CreateAsync(jobs, pageIndex, pageSize, cancellationToken);
    }

    public Task<Job?> GetByIdAsync(int id, bool track = true)
    {
        var query = _context.Jobs
            .Include(j => j.Company)
            .Include(j => j.Category)
            .AsQueryable();

        if (!track)
        {
            query = query.AsNoTracking();
        }

        return query.FirstOrDefaultAsync(j => j.Id == id);
    }

    public async Task<IReadOnlyList<Job>> GetByCompanyAsync(string companyId)
    {
        return await _context.Jobs
            .AsNoTracking()
            .Include(j => j.Category)
            .Include(j => j.Applications)
            .Where(j => j.CompanyId == companyId)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Job>> GetFeaturedAsync(int count)
    {
        var today = DateTime.UtcNow.Date;
        return await _context.Jobs
            .AsNoTracking()
            .Include(j => j.Company)
            .Include(j => j.Category)
            .Where(j => j.IsActive && j.Deadline >= today)
            .OrderByDescending(j => j.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Job>> GetSimilarAsync(int jobId, int categoryId, int count)
    {
        var today = DateTime.UtcNow.Date;
        return await _context.Jobs
            .AsNoTracking()
            .Include(j => j.Company)
            .Include(j => j.Category)
            .Where(j => j.Id != jobId && j.IsActive && j.Deadline >= today)
            .OrderByDescending(j => j.CategoryId == categoryId)
            .ThenByDescending(j => j.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<string>> GetLocationsAsync()
    {
        var today = DateTime.UtcNow.Date;
        return await _context.Jobs
            .AsNoTracking()
            .Where(j => j.IsActive && j.Deadline >= today)
            .Select(j => j.Location)
            .Distinct()
            .OrderBy(location => location)
            .ToListAsync();
    }

    public Task<int> CountOpenAsync()
    {
        var today = DateTime.UtcNow.Date;
        return _context.Jobs.CountAsync(j => j.IsActive && j.Deadline >= today);
    }

    public Task<int> CountAllAsync() => _context.Jobs.CountAsync();

    public Task<int> CountByCompanyAsync(string companyId) =>
        _context.Jobs.CountAsync(j => j.CompanyId == companyId);

    public async Task AddAsync(Job job)
    {
        await _context.Jobs.AddAsync(job);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Job job)
    {
        _context.Jobs.Update(job);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Job job)
    {
        _context.Jobs.Remove(job);
        await _context.SaveChangesAsync();
    }
}
