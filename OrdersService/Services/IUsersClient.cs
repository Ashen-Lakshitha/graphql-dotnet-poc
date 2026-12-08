using OrdersService.Models;

namespace OrdersService.Services;

/// <summary>Client for UsersService (service-to-service).</summary>
public interface IUsersClient
{
    Task<UserDto?> GetUserViaRestAsync(int id);
    Task<UserDto?> GetUserViaGraphQLAsync(int id);
}
