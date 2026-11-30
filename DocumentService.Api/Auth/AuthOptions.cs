namespace DocumentService.Api.Auth;

public sealed class AuthOptions
{
    public const string SectionName = "Auth";
    public string Mode { get; init; } = "Jwt";
    public string? Authority { get; init; }
    public string? Issuer { get; init; }
    public string? Audience { get; init; }
    public bool RequireHttpsMetadata { get; init; } = false;
    public string DevUserId { get; init; } = "dev-user-1";
    public string[] DevUserRoles { get; init; } = ["CLIENT"];
}