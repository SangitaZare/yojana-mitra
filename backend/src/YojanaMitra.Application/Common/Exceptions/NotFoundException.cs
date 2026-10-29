namespace YojanaMitra.Application.Common.Exceptions;

/// <summary>The requested item does not exist (or is not visible). The API turns this into 404.</summary>
public class NotFoundException(string entityName, object key) : Exception($"{entityName} {key} was not found.")
{
    public string EntityName { get; } = entityName;
}
