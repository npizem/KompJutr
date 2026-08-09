using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using KompJutr.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace KompJutr.Services.Images;

public sealed class ProductImageService
{
    private const string PublicDirectory = "/uploads/products";
    private readonly string _storageDirectory;
    private readonly UploadOptions _options;

    public ProductImageService(
        IWebHostEnvironment environment,
        IOptions<UploadOptions> options)
    {
        _options = options.Value;
        _storageDirectory = Path.Combine(
            environment.WebRootPath,
            "uploads",
            "products");
    }

    public async Task<string> SaveAsync(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        var extension = await GetValidatedExtensionAsync(file, cancellationToken);
        Directory.CreateDirectory(_storageDirectory);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(_storageDirectory, fileName);
        await using var stream = File.Create(fullPath);
        await file.CopyToAsync(stream, cancellationToken);
        return $"{PublicDirectory}/{fileName}";
    }

    public void Delete(string? imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath) ||
            !imagePath.StartsWith($"{PublicDirectory}/", StringComparison.Ordinal))
        {
            return;
        }

        var fileName = Path.GetFileName(imagePath);
        var fullPath = Path.Combine(_storageDirectory, fileName);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }

    private async Task<string> GetValidatedExtensionAsync(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file.Length is <= 0 || file.Length > _options.MaxImageSizeBytes)
        {
            throw new InvalidOperationException("Slika je prazna ali prevelika.");
        }

        var signature = new byte[12];
        await using var stream = file.OpenReadStream();
        var count = 0;
        while (count < signature.Length)
        {
            var bytesRead = await stream.ReadAsync(
                signature.AsMemory(count, signature.Length - count),
                cancellationToken);
            if (bytesRead == 0)
            {
                break;
            }
            count += bytesRead;
        }

        var detectedExtension = DetectExtension(signature, count);
        return detectedExtension ?? throw new InvalidOperationException(
            "Datoteka ni prepoznana kot veljavna slika JPG, PNG ali WebP.");
    }

    private static string? DetectExtension(byte[] signature, int count)
    {
        if (count >= 3 &&
            signature[0] == 0xFF && signature[1] == 0xD8 && signature[2] == 0xFF)
        {
            return ".jpg";
        }

        if (count >= 8 && signature.AsSpan(0, 8).SequenceEqual(
                new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }))
        {
            return ".png";
        }

        if (count >= 12 &&
            signature.AsSpan(0, 4).SequenceEqual("RIFF"u8) &&
            signature.AsSpan(8, 4).SequenceEqual("WEBP"u8))
        {
            return ".webp";
        }

        return null;
    }
}
