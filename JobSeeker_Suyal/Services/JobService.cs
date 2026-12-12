using JobSeeker_Suyal.Data.Repositories;
using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.ViewModels;
using JobSeeker_Suyal.Services.Payments;
using Microsoft.Extensions.Options;

namespace JobSeeker_Suyal.Services;

public class JobService : IJobService
{
    private readonly IJobRepository _jobRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IApplicationRepository _applicationRepository;
    private readonly IFileStorage _fileStorage;
    private readonly KhaltiOptions _khaltiOptions;

    public JobService(
        IJobRepository jobRepository,
        ICategoryRepository categoryRepository,
        IApplicationRepository applicationRepository,
        IFileStorage fileStorage,
        IOptions<KhaltiOptions> khaltiOptions)
    {
        _jobRepository = jobRepository;
        _categoryRepository = categoryRepository;
        _applicationRepository = applicationRepository;
        _fileStorage = fileStorage;
        _khaltiOptions = khaltiOptions.Value;
    }

    public Task<PaginatedList<Job>> SearchAsync(JobQuery query, int pageIndex, int pageSize = 10) =>
        _jobRepository.SearchAsync(query, pageIndex, pageSize);

    public Task<Job?> GetDetailsAsync(int id) => _jobRepository.GetByIdAsync(id, track: false);

    public async Task<Job?> GetOwnedJobAsync(int id, Company company)
    {
        var job = await _jobRepository.GetByIdAsync(id, track: false);
        return job is not null && company.CanManage(job) ? job : null;
    }

    public Task<IReadOnlyList<Job>> GetCompanyJobsAsync(string companyId) =>
        _jobRepository.GetByCompanyAsync(companyId);

    public Task<IReadOnlyList<Job>> GetFeaturedAsync(int count) =>
        _jobRepository.GetFeaturedAsync(count);

    public Task<IReadOnlyList<Job>> GetSimilarAsync(Job job, int count = 3) =>
        _jobRepository.GetSimilarAsync(job.Id, job.CategoryId, count);

    public Task<IReadOnlyList<Category>> GetCategoriesAsync() =>
        _categoryRepository.GetAllAsync();

    public Task<IReadOnlyList<CategoryStat>> GetCategoryStatsAsync() =>
        _categoryRepository.GetWithOpenJobCountsAsync();

    public Task<IReadOnlyList<string>> GetLocationsAsync() =>
        _jobRepository.GetLocationsAsync();

    public Task<int> CountOpenAsync() => _jobRepository.CountOpenAsync();

    public Task<int> CountByCompanyAsync(string companyId) => _jobRepository.CountByCompanyAsync(companyId);

    public async Task<bool> RequiresPaymentAsync(Company company)
    {
        var count = await _jobRepository.CountByCompanyAsync(company.Id);
        return count >= _khaltiOptions.FreeJobPosts;
    }

    public async Task<Job> CreateAsync(JobFormViewModel form, Company company)
    {
        if (!await _categoryRepository.ExistsAsync(form.CategoryId))
        {
            throw new ArgumentException("Choose a valid category.", nameof(form));
        }

        var job = new Job
        {
            Title = form.Title.Trim(),
            Description = form.Description.Trim(),
            Requirements = string.IsNullOrWhiteSpace(form.Requirements) ? null : form.Requirements.Trim(),
            Location = form.Location.Trim(),
            JobType = form.JobType,
            SalaryMin = form.SalaryMin,
            SalaryMax = form.SalaryMax,
            CategoryId = form.CategoryId,
            CompanyId = company.Id,
            Deadline = form.Deadline.Date,
            IsActive = form.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _jobRepository.AddAsync(job);
        return job;
    }

    /// <summary>
    /// Updates a vacancy only when the signed-in company owns it. The ownership check
    /// happens here, not in the controller, so every caller is protected (risk R3).
    /// </summary>
    public async Task<bool> UpdateAsync(int jobId, JobFormViewModel form, Company company)
    {
        var job = await _jobRepository.GetByIdAsync(jobId);
        if (job is null || !company.CanManage(job))
        {
            return false;
        }

        if (!await _categoryRepository.ExistsAsync(form.CategoryId))
        {
            throw new ArgumentException("Choose a valid category.", nameof(form));
        }

        job.UpdateDetails(
            form.Title.Trim(),
            form.Description.Trim(),
            string.IsNullOrWhiteSpace(form.Requirements) ? null : form.Requirements.Trim(),
            form.Location.Trim(),
            form.JobType,
            form.SalaryMin,
            form.SalaryMax,
            form.CategoryId,
            form.Deadline);

        job.IsActive = form.IsActive && !job.IsExpired;

        await _jobRepository.UpdateAsync(job);
        return true;
    }

    public async Task<bool> DeleteAsync(int jobId, Company company)
    {
        var job = await _jobRepository.GetByIdAsync(jobId);
        if (job is null || !company.CanManage(job))
        {
            return false;
        }

        await DeleteJobFilesAsync(job.Id);
        await _jobRepository.DeleteAsync(job);
        return true;
    }

    public async Task<bool> AdminDeleteAsync(int jobId)
    {
        var job = await _jobRepository.GetByIdAsync(jobId);
        if (job is null)
        {
            return false;
        }

        await DeleteJobFilesAsync(job.Id);
        await _jobRepository.DeleteAsync(job);
        return true;
    }

    public async Task<bool> SetActiveAsync(int jobId, bool isActive)
    {
        var job = await _jobRepository.GetByIdAsync(jobId);
        if (job is null)
        {
            return false;
        }

        job.IsActive = isActive;
        await _jobRepository.UpdateAsync(job);
        return true;
    }

    private async Task DeleteJobFilesAsync(int jobId)
    {
        // Applications are removed by the database cascade; remove their CV files too.
        var paths = await _applicationRepository.GetCvPathsByJobAsync(jobId);
        foreach (var path in paths)
        {
            _fileStorage.Delete(path);
        }
    }
}
