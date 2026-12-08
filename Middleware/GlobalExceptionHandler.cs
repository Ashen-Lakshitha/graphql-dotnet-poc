using GraphQL_POC.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace GraphQL_POC.Middleware;

/// <summary>
/// Error handling for the gateway's REST endpoints (/api/*): every exception becomes a
/// ProblemDetails response with a stable code. GraphQL errors are handled separately by
/// GraphQLErrorFilter.
/// </summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IProblemDetailsService _problemDetails;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IProblemDetailsService problemDetails)
    {
        _logger = logger;
        _problemDetails = problemDetails;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, code, detail) = exception switch
        {
            NotFoundException e => (StatusCodes.Status404NotFound, "NOT_FOUND", e.Message),
            RequestRejectedException e => (StatusCodes.Status400BadRequest, e.Code, e.Message),
            DownstreamServiceException e => (StatusCodes.Status502BadGateway, "DOWNSTREAM_UNAVAILABLE", e.Message),
            _ => (StatusCodes.Status500InternalServerError, "INTERNAL_ERROR", "An unexpected error occurred.")
        };

        if (status >= 500)
            _logger.LogError(exception, "Request {Method} {Path} failed with {Code}", context.Request.Method, context.Request.Path, code);
        else
            _logger.LogWarning("Request {Method} {Path} rejected with {Code}: {Message}", context.Request.Method, context.Request.Path, code, exception.Message);

        context.Response.StatusCode = status;
        var problem = new ProblemDetails
        {
            Status = status,
            Title = Microsoft.AspNetCore.WebUtilities.ReasonPhrases.GetReasonPhrase(status),
            Detail = detail,
            Instance = context.Request.Path
        };
        problem.Extensions["code"] = code;

        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails = problem
        });
    }
}
