namespace DocumentService.Core.Dtos;

public sealed record DocumentMetadataDto(
    Guid Id,
    string ClaimId,
    string FileName,
    string ContentType,
    long FileSize,
    string UploadedById,
    DateTimeOffset UploadedAt);