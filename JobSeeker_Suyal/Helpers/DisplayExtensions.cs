using JobSeeker_Suyal.Models.Entities;
using JobSeeker_Suyal.Models.Enums;

namespace JobSeeker_Suyal.Helpers;

/// <summary>Small presentation helpers kept out of views and controllers.</summary>
public static class DisplayExtensions
{
    public static string SalarySummary(this Job job)
    {
        if (!job.SalaryMin.HasValue && !job.SalaryMax.HasValue)
        {
            return "Salary negotiable";
        }

        if (job.SalaryMin.HasValue && job.SalaryMax.HasValue)
        {
            return $"Rs {job.SalaryMin.Value:N0} – {job.SalaryMax.Value:N0}";
        }

        return job.SalaryMin.HasValue
            ? $"From Rs {job.SalaryMin.Value:N0}"
            : $"Up to Rs {job.SalaryMax!.Value:N0}";
    }

    public static string JobTypeLabel(this JobType jobType) => jobType switch
    {
        JobType.FullTime => "Full time",
        JobType.PartTime => "Part time",
        JobType.Contract => "Contract",
        JobType.Internship => "Internship",
        JobType.Remote => "Remote",
        JobType.Temporary => "Temporary",
        _ => jobType.ToString()
    };

    public static string DeadlineLabel(this Job job)
    {
        if (job.IsExpired)
        {
            return "Closed";
        }

        var days = (job.Deadline.Date - DateTime.UtcNow.Date).Days;
        return days switch
        {
            0 => "Closes today",
            1 => "Closes tomorrow",
            <= 7 => $"Closes in {days} days",
            _ => $"Closes {job.Deadline:dd MMM}"
        };
    }

    public static string Initials(this string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "?";
        }

        var words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 1)
        {
            return words[0].Length <= 2
                ? words[0].ToUpperInvariant()
                : words[0][..2].ToUpperInvariant();
        }

        return string.Concat(words.Take(2).Select(w => char.ToUpperInvariant(w[0])));
    }

    /// <summary>Stable 1-6 tone used for generated company avatars.</summary>
    public static int AvatarTone(this string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return 1;
        }

        var sum = key.Sum(c => c);
        return (sum % 6) + 1;
    }

    public static string TimeAgo(this DateTime utc)
    {
        var span = DateTime.UtcNow - utc;
        if (span.TotalMinutes < 1) return "Just now";
        if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} min ago";
        if (span.TotalHours < 24) return $"{(int)span.TotalHours} hr ago";
        if (span.TotalDays < 7) return $"{(int)span.TotalDays} days ago";
        return utc.ToLocalTime().ToString("dd MMM yyyy");
    }

    public static string Truncate(this string? text, int length)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        return text.Length <= length ? text : text[..Math.Max(0, length - 1)].TrimEnd() + "…";
    }
}
