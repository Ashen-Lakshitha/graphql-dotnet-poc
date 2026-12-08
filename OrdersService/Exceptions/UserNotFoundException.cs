namespace OrdersService.Exceptions;

/// <summary>The order refers to a user that UsersService does not know.</summary>
public class UserNotFoundException : AppException
{
    public UserNotFoundException(int userId)
        : base($"User {userId} does not exist", StatusCodes.Status400BadRequest, "USER_NOT_FOUND") { }
}
