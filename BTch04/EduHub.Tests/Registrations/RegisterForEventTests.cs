using EduHub.Application.Common;
using EduHub.Application.Registrations;
using EduHub.Domain.Abstractions;
using EduHub.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EduHub.Tests.Registrations;

public class RegisterForEventTests
{
    private readonly Mock<IEventRepository> _events = new();
    private readonly Mock<IRegistrationRepository> _registrations = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Event _event = Event.Create("Workshop", Guid.NewGuid(), DateTime.UtcNow.AddDays(1), 2);
    private readonly Guid _memberId = Guid.NewGuid();

    public RegisterForEventTests()
    {
        // Mặc định: sự kiện và thành viên đều tồn tại
        _events.Setup(r => r.GetByIdAsync(_event.Id, It.IsAny<CancellationToken>())).ReturnsAsync(_event);
        _registrations.Setup(r => r.MemberExistsAsync(_memberId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
    }

    private Task Register(Guid eventId) =>
        new RegisterForEventCommandHandler(_events.Object, _registrations.Object, _uow.Object,
                NullLogger<RegisterForEventCommandHandler>.Instance)
            .HandleAsync(new RegisterForEventCommand(_memberId, eventId));

    [Fact]
    public async Task Register_Valid_AddsAndSavesOnce()
    {
        // Act
        await Register(_event.Id);

        // Assert
        _registrations.Verify(r => r.Add(It.IsAny<Registration>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Register_UnknownEvent_ThrowsNotFound()
    {
        // Act + Assert
        await Assert.ThrowsAsync<NotFoundException>(() => Register(Guid.NewGuid()));
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsConflict()
    {
        // Arrange
        _registrations.Setup(r => r.ExistsAsync(_memberId, _event.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act + Assert
        await Assert.ThrowsAsync<ConflictException>(() => Register(_event.Id));
        _registrations.Verify(r => r.Add(It.IsAny<Registration>()), Times.Never);
    }

    [Fact]
    public async Task Register_WhenFull_ThrowsBusinessRule()
    {
        // Arrange
        _registrations.Setup(r => r.CountActiveByEventIdAsync(_event.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);

        // Act + Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() => Register(_event.Id));
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
