namespace GraphQL_POC.Exceptions;

/// <summary>A requested resource does not exist (REST endpoints return 404).</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string resource, object id) : base($"{resource} {id} was not found") { }
}
