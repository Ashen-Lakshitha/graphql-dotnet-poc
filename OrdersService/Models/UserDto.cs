namespace OrdersService.Models;

/// <summary>The slice of a user that OrdersService needs from UsersService.</summary>
public record UserDto(int Id, string Name);
