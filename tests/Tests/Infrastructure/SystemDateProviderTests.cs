using ContractManagement.Infrastructure.Services;

namespace Tests.Infrastructure;

public class SystemDateProviderTests
{
    [Fact]
    public void Today_UsesCopenhagenWinterOffset()
    {
        var provider = new SystemDateProvider(
            "Europe/Copenhagen",
            () => new DateTimeOffset(2026, 12, 31, 23, 30, 0, TimeSpan.Zero));

        Assert.Equal(new DateOnly(2027, 1, 1), provider.Today);
    }

    [Fact]
    public void Today_UsesCopenhagenSummerOffset()
    {
        var provider = new SystemDateProvider(
            "Europe/Copenhagen",
            () => new DateTimeOffset(2026, 7, 1, 21, 30, 0, TimeSpan.Zero));

        Assert.Equal(new DateOnly(2026, 7, 1), provider.Today);
    }

    [Fact]
    public void Constructor_InvalidTimeZone_Throws()
    {
        Assert.Throws<InvalidOperationException>(() =>
            new SystemDateProvider("Not/A_TimeZone"));
    }
    [Fact]
    public void Today_UsesCurrentTimeOnEachAccess()
    {
        var currentTime = new DateTimeOffset(
            2026, 12, 31, 22, 30, 0, TimeSpan.Zero);

        var provider = new SystemDateProvider(
            "Europe/Copenhagen",
            () => currentTime);

        Assert.Equal(new DateOnly(2026, 12, 31), provider.Today);

        currentTime = new DateTimeOffset(
            2026, 12, 31, 23, 30, 0, TimeSpan.Zero);

        Assert.Equal(new DateOnly(2027, 1, 1), provider.Today);
    }
}
