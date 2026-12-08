namespace OrdersService.Exceptions;

public class NotFoundException : AppException
{
    public NotFoundException(string resource, object id)
        : base($"{resource} {id} was not found", StatusCodes.Status404NotFound, "NOT_FOUND") { }
}
