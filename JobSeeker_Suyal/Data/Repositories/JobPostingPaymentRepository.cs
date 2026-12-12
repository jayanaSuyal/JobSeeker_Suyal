using JobSeeker_Suyal.Data;
using JobSeeker_Suyal.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobSeeker_Suyal.Data.Repositories;

public interface IJobPostingPaymentRepository
{
    Task<JobPostingPayment?> GetByPidxAsync(string pidx, bool track = true);
    Task<JobPostingPayment?> GetLatestPendingForCompanyAsync(string companyId);
    Task AddAsync(JobPostingPayment payment);
    Task UpdateAsync(JobPostingPayment payment);
}

public class JobPostingPaymentRepository : IJobPostingPaymentRepository
{
    private readonly AppDbContext _context;

    public JobPostingPaymentRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<JobPostingPayment?> GetByPidxAsync(string pidx, bool track = true)
    {
        var query = _context.JobPostingPayments
            .Include(p => p.Company)
            .Include(p => p.CreatedJob)
            .AsQueryable();

        if (!track)
        {
            query = query.AsNoTracking();
        }

        return query.FirstOrDefaultAsync(p => p.Pidx == pidx);
    }

    public Task<JobPostingPayment?> GetLatestPendingForCompanyAsync(string companyId) =>
        _context.JobPostingPayments
            .Where(p => p.CompanyId == companyId && p.Status == JobPostingPaymentStatus.Pending)
            .OrderByDescending(p => p.CreatedAt)
            .FirstOrDefaultAsync();

    public async Task AddAsync(JobPostingPayment payment)
    {
        await _context.JobPostingPayments.AddAsync(payment);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(JobPostingPayment payment)
    {
        _context.JobPostingPayments.Update(payment);
        await _context.SaveChangesAsync();
    }
}
