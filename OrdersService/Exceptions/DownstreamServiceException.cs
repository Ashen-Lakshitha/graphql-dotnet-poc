namespace OrdersService.Exceptions;

/// <summary>A service this one depends on is down, timed out or answered with an error.</summary>
public class DownstreamServiceException : AppException
{
    public DownstreamServiceException(string service, string problem, Exception? inner = null)
        : base($"{service} {problem}", StatusCodes.Status502BadGateway, "DOWNSTREAM_UNAVAILABLE", inner) { }
}
