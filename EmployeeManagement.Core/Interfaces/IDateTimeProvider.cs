namespace EmployeeManagement.Core.Interfaces;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }

    DateOnly UtcToday { get; }
}
