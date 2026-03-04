using PPID.Core.Models;

namespace PPID.Web.Helpers;

public static class FileUploadHelper
{
    private static readonly string[] AllowedExtensions = [".pdf", ".jpg", ".jpeg", ".png"];
    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10MB

    public static async Task<DokumenPermohonan?> SaveFileAsync(
        IFormFile file, string uploadPath, string jenisDokumen)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext)) return null;
        if (file.Length > MaxFileSizeBytes) return null;

        var namaFile = $"{Guid.NewGuid()}{ext}";
        var fullPath = Path.Combine(uploadPath, namaFile);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return new DokumenPermohonan
        {
            NamaFile = namaFile,
            NamaFileAsli = file.FileName,
            ContentType = file.ContentType,
            UkuranFile = file.Length,
            PathFile = Path.Combine("uploads/dokumen", namaFile),
            JenisDokumen = jenisDokumen
        };
    }

    public static string FormatFileSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
        return $"{bytes / (1024.0 * 1024):F1} MB";
    }
}
