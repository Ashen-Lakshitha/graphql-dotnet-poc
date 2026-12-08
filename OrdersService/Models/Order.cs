namespace OrdersService.Models;

public record Order(int Id, int UserId, string Item, decimal Total);
