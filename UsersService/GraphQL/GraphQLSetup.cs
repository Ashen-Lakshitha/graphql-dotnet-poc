using UsersService.Options;

namespace UsersService.GraphQL;

public static class GraphQLSetup
{
    /// <summary>Registers the GraphQL server with error handling, depth, cost and timeout limits.</summary>
    public static IServiceCollection AddUsersGraphQL(this IServiceCollection services,
        IConfiguration configuration, IHostEnvironment environment)
    {
        var limits = configuration.GetSection(GraphQLSecurityOptions.Section).Get<GraphQLSecurityOptions>()
                     ?? new GraphQLSecurityOptions();

        services
            .AddGraphQLServer()
            .AddQueryType<Query>()
            .AddErrorFilter<GraphQLErrorFilter>()
            // depth: reject queries nested deeper than the limit (introspection is not counted)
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
