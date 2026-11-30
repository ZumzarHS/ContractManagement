using Application.Interfaces;

namespace ContractManagement.Infrastructure.Services;

public sealed class SystemDateProvider : IDateProvider
{
    private readonly TimeZoneInfo _timeZone;
    private readonly Func<DateTimeOffset> _utcNow;

    public SystemDateProvider(string timeZoneId)
        : this(timeZoneId, () => DateTimeOffset.UtcNow)
    {
    }

    public SystemDateProvider(string timeZoneId, Func<DateTimeOffset> utcNow)
    {
        if (string.IsNullOrWhiteSpace(timeZoneId))
            throw new ArgumentException("Time zone id is required.", nameof(timeZoneId));

        ArgumentNullException.ThrowIfNull(utcNow);
        _utcNow = utcNow;

        try
        {
            _timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        catch (TimeZoneNotFoundException exception)
        {
            throw new InvalidOperationException(
                $"The configured time zone '{timeZoneId}' could not be found on this system.",
                exception);
        }
        catch (InvalidTimeZoneException exception)
        {
            throw new InvalidOperationException(
                $"The configured time zone '{timeZoneId}' is invalid.",
                exception);
        }
    }

    public DateOnly Today => DateOnly.FromDateTime(
        TimeZoneInfo.ConvertTime(_utcNow(), _timeZone).DateTime);
}
