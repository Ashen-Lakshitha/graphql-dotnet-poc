using UsersService.GraphQL;
using UsersService.Middleware;
using UsersService.Services;

namespace UsersService;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.WebHost.UseUrls("http://localhost:4001");

        builder.Services.AddControllers();                          // REST
        builder.Services.AddSingleton<IUserService, UserService>(); // in-memory data

        // exception handling: every REST error becomes an RFC 7807 ProblemDetails response
        builder.Services.AddProblemDetails(o => o.CustomizeProblemDetails = ctx =>
            ctx.ProblemDetails.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier);
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

        builder.Services.AddUsersGraphQL(builder.Configuration, builder.Environment); // GraphQL + limits

        var app = builder.Build();

        app.UseExceptionHandler();
        app.UseStatusCodePages();
        app.MapControllers(); // /users, /health
        app.MapGraphQL();     // /graphql

        app.Run();
    }
}
