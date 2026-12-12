using JobSeeker_Suyal.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JobSeeker_Suyal.Data;

/// <summary>
/// Entity Framework Core context. All three account types share one Users table
/// using table-per-hierarchy inheritance, which keeps the schema small while
/// allowing the C# classes to have real inheritance.
/// </summary>
public class AppDbContext : IdentityDbContext<User>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<JobApplication> Applications => Set<JobApplication>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<JobPostingPayment> JobPostingPayments => Set<JobPostingPayment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Friendly table names for the ERD and for SQL Server Object Explorer.
        builder.Entity<User>().ToTable("Users");
        builder.Entity<IdentityRole>().ToTable("Roles");
        builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
        builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims");
        builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins");
        builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens");
        builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");

        builder.Entity<User>(entity =>
        {
            entity.Property(u => u.FullName).IsRequired().HasMaxLength(120);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasIndex(u => u.IsActive);
        });

        builder.Entity<JobSeeker>(entity =>
        {
            entity.Property(s => s.Headline).HasMaxLength(120);
            entity.Property(s => s.Skills).HasMaxLength(300);
            entity.Property(s => s.Bio).HasMaxLength(1000);
        });

        builder.Entity<Company>(entity =>
        {
            entity.Property(c => c.CompanyName).IsRequired().HasMaxLength(150);
            entity.Property(c => c.Location).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Website).HasMaxLength(200);
            entity.Property(c => c.Description).HasMaxLength(1000);
            entity.HasIndex(c => c.CompanyName);
        });

        builder.Entity<Admin>(entity =>
        {
            entity.Property(a => a.Department).HasMaxLength(80);
        });

        builder.Entity<Category>(entity =>
        {
            entity.Property(c => c.Name).IsRequired().HasMaxLength(80);
            entity.Property(c => c.Slug).IsRequired().HasMaxLength(90);
            entity.Property(c => c.Description).HasMaxLength(300);
            entity.Property(c => c.IconKey).HasMaxLength(40);
            entity.HasIndex(c => c.Name).IsUnique();
            entity.HasIndex(c => c.Slug).IsUnique();
        });

        builder.Entity<Job>(entity =>
        {
            entity.Property(j => j.Title).IsRequired().HasMaxLength(120);
            entity.Property(j => j.Description).IsRequired().HasMaxLength(5000);
            entity.Property(j => j.Requirements).HasMaxLength(3000);
            entity.Property(j => j.Location).IsRequired().HasMaxLength(100);
            entity.Property(j => j.JobType).HasConversion<string>().HasMaxLength(20);
            entity.Property(j => j.SalaryMin).HasPrecision(12, 2);
            entity.Property(j => j.SalaryMax).HasPrecision(12, 2);

            entity.HasOne(j => j.Company)
                .WithMany(c => c.Jobs)
                .HasForeignKey(j => j.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(j => j.Category)
                .WithMany(c => c.Jobs)
                .HasForeignKey(j => j.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(j => new { j.IsActive, j.Deadline });
            entity.HasIndex(j => j.CategoryId);
            entity.HasIndex(j => j.CompanyId);
            entity.HasIndex(j => j.Location);
        });

        builder.Entity<JobApplication>(entity =>
        {
            entity.Property(a => a.CoverNote).HasMaxLength(1000);
            entity.Property(a => a.CvFilePath).HasMaxLength(260);
            entity.Property(a => a.CvOriginalName).HasMaxLength(260);
            entity.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);

            entity.HasOne(a => a.Job)
                .WithMany(j => j.Applications)
                .HasForeignKey(a => a.JobId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(a => a.JobSeeker)
                .WithMany(s => s.Applications)
                .HasForeignKey(a => a.JobSeekerId)
                .OnDelete(DeleteBehavior.Restrict);

            // A seeker can apply for the same vacancy only once.
            entity.HasIndex(a => new { a.JobId, a.JobSeekerId }).IsUnique();
            entity.HasIndex(a => a.JobSeekerId);
            entity.HasIndex(a => a.Status);
        });

        builder.Entity<JobPostingPayment>(entity =>
        {
            entity.Property(p => p.Pidx).IsRequired().HasMaxLength(100);
            entity.Property(p => p.PurchaseOrderId).IsRequired().HasMaxLength(100);
            entity.Property(p => p.PurchaseOrderName).IsRequired().HasMaxLength(200);
            entity.Property(p => p.TransactionId).HasMaxLength(100);
            entity.Property(p => p.PendingJobJson).IsRequired();
            entity.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);

            entity.HasOne(p => p.Company)
                .WithMany()
                .HasForeignKey(p => p.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(p => p.CreatedJob)
                .WithMany()
                .HasForeignKey(p => p.CreatedJobId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(p => p.Pidx).IsUnique();
            entity.HasIndex(p => p.CompanyId);
            entity.HasIndex(p => p.Status);
        });
    }
}
