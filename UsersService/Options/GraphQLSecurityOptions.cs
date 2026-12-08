namespace UsersService.Options;

/// <summary>Limits that protect the GraphQL endpoint from expensive queries. Bound from appsettings "GraphQLSecurity".</summary>
public class GraphQLSecurityOptions
{
    public const string Section = "GraphQLSecurity";

    /// <summary>Deepest allowed nesting of fields, e.g. user { orders { user { ... } } }.</summary>
    public int MaxExecutionDepth { get; set; } = 5;

    /// <summary>Highest allowed computed field cost of one request (Hot Chocolate cost analysis).</summary>
    public double MaxFieldCost { get; set; } = 1000;

    /// <summary>Highest allowed computed type cost of one request.</summary>
    public double MaxTypeCost { get; set; } = 1000;

    /// <summary>Requests running longer than this are cancelled.</summary>
    public int ExecutionTimeoutSeconds { get; set; } = 10;
}
