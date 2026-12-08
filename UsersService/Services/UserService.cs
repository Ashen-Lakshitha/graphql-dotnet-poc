using UsersService.Models;

namespace UsersService.Services;

/// <summary>In-memory user data (no database for the POC).</summary>
public class UserService : IUserService
{
    private readonly List<User> _users =
    [
        new(1, "Ashen Perera", "ashen@example.com"),
        new(2, "Nimali Silva", "nimali@example.com"),
    ];

    public IReadOnlyList<User> GetAll() => _users;

    public User? GetById(int id) => _users.FirstOrDefault(u => u.Id == id);
}
