namespace DocumentService.Core.Exceptions;

public abstract class ApiException(int statusCode, string code, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public string Code { get; } = code;
}

public sealed class InvalidRequestException(string code, string message)
    : ApiException(400, code, message);

public sealed class ForbiddenException(string message = "Forbidden")
    : ApiException(403, "FORBIDDEN", message);

public sealed class NotFoundException(string code, string message)
    : ApiException(404, code, message);