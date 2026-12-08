namespace OrdersService.Exceptions;

/// <summary>Base for expected errors. The global handler turns these into ProblemDetails.</summary>
public abstract class AppException : Exception
{
    protected AppException(string message, int statusCode, string errorCode, Exception? inner = null)
        : base(message, inner)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
    }

    public int StatusCode { get; }
    public string ErrorCode { get; }
}
