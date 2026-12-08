namespace GraphQL_POC.Models;

/// <summary>REST aggregation result: a user with their orders, combined by the gateway.</summary>
public record UserWithOrders(int Id, string Name, string Email, List<Order> Orders);
