using JobSeeker_Suyal.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobSeeker_Suyal.Data.Repositories;

public class ApplicationRepository : IApplicationRepository
{
    private readonly AppDbContext _context;

    public ApplicationRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<JobApplication?> GetByIdAsync(int id, bool track = true)
    {
        var query = _context.Applications
            .Include(a => a.Job)
                .ThenInclude(j => j.Company)
            .Include(a => a.JobSeeker)
            .AsQueryable();

        if (!track)
        {
            query = query.AsNoTracking();
        }

        return query.FirstOrDefaultAsync(a => a.Id == id);
    }

    public Task<JobApplication?> GetByJobAndSeekerAsync(int jobId, string jobSeekerId) =>
        _context.Applications
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.JobId == jobId && a.JobSeekerId == jobSeekerId);

    public async Task<IReadOnlyList<JobApplication>> GetBySeekerAsync(string jobSeekerId)
    {
        return await _context.Applications
            .AsNoTracking()
            .Include(a => a.Job)
                .ThenInclude(j => j.Company)
            .Include(a => a.Job)
                .ThenInclude(j => j.Category)
            .Where(a => a.JobSeekerId == jobSeekerId)
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<JobApplication>> GetByCompanyAsync(string companyId)
    {
        return await _context.Applications
            .AsNoTracking()
            .Include(a => a.Job)
                .ThenInclude(j => j.Category)
            .Include(a => a.JobSeeker)
            .Where(a => a.Job.CompanyId == companyId)
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<JobApplication>> GetByJobAsync(int jobId)
    {
        return await _context.Applications
            .AsNoTracking()
            .Include(a => a.Job)
            .Include(a => a.JobSeeker)
            .Where(a => a.JobId == jobId)
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<JobApplication>> GetRecentByCompanyAsync(string companyId, int count)
    {
        return await _context.Applications
            .AsNoTracking()
            .Include(a => a.Job)
            .Include(a => a.JobSeeker)
            .Where(a => a.Job.CompanyId == companyId)
            .OrderByDescending(a => a.AppliedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<JobApplication>> GetRecentAsync(int count)
    {
        return await _context.Applications
            .AsNoTracking()
            .Include(a => a.Job)
                .ThenInclude(j => j.Company)
            .Include(a => a.JobSeeker)
            .OrderByDescending(a => a.AppliedAt)
            .Take(count)
            .ToListAsync();
    }

    public Task<int> CountAsync() => _context.Applications.CountAsync();

    public Task<int> CountBySeekerAsync(string jobSeekerId) =>
        _context.Applications.CountAsync(a => a.JobSeekerId == jobSeekerId);

    public Task<int> CountByCompanyAsync(string companyId) =>
        _context.Applications.CountAsync(a => a.Job.CompanyId == companyId);

    public Task<int> CountByJobAsync(int jobId) =>
        _context.Applications.CountAsync(a => a.JobId == jobId);

    public async Task AddAsync(JobApplication application)
    {
        await _context.Applications.AddAsync(application);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(JobApplication application)
    {
        _context.Applications.Update(application);
        await _context.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<string>> GetCvPathsByJobAsync(int jobId)
    {
        return await _context.Applications
            .AsNoTracking()
            .Where(a => a.JobId == jobId && a.CvFilePath != null)
            .Select(a => a.CvFilePath!)
            .ToListAsync();
    }
}
