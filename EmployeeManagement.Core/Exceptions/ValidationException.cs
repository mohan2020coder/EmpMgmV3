namespace EmployeeManagement.Core.Exceptions;

public sealed class ValidationException : AppException
{
    public ValidationException(
        string message,
        IReadOnlyDictionary<string, string[]> errors)
        : base(message, 400)
    {
        ArgumentNullException.ThrowIfNull(errors);
        Errors = errors;
    }

    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : this("One or more validation errors occurred.", errors)
    {
    }

    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
