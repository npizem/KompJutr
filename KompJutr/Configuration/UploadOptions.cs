namespace KompJutr.Configuration;

public sealed class UploadOptions
{
    public const string SectionName = "Uploads";

    public long MaxImageSizeBytes { get; set; } = 5 * 1024 * 1024;
}
