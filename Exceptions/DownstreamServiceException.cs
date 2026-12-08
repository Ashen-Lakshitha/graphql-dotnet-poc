namespace GraphQL_POC.Exceptions;

/// <summary>A backing service is down, timed out or answered with a server error.</summary>
public class DownstreamServiceException : Exception
{
    public DownstreamServiceException(string service, string problem, Exception? inner = null)
        : base($"{service} {problem}", inner) => Service = service;

    public string Service { get; }
}
