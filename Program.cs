using GraphQL_POC.GraphQL;
using GraphQL_POC.Middleware;
using GraphQL_POC.Services;

namespace GraphQL_POC;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers(); // REST: /api/users, /api/orders, /health

        // REST errors as ProblemDetails (GraphQL errors go through GraphQLErrorFilter instead)
        builder.Services.AddProblemDetails(o => o.CustomizeProblemDetails = ctx =>
            ctx.ProblemDetails.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier);
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

        // typed REST clients: Gateway -> UsersService / OrdersService, with a timeout
        var timeout = TimeSpan.FromSeconds(builder.Configuration.GetValue("Downstream:TimeoutSeconds", 5));
        builder.Services.AddHttpClient<IUsersApi, UsersApi>(c =>
        {
            c.BaseAddress = new Uri(builder.Configuration["Downstream:UsersUrl"] ?? "http://localhost:4001");
            c.Timeout = timeout;
        });
        builder.Services.AddHttpClient<IOrdersApi, OrdersApi>(c =>
        {
            c.BaseAddress = new Uri(builder.Configuration["Downstream:OrdersUrl"] ?? "http://localhost:4002");
            c.Timeout = timeout;
        });

        builder.Services.AddGatewayGraphQL(builder.Configuration, builder.Environment); // GraphQL + limits

        var app = builder.Build();

        app.UseExceptionHandler();
        app.UseStatusCodePages();
        app.MapControllers(); // REST: /api/users, /api/orders, /health
        app.MapGraphQL();     // /graphql

        app.Run();
    }
}
