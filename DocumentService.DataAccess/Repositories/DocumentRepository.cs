using DocumentService.Core.Dtos;
using DocumentService.Core.Models;
using DocumentService.DataAccess.Data;
using Microsoft.EntityFrameworkCore;

namespace DocumentService.DataAccess.Repositories;

public interface IDocumentRepository
{
    Task<Document?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<DocumentMetadataDto>> GetMetadataByClaimIdAsync(string claimId, CancellationToken ct = default);
    Task AddWithOutboxAsync(Document document, OutboxMessage outboxMessage, CancellationToken ct = default);
}

public sealed class PostgresDocumentRepository(DocumentDbContext context) : IDocumentRepository
{
    public async Task<Document?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await context.Documents
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id, ct);
    }

    public async Task<IReadOnlyList<DocumentMetadataDto>> GetMetadataByClaimIdAsync(string claimId, CancellationToken ct = default)
    {
        return await context.Documents
            .AsNoTracking()
            .Where(d => d.ClaimId == claimId)
            .OrderByDescending(d => d.UploadedAt)
            .Select(d => new DocumentMetadataDto(
                d.Id,
                d.ClaimId,
                d.FileName,
                d.ContentType,
                d.FileSize,
                d.UploadedById,
                d.UploadedAt))
            .ToListAsync(ct);
    }

    public async Task AddWithOutboxAsync(Document document, OutboxMessage outboxMessage, CancellationToken ct = default)
    {
        context.Documents.Add(document);
        context.OutboxMessages.Add(outboxMessage);
        await context.SaveChangesAsync(ct);
    }
}