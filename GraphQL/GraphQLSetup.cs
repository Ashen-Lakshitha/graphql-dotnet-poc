using GraphQL_POC.Options;

namespace GraphQL_POC.GraphQL;

public static class GraphQLSetup
{
    /// <summary>Registers the gateway's GraphQL server with error handling, depth, cost and timeout limits.</summary>
    public static IServiceCollection AddGatewayGraphQL(this IServiceCollection services,
        IConfiguration configuration, IHostEnvironment environment)
    {
        var limits = configuration.GetSection(GraphQLSecurityOptions.Section).Get<GraphQLSecurityOptions>()
                     ?? new GraphQLSecurityOptions();

        services
            .AddGraphQLServer()
            .AddQueryType<Query>()
            .AddMutationType<Mutation>()
            .AddTypeExtension<UserExtensions>()
            .AddTypeExtension<OrderExtensions>()
            .AddErrorFilter<GraphQLErrorFilter>()
            // depth: user { orders { user { orders { ... } } } } is rejected past the limit
            .AddMaxExecutionDepthRule(limits.MaxExecutionDepth, skipIntrospectionFields: true)
            // complexity: Hot Chocolate cost analysis rejects queries above these costs
            .ModifyCostOptions(o =>
            {
                o.MaxFieldCost = limits.MaxFieldCost;
                o.MaxTypeCost = limits.MaxTypeCost;
                o.EnforceCostLimits = true;
            })
            .ModifyRequestOptions(o =>
            {
                o.ExecutionTimeout = TimeSpan.FromSeconds(limits.ExecutionTimeoutSeconds);
                o.IncludeExceptionDetails = environment.IsDevelopment(); // stack traces only in Development
            });

        return services;
    }
}
