using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.ViewModels;

namespace JobSeeker_Suyal.Services;

/// <summary>Builds the read models used by the public landing page and the three dashboards.</summary>
public interface IDashboardService
{
    Task<HomeViewModel> GetHomeAsync();
    Task<PortalStats> GetPortalStatsAsync();
    Task<CompanyDashboardViewModel> GetCompanyDashboardAsync(Company company);
    Task<SeekerDashboardViewModel> GetSeekerDashboardAsync(JobSeeker jobSeeker);
    Task<AdminDashboardViewModel> GetAdminDashboardAsync();
}
