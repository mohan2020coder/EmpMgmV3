using EmployeeManagement.Core.Interfaces;

namespace EmployeeManagement.Infrastructure.Services;

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    private readonly TimeProvider _timeProvider;

    public SystemDateTimeProvider(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        _timeProvider = timeProvider;
    }

    public DateTime UtcNow => _timeProvider.GetUtcNow().UtcDateTime;

    public DateOnly UtcToday => DateOnly.FromDateTime(UtcNow);
}
