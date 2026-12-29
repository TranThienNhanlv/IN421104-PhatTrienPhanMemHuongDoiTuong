using EduHub.Application.Registrations;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EduHub.Tests.Registrations;

public class RegisterForEventTests
{
    private readonly Mock<IEventRepository> _events = new();
    private readonly Mock<IRegistrationRepository> _registrations = new();
    private readonly Event _event = Event.Create("Workshop", Guid.NewGuid(), new DateTime(2027, 1, 15), 2);
    private readonly Guid _memberId = Guid.NewGuid();

    public RegisterForEventTests() =>
        _events.Setup(r => r.GetByIdAsync(_event.Id, It.IsAny<CancellationToken>())).ReturnsAsync(_event);

    private Task<Registration> Register(Guid eventId) =>
        new RegisterForEventCommandHandler(_events.Object, _registrations.Object)
            .HandleAsync(new RegisterForEventCommand(eventId, _memberId));

    private void VerifyNothingSaved() =>
        _registrations.Verify(r => r.AddAsync(It.IsAny<Registration>(), It.IsAny<CancellationToken>()), Times.Never);

    [Fact]
    public async Task Register_WhenEventNotFull_CreatesRegistration()
    {
        _registrations.Setup(r => r.CountByEventAsync(_event.Id, It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var reg = await Register(_event.Id);

        reg.EventId.Should().Be(_event.Id);
        reg.MemberId.Should().Be(_memberId);
        reg.Status.Should().Be("Confirmed");
        _registrations.Verify(r => r.AddAsync(reg, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Register_WhenEventFull_ThrowsException()
    {
        _registrations.Setup(r => r.CountByEventAsync(_event.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_event.Capacity);

        var act = () => Register(_event.Id);

        await act.Should().ThrowAsync<InvalidOperationException>();
        VerifyNothingSaved();
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsException()
    {
        _registrations.Setup(r => r.ExistsAsync(_event.Id, _memberId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var act = () => Register(_event.Id);

        await act.Should().ThrowAsync<InvalidOperationException>();
        VerifyNothingSaved();
    }

    [Fact]
    public async Task Register_WhenEventNotFound_ThrowsKeyNotFound()
    {
        var act = () => Register(Guid.NewGuid());

        await act.Should().ThrowAsync<KeyNotFoundException>();
        VerifyNothingSaved();
    }
}
