namespace DocumentService.Core.Auth;

public sealed record CurrentUser(string Id, bool IsCustomer, bool IsStaff);