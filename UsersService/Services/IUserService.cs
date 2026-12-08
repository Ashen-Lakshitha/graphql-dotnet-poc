using UsersService.Models;

namespace UsersService.Services;

public interface IUserService
{
    IReadOnlyList<User> GetAll();
    User? GetById(int id);
}
