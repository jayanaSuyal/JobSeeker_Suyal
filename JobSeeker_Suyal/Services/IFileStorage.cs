using JobSeeker_Suyal.Models.Common;

namespace JobSeeker_Suyal.Services;

public interface IFileStorage
{
    Task<StoredFile> SavePdfAsync(IFormFile file, CancellationToken cancellationToken = default);
    string GetPhysicalPath(string relativePath);
    bool Exists(string? relativePath);
    void Delete(string? relativePath);
}

public sealed record StoredFile(string RelativePath, string OriginalName);

public sealed class FileValidationException : Exception
{
    public FileValidationException(string message) : base(message)
    {
    }
}
