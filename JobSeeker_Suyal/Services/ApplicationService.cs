using JobSeeker_Suyal.Data.Repositories;
using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace JobSeeker_Suyal.Services;

public class ApplicationService : IApplicationService
{
    private readonly IApplicationRepository _applicationRepository;
    private readonly IJobRepository _jobRepository;
    private readonly IFileStorage _fileStorage;

    public ApplicationService(
        IApplicationRepository applicationRepository,
        IJobRepository jobRepository,
        IFileStorage fileStorage)
    {
        _applicationRepository = applicationRepository;
        _jobRepository = jobRepository;
        _fileStorage = fileStorage;
    }

    /// <summary>
    /// Applies to a vacancy. The job must be open, the seeker must not have applied
    /// before, and the CV must pass PDF validation. These checks are server-side.
    /// </summary>
    public async Task<ApplicationResult> ApplyAsync(
        int jobId,
        JobSeeker seeker,
        string? coverNote,
        IFormFile? cv)
    {
        var job = await _jobRepository.GetByIdAsync(jobId, track: false);
        if (job is null)
        {
            return ApplicationResult.Failed("This vacancy no longer exists.");
        }

        if (!job.IsOpen)
        {
            return ApplicationResult.Failed("This vacancy is closed and is no longer accepting applications.");
        }

        var existing = await _applicationRepository.GetByJobAndSeekerAsync(jobId, seeker.Id);
        if (existing is not null)
        {
            return ApplicationResult.Failed("You have already applied for this vacancy.");
        }

        StoredFile storedFile;
        try
        {
            storedFile = await _fileStorage.SavePdfAsync(cv!);
        }
        catch (FileValidationException exception)
        {
            return ApplicationResult.Failed(exception.Message);
        }

        var application = new JobApplication
        {
            JobId = jobId,
            JobSeekerId = seeker.Id,
            CoverNote = string.IsNullOrWhiteSpace(coverNote) ? null : coverNote.Trim(),
            CvFilePath = storedFile.RelativePath,
            CvOriginalName = storedFile.OriginalName,
            Status = ApplicationStatus.Pending,
            AppliedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        try
        {
            await _applicationRepository.AddAsync(application);
        }
        catch (DbUpdateException)
        {
            // The unique index (JobId, JobSeekerId) protects against a double submit race.
            _fileStorage.Delete(storedFile.RelativePath);
            return ApplicationResult.Failed("You have already applied for this vacancy.");
        }

        return ApplicationResult.Ok(application);
    }

    public async Task<bool> WithdrawAsync(int applicationId, JobSeeker seeker)
    {
        var application = await _applicationRepository.GetByIdAsync(applicationId);
        if (application is null || !seeker.Owns(application))
        {
            return false;
        }

        try
        {
            application.Withdraw();
        }
        catch (InvalidOperationException)
        {
            return false;
        }

        await _applicationRepository.UpdateAsync(application);
        return true;
    }

    /// <summary>
    /// Changes an application status only when the company owns the related job.
    /// </summary>
    public async Task<bool> UpdateStatusAsync(int applicationId, Company company, ApplicationStatus status)
    {
        if (!Enum.IsDefined(status) || status == ApplicationStatus.Withdrawn)
        {
            return false;
        }

        var application = await _applicationRepository.GetByIdAsync(applicationId);
        if (application is null || !company.CanManage(application.Job))
        {
            return false;
        }

        try
        {
            application.ChangeStatus(status);
        }
        catch (InvalidOperationException)
        {
            return false;
        }

        await _applicationRepository.UpdateAsync(application);
        return true;
    }

    public Task<JobApplication?> GetByIdAsync(int id) =>
        _applicationRepository.GetByIdAsync(id, track: false);

    public Task<JobApplication?> GetByJobAndSeekerAsync(int jobId, string jobSeekerId) =>
        _applicationRepository.GetByJobAndSeekerAsync(jobId, jobSeekerId);

    public Task<int> CountByJobAsync(int jobId) =>
        _applicationRepository.CountByJobAsync(jobId);

    public Task<IReadOnlyList<JobApplication>> GetSeekerApplicationsAsync(string jobSeekerId) =>
        _applicationRepository.GetBySeekerAsync(jobSeekerId);

    public Task<IReadOnlyList<JobApplication>> GetCompanyApplicationsAsync(string companyId) =>
        _applicationRepository.GetByCompanyAsync(companyId);

    public async Task<IReadOnlyList<JobApplication>?> GetJobApplicationsAsync(int jobId, Company company)
    {
        var job = await _jobRepository.GetByIdAsync(jobId, track: false);
        if (job is null || !company.CanManage(job))
        {
            return null;
        }

        return await _applicationRepository.GetByJobAsync(jobId);
    }
}
