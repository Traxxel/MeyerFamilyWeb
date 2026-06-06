namespace XXXYYYZZZ.Web.Services;

public sealed class ApiRequestException : Exception
{
    public ApiRequestException(string message, int statusCode, string errorCode = "", IReadOnlyCollection<string>? errors = null)
        : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
        Errors = errors ?? Array.Empty<string>();
    }

    public int StatusCode { get; }

    public string ErrorCode { get; }

    public IReadOnlyCollection<string> Errors { get; }
}
