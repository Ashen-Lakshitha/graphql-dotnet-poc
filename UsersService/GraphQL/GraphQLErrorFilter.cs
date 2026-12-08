using HotChocolate;
using UsersService.Exceptions;

namespace UsersService.GraphQL;

/// <summary>
/// Shapes GraphQL errors: expected errors keep their message and code,
/// unexpected ones are logged and replaced by a generic message.
/// Errors without an exception (syntax, depth, cost) pass through unchanged.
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

            case AppException app:
                return error.WithMessage(app.Message).WithCode(app.ErrorCode).RemoveException();

            default:
                _logger.LogError(error.Exception, "Unhandled GraphQL error at {Path}", error.Path);
                return error.WithMessage("An unexpected error occurred.").WithCode("INTERNAL_ERROR");
        }
    }
}
