namespace GraphQL_POC.Exceptions;

/// <summary>A backing service rejected the request as invalid (HTTP 400). Carries its error code.</summary>
public class RequestRejectedException : Exception
{
    public RequestRejectedException(string code, string message) : base(message) => Code = code;

    public string Code { get; }
}
