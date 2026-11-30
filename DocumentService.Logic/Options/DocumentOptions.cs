
namespace DocumentService.Logic.Options;

public sealed class DocumentOptions
{
    public const string SectionName = "Documents";
    public long MaxFileSizeBytes { get; init; } = 10 * 1024 * 1024; // 10 MB
    public string[] AllowedContentTypes { get; init; } =
    [
        "application/pdf",
        "image/jpeg",
        "image/png",
        "text/plain"
    ];
}