using EduHub.Application.CheckIns;
using EduHub.Infrastructure.Auth;
using EduHub.Tests.Support;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace EduHub.Tests.CheckIns;

public class QrTokenServiceTests
{
    private readonly ManualClock _clock = new(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));

    private QrTokenService CreateService() => new(
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["QrSettings:Secret"] = "test-only-qr-secret-at-least-32-bytes"
            })
            .Build(),
        _clock);

    [Fact]
    public void Validate_FreshToken_IsValidAndReturnsEventId()
    {
        var eventId = Guid.NewGuid();
        var service = CreateService();

        var qr = service.Generate(eventId);
        var result = service.Validate(qr.Payload, out var actual);

        Assert.Equal(QrValidation.Valid, result);
        Assert.Equal(eventId, actual);
    }

    [Fact]
    public void Validate_After15Minutes_IsExpired()
    {
        var service = CreateService();
        var qr = service.Generate(Guid.NewGuid());

        _clock.Advance(TimeSpan.FromMinutes(15) + TimeSpan.FromSeconds(1));

        Assert.Equal(QrValidation.Expired, service.Validate(qr.Payload, out _));
    }

    [Fact]
    public void Validate_TamperedBody_IsInvalid()
    {
        var service = CreateService();
        var first = service.Generate(Guid.NewGuid()).Payload.Split('.');
        var second = service.Generate(Guid.NewGuid()).Payload.Split('.');

        var result = service.Validate($"{first[0]}.{second[1]}", out _);

        Assert.Equal(QrValidation.Invalid, result);
    }
}
