namespace OrdersService.Models;

public record OrderCreatedResponse(
    int Id, int UserId, string Item, decimal Total, string UserName, string ValidatedVia);
