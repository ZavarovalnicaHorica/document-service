// DocumentService.Logic/Services/DocumentManager.cs
using DocumentService.Core.Auth;
using DocumentService.Core.Dtos;
using DocumentService.Core.Exceptions;
using DocumentService.Core.Models;
using DocumentService.DataAccess.Repositories;
using DocumentService.Logic.Messaging;
using DocumentService.Logic.Options;
using Microsoft.Extensions.Options;

namespace DocumentService.Logic.Services;

public sealed class DocumentManager(
    IDocumentRepository repository,
    IOptions<DocumentOptions> documentOptions,
    IOptions<EventOptions> eventOptions,
    TimeProvider timeProvider) : IDocumentManager
{
    private readonly DocumentOptions _docOptions = documentOptions.Value;
    private readonly EventOptions _eventOptions = eventOptions.Value;

    public async Task<DocumentMetadataDto> UploadDocumentAsync(
        string claimId,
        string fileName,
        string contentType,
        byte[] fileData,
        CurrentUser user,
        CancellationToken ct = default)
    {
        var normalizedClaimId = claimId.Trim();
        if (string.IsNullOrWhiteSpace(normalizedClaimId))
            throw new InvalidRequestException("CLAIM_ID_REQUIRED", "claimId is required.");

        if (fileData.Length == 0)
            throw new InvalidRequestException("EMPTY_FILE", "Uploaded file cannot be empty.");

        if (fileData.Length > _docOptions.MaxFileSizeBytes)
            throw new InvalidRequestException("FILE_TOO_LARGE", $"File exceeds maximum size of {_docOptions.MaxFileSizeBytes} bytes.");

        var normalizedContentType = string.IsNullOrWhiteSpace(contentType)
            ? "application/octet-stream"
            : contentType.Trim().ToLowerInvariant();

        if (_docOptions.AllowedContentTypes.Length > 0 &&
            !_docOptions.AllowedContentTypes.Contains(normalizedContentType, StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidRequestException("UNSUPPORTED_MEDIA_TYPE", $"Content type '{normalizedContentType}' is not allowed.");
        }

        var safeFileName = Path.GetFileName(fileName);
        if (string.IsNullOrWhiteSpace(safeFileName))
            safeFileName = "document";

        var now = timeProvider.GetUtcNow();
        var document = new Document
        {
            Id = Guid.NewGuid(),
            ClaimId = normalizedClaimId,
            FileName = safeFileName,
            ContentType = normalizedContentType,
            FileSize = fileData.Length,
            FileData = fileData,
            UploadedById = user.Id,
            UploadedAt = now
        };

        var outbox = DocumentEvents.CreateDocumentAdded(document, _eventOptions);
        await repository.AddWithOutboxAsync(document, outbox, ct);

        return new DocumentMetadataDto(
            document.Id,
            document.ClaimId,
            document.FileName,
            document.ContentType,
            document.FileSize,
            document.UploadedById,
            document.UploadedAt);
    }

    public Task<Document?> GetDocumentAsync(Guid id, CancellationToken ct = default)
        => repository.GetByIdAsync(id, ct);

    public Task<IReadOnlyList<DocumentMetadataDto>> GetClaimDocumentsAsync(string claimId, CancellationToken ct = default)
    {
        var normalizedClaimId = claimId.Trim();
        if (string.IsNullOrWhiteSpace(normalizedClaimId))
            throw new InvalidRequestException("CLAIM_ID_REQUIRED", "claimId is required.");

        return repository.GetMetadataByClaimIdAsync(normalizedClaimId, ct);
    }
}