namespace DocumentService.Logic.Options;

public sealed class EventOptions
{
    public const string SectionName = "Events";
    public string Source { get; init; } = "/horica/document-service";
    public string DocumentAddedTopic { get; init; } = "document.added.v1";
}