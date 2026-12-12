using JobSeeker_Suyal.Data.Repositories;
using JobSeeker_Suyal.Models.Common;
using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.Enums;
using JobSeeker_Suyal.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace JobSeeker_Suyal.Services;

public class DashboardService : IDashboardService
{
    private readonly IJobRepository _jobRepository;
    private readonly IApplicationRepository _applicationRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly UserManager<User> _userManager;

    public DashboardService(
        IJobRepository jobRepository,
        IApplicationRepository applicationRepository,
        ICategoryRepository categoryRepository,
        UserManager<User> userManager)
    {
        _jobRepository = jobRepository;
        _applicationRepository = applicationRepository;
        _categoryRepository = categoryRepository;
        _userManager = userManager;
    }

    public async Task<HomeViewModel> GetHomeAsync()
    {
        var stats = await GetPortalStatsAsync();
        return new HomeViewModel
        {
            FeaturedJobs = await _jobRepository.GetFeaturedAsync(6),
            Categories = await _categoryRepository.GetWithOpenJobCountsAsync(),
            Stats = stats
        };
    }

    public async Task<PortalStats> GetPortalStatsAsync()
    {
        var activeJobs = await _jobRepository.CountOpenAsync();
        var companies = await _userManager.Users.OfType<Company>().CountAsync();
        var seekers = await _userManager.Users.OfType<JobSeeker>().CountAsync();
        var applications = await _applicationRepository.CountAsync();

        return new PortalStats(activeJobs, companies, seekers, applications);
    }

    public async Task<CompanyDashboardViewModel> GetCompanyDashboardAsync(Company company)
    {
        var jobs = await _jobRepository.GetByCompanyAsync(company.Id);
        var applications = await _applicationRepository.GetByCompanyAsync(company.Id);

        return new CompanyDashboardViewModel
        {
            Company = company,
            TotalJobs = jobs.Count,
            ActiveJobs = jobs.Count(j => j.IsOpen),
            TotalApplications = applications.Count,
            PendingApplications = applications.Count(a => a.Status == ApplicationStatus.Pending),
            ShortlistedApplications = applications.Count(a => a.Status == ApplicationStatus.Shortlisted),
            AcceptedApplications = applications.Count(a => a.Status == ApplicationStatus.Accepted),
            Jobs = jobs.Select(JobSummaryViewModel.FromEntity).ToList(),
            RecentApplications = applications
                .OrderByDescending(a => a.AppliedAt)
                .Take(5)
                .Select(ApplicationSummaryViewModel.FromEntity)
                .ToList()
        };
    }

    public async Task<SeekerDashboardViewModel> GetSeekerDashboardAsync(JobSeeker jobSeeker)
    {
        var applications = await _applicationRepository.GetBySeekerAsync(jobSeeker.Id);
        var appliedJobIds = applications.Select(a => a.JobId).ToHashSet();
        var latestJobs = await _jobRepository.GetFeaturedAsync(20);
        var recommended = latestJobs
            .Where(j => !appliedJobIds.Contains(j.Id))
            .Take(3)
            .ToList();

        return new SeekerDashboardViewModel
        {
            JobSeeker = jobSeeker,
            TotalApplications = applications.Count,
            PendingApplications = applications.Count(a => a.Status == ApplicationStatus.Pending),
            ShortlistedApplications = applications.Count(a => a.Status == ApplicationStatus.Shortlisted),
            AcceptedApplications = applications.Count(a => a.Status == ApplicationStatus.Accepted),
            RejectedApplications = applications.Count(a => a.Status == ApplicationStatus.Rejected),
            Applications = applications.Select(ApplicationSummaryViewModel.FromEntity).ToList(),
            RecommendedJobs = recommended
        };
    }

    public async Task<AdminDashboardViewModel> GetAdminDashboardAsync()
    {
        var users = _userManager.Users;

        return new AdminDashboardViewModel
        {
            TotalUsers = await users.CountAsync(),
            Companies = await users.OfType<Company>().CountAsync(),
            JobSeekers = await users.OfType<JobSeeker>().CountAsync(),
            Administrators = await users.OfType<Admin>().CountAsync(),
            InactiveUsers = await users.CountAsync(u => !u.IsActive),
            TotalJobs = await _jobRepository.CountAllAsync(),
            OpenJobs = await _jobRepository.CountOpenAsync(),
            TotalApplications = await _applicationRepository.CountAsync(),
            RecentUsers = await users.AsNoTracking()
                .OrderByDescending(u => u.CreatedAt)
                .Take(6)
                .ToListAsync(),
            RecentJobs = (await _jobRepository.SearchAsync(
                new JobQuery { OnlyOpen = false },
                1,
                6)).ToList(),
            RecentApplications = (await _applicationRepository.GetRecentAsync(6))
                .Select(ApplicationSummaryViewModel.FromEntity)
                .ToList()
        };
    }
}
