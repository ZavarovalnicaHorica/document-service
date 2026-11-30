namespace DocumentService.Logic.Messaging;

public sealed record CloudEvent<T>(
    string Specversion,
    string Id,
    string Source,
    string Type,
    string Subject,
    DateTimeOffset Time,
    string Datacontenttype,
    T Data);