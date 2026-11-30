namespace DocumentService.Core.Models;

public sealed class Document
{
    public Guid Id { get; set; }
    public string ClaimId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public byte[] FileData { get; set; } = [];
    public string UploadedById { get; set; } = string.Empty;
    public DateTimeOffset UploadedAt { get; set; }
}