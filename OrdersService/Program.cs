using OrdersService.Data;
using OrdersService.Middleware;
using OrdersService.Services;

namespace OrdersService;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.WebHost.UseUrls("http://localhost:4002");

        builder.Services.AddControllers();

        // exception handling: every error becomes an RFC 7807 ProblemDetails response
        builder.Services.AddProblemDetails(o => o.CustomizeProblemDetails = ctx =>
            ctx.ProblemDetails.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier);
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

        builder.Services.AddSingleton<IOrderStore, InMemoryOrderStore>(); // in-memory data

        // typed HttpClient: OrdersService -> UsersService, with a timeout so a slow
        // UsersService fails fast (mapped to 502) instead of hanging requests
        builder.Services.AddHttpClient<IUsersClient, UsersClient>(c =>
        {
            c.BaseAddress = new Uri(builder.Configuration["Downstream:UsersUrl"] ?? "http://localhost:4001");
            c.Timeout = TimeSpan.FromSeconds(builder.Configuration.GetValue("Downstream:TimeoutSeconds", 5));
        });
        builder.Services.AddScoped<IOrderService, OrderService>();

        var app = builder.Build();

        app.UseExceptionHandler();   // uses GlobalExceptionHandler
        app.UseStatusCodePages();    // ProblemDetails for empty 4xx responses too (e.g. 404 on unknown routes)
        app.MapControllers();

        app.Run();
    }
}
