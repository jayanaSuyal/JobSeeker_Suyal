using JobSeeker_Suyal.Data;
using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.Enums;
using JobSeeker_Suyal.Services;
using JobSeeker_Suyal.Services.Payments;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace JobSeeker_Suyal.Tests;

/// <summary>
/// Shared helpers for the unit tests. Tests use EF Core InMemory and a fake file
/// storage so they never touch SQL Server or the real App_Data folder.
/// </summary>
internal static class TestData
{
    public static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;

        return new AppDbContext(options);
    }

    public static Category CreateCategory(int id = 1, string name = "Information Technology")
        => new()
        {
            Id = id,
            Name = name,
            Slug = name.ToLowerInvariant().Replace(' ', '-'),
            IconKey = "code"
        };

    public static Company CreateCompany(string id, string name = "Company A", string location = "Kathmandu")
        => new()
        {
            Id = id,
            UserName = $"{id}@test.com",
            NormalizedUserName = $"{id}@TEST.COM",
            Email = $"{id}@test.com",
            NormalizedEmail = $"{id}@TEST.COM",
            FullName = "Hiring Manager",
            CompanyName = name,
            Location = location,
            IsActive = true,
            CreatedAt = DateTime.UtcNow.AddMonths(-3)
        };

    public static JobSeeker CreateSeeker(string id, string name = "Aarav Sharma")
        => new()
        {
            Id = id,
            UserName = $"{id}@test.com",
            NormalizedUserName = $"{id}@TEST.COM",
            Email = $"{id}@test.com",
            NormalizedEmail = $"{id}@TEST.COM",
            FullName = name,
            Headline = "Backend developer",
            Skills = "C#, SQL Server",
            IsActive = true,
            CreatedAt = DateTime.UtcNow.AddMonths(-1)
        };

    public static Job CreateJob(
        int id,
        string companyId,
        int categoryId = 1,
        string title = "Software Engineer",
        bool isActive = true,
        int deadlineInDays = 30)
        => new()
        {
            Id = id,
            Title = title,
            Description = "Build and maintain reliable line-of-business applications for our customers.",
            Requirements = "- C#\n- SQL Server\n- Clear communication",
            Location = "Kathmandu",
            JobType = JobType.FullTime,
            SalaryMin = 80_000,
            SalaryMax = 120_000,
            CategoryId = categoryId,
            CompanyId = companyId,
            Deadline = DateTime.UtcNow.Date.AddDays(deadlineInDays),
            IsActive = isActive,
            CreatedAt = DateTime.UtcNow.AddMinutes(-id),
            UpdatedAt = DateTime.UtcNow.AddMinutes(-id)
        };

    public static JobService CreateJobService(AppDbContext context, IFileStorage? storage = null)
        => new(
            new JobSeeker_Suyal.Data.Repositories.JobRepository(context),
            new JobSeeker_Suyal.Data.Repositories.CategoryRepository(context),
            new JobSeeker_Suyal.Data.Repositories.ApplicationRepository(context),
            storage ?? new FakeFileStorage(),
            Options.Create(new KhaltiOptions { FreeJobPosts = 3, PostingFeePaisa = 1 }));

    public static ApplicationService CreateApplicationService(AppDbContext context, IFileStorage? storage = null)
        => new(
            new JobSeeker_Suyal.Data.Repositories.ApplicationRepository(context),
            new JobSeeker_Suyal.Data.Repositories.JobRepository(context),
            storage ?? new FakeFileStorage());

    public static IFormFile PdfFile(string name = "cv.pdf", int extraBytes = 64)
    {
        var header = "%PDF-1.7\n"u8.ToArray();
        var bytes = new byte[header.Length + extraBytes];
        header.CopyTo(bytes, 0);
        return new FormFile(new MemoryStream(bytes), 0, bytes.Length, "Cv", name)
        {
            Headers = new HeaderDictionary(),
            ContentType = "application/pdf"
        };
    }
}

internal sealed class FakeFileStorage : IFileStorage
{
    public List<string> SavedPaths { get; } = new();
    public List<string> DeletedPaths { get; } = new();

    public Task<StoredFile> SavePdfAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            throw new FileValidationException("Choose a PDF file to upload.");
        }

        var path = $"cvs/{Guid.NewGuid():N}.pdf";
        SavedPaths.Add(path);
        return Task.FromResult(new StoredFile(path, file.FileName));
    }

    public string GetPhysicalPath(string relativePath) => relativePath;

    public bool Exists(string? relativePath) => !string.IsNullOrWhiteSpace(relativePath);

    public void Delete(string? relativePath)
    {
        if (!string.IsNullOrWhiteSpace(relativePath))
        {
            DeletedPaths.Add(relativePath);
        }
    }
}
