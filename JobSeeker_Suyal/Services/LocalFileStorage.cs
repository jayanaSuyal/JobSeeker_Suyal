using JobSeeker_Suyal.Models.Common;

namespace JobSeeker_Suyal.Services;

/// <summary>
/// Stores applicant CVs outside wwwroot so that a CV can only be downloaded through
/// an authorised controller action. The interface is abstract so tests can use a fake.
/// </summary>
public class LocalFileStorage : IFileStorage
{
    public const long MaxFileBytes = 2 * 1024 * 1024;
    private const string FolderName = "cvs";

    private readonly string _appDataPath;

    public LocalFileStorage(IWebHostEnvironment environment)
    {
        _appDataPath = Path.Combine(environment.ContentRootPath, "App_Data");
    }

    public async Task<StoredFile> SavePdfAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            throw new FileValidationException("Choose a PDF file to upload.");
        }

        if (file.Length > MaxFileBytes)
        {
            throw new FileValidationException("Your CV must be 2 MB or smaller.");
        }

        var extension = Path.GetExtension(file.FileName);
        if (!string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            throw new FileValidationException("Only PDF files are accepted.");
        }

        if (!string.IsNullOrWhiteSpace(file.ContentType) &&
            !file.ContentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase) &&
            !file.ContentType.Equals("application/octet-stream", StringComparison.OrdinalIgnoreCase))
        {
            throw new FileValidationException("Only PDF files are accepted.");
        }

        // Check the file signature, not just the extension: an .exe renamed to .pdf fails here.
        await using (var checkStream = file.OpenReadStream())
        {
            var header = new byte[5];
            var read = await checkStream.ReadAsync(header.AsMemory(0, header.Length), cancellationToken);
            if (read != header.Length || System.Text.Encoding.ASCII.GetString(header) != "%PDF-")
            {
                throw new FileValidationException("That file is not a valid PDF.");
            }
        }

        var folder = Path.Combine(_appDataPath, FolderName);
        Directory.CreateDirectory(folder);

        var safeName = $"{Guid.NewGuid():N}.pdf";
        var physicalPath = Path.Combine(folder, safeName);

        await using var target = File.Create(physicalPath);
        await using var source = file.OpenReadStream();
        await source.CopyToAsync(target, cancellationToken);

        return new StoredFile($"{FolderName}/{safeName}", Path.GetFileName(file.FileName));
    }

    public string GetPhysicalPath(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            throw new FileNotFoundException("The file was not found.");
        }

        var basePath = Path.GetFullPath(_appDataPath);
        var fullPath = Path.GetFullPath(Path.Combine(basePath, relativePath));
        var prefix = basePath.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;

        if (!fullPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            throw new FileNotFoundException("The file was not found.");
        }

        return fullPath;
    }

    public bool Exists(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return false;
        }

        var physicalPath = GetPhysicalPath(relativePath);
        return File.Exists(physicalPath);
    }

    public void Delete(string? relativePath)
    {
        if (!Exists(relativePath))
        {
            return;
        }

        File.Delete(GetPhysicalPath(relativePath!));
    }
}
