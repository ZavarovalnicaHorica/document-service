using DocumentService.Core.Auth;
using DocumentService.Core.Dtos;
using DocumentService.Core.Models;

namespace DocumentService.Logic.Services;

public interface IDocumentManager
{
    Task<DocumentMetadataDto> UploadDocumentAsync(
        string claimId,
        string fileName,
        string contentType,
        byte[] fileData,
        CurrentUser user,
        CancellationToken ct = default);

    Task<Document?> GetDocumentAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<DocumentMetadataDto>> GetClaimDocumentsAsync(string claimId, CancellationToken ct = default);
}