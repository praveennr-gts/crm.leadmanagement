namespace Gabriels.CRM.Shared.Exceptions;

public class CrmException : Exception
{
    public string? Context { get; }

    public CrmException(string message) : base(message) { }
    public CrmException(string message, Exception innerException) : base(message, innerException) { }
    public CrmException(string context, Exception innerException, string? additionalDetails = null)
        : base(additionalDetails ?? context, innerException)
    {
        Context = context;
    }
}

public class NotFoundException : CrmException
{
    public NotFoundException(string entityName, object id)
        : base($"{entityName} with id '{id}' was not found.") { }
}

public class ValidationException : CrmException
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(IDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors.AsReadOnly();
    }

    public ValidationException(string field, string error)
        : this(new Dictionary<string, string[]> { [field] = [error] }) { }
}

public class UnauthorizedException : CrmException
{
    public UnauthorizedException() : base("Unauthorized access.") { }
    public UnauthorizedException(string message) : base(message) { }
}

public class ConflictException : CrmException
{
    public ConflictException(string message) : base(message) { }
}
