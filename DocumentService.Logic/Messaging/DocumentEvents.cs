using System.Text.Json;
using DocumentService.Core.Models;
using DocumentService.Logic.Options;

namespace DocumentService.Logic.Messaging;

public sealed record DocumentAddedData(
    string ClaimId,
    string DocumentId,
    string Name,
    string UploadedById,
    DateTimeOffset UploadedAt);

public static class DocumentEvents
{
    public static OutboxMessage CreateDocumentAdded(Document document, EventOptions events)
    {
        var eventId = Guid.NewGuid();
        var data = new DocumentAddedData(
            ClaimId: document.ClaimId,
            DocumentId: document.Id.ToString(),
            Name: document.FileName,
            UploadedById: document.UploadedById,
            UploadedAt: document.UploadedAt);

        var envelope = new CloudEvent<DocumentAddedData>(
            Specversion: "1.0",
            Id: eventId.ToString(),
            Source: events.Source,
            Type: events.DocumentAddedTopic,
            Subject: $"claims/{document.ClaimId}",
            Time: document.UploadedAt,
            Datacontenttype: "application/json",
            Data: data);

        return new OutboxMessage
        {
            Id = eventId,
            Topic = events.DocumentAddedTopic,
            Key = document.ClaimId, // Partition key = claimId for per-claim ordering in ClaimsService
            EventType = events.DocumentAddedTopic,
            PayloadJson = JsonSerializer.Serialize(envelope, JsonDefaults.Options),
            CreatedAt = document.UploadedAt
        };
    }
}