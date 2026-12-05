namespace EmployeeManagement.Core.Exceptions;

public abstract class AppException : Exception
{
    protected AppException(string message, int statusCode, Exception? innerException = null)
        : base(message, innerException)
    {
        if (statusCode is < 400 or > 599)
        {
            throw new ArgumentOutOfRangeException(nameof(statusCode));
        }

        StatusCode = statusCode;
    }

    public int StatusCode { get; }
}
