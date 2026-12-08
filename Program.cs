using GraphQL_POC.GraphQL;
using GraphQL_POC.Services;

namespace GraphQL_POC;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddProblemDetails(); // REST errors (e.g. /health) as ProblemDetails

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
        app.MapControllers(); // /health
        app.MapGraphQL();     // /graphql

        app.Run();
    }
}
