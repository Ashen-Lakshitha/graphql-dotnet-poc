namespace GraphQL_POC.Models;

public record Order(int Id, int UserId, string Item, decimal Total);
