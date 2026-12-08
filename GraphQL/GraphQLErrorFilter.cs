using GraphQL_POC.Exceptions;
using HotChocolate;

namespace GraphQL_POC.GraphQL;

/// <summary>
/// Central error handling for the gateway's GraphQL API.
/// - Errors without an exception (syntax, validation, depth, cost) pass through unchanged.
/// - Known exceptions get a clear message and a stable "code" in extensions.
/// - Anything else is logged and replaced by a generic message, so internals do not leak.
/// </summary>
public class GraphQLErrorFilter : IErrorFilter
{
    private readonly ILogger<GraphQLErrorFilter> _logger;

    public GraphQLErrorFilter(ILogger<GraphQLErrorFilter> logger) => _logger = logger;

    public IError OnError(IError error)
    {
        switch (error.Exception)
        {
            case null:
                return error;

            case RequestRejectedException rejected:
                return error.WithMessage(rejected.Message).WithCode(rejected.Code).RemoveException();

            case DownstreamServiceException downstream:
                _logger.LogError(downstream, "Downstream failure at {Path}", error.Path);
                return error.WithMessage(downstream.Message)
                            .WithCode("DOWNSTREAM_UNAVAILABLE")
                            .SetExtension("service", downstream.Service)
                            .RemoveException();

            default:
                _logger.LogError(error.Exception, "Unhandled GraphQL error at {Path}", error.Path);
                return error.WithMessage("An unexpected error occurred.").WithCode("INTERNAL_ERROR");
        }
    }
}
