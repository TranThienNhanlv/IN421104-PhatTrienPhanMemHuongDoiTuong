using EduHub.Application.Events;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EduHub.Tests.Events;

public class CreateEventCommandTests
{
    private readonly Mock<IEventRepository> _events = new();
    private readonly Mock<IClubRepository> _clubs = new();
    private readonly Club _club = Club.Create("CLB Tin học");
    private static readonly DateTime Start = new(2027, 1, 15, 8, 0, 0, DateTimeKind.Utc);

    public CreateEventCommandTests() =>
        _clubs.Setup(r => r.GetByIdAsync(_club.Id, It.IsAny<CancellationToken>())).ReturnsAsync(_club);

    private CreateEventCommandHandler Handler => new(_events.Object, _clubs.Object);

    [Fact]
    public async Task CreateEvent_WithValidData_ReturnsEvent()
    {
        var ev = await Handler.HandleAsync(new CreateEventCommand(_club.Id, "Workshop", 30, Start));

        ev.Name.Should().Be("Workshop");
        ev.ClubId.Should().Be(_club.Id);
        ev.Capacity.Should().Be(30);
        ev.StartTime.Should().Be(Start);
        _events.Verify(r => r.AddAsync(ev, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateEvent_WithNegativeCapacity_ThrowsException()
    {
        var act = () => Handler.HandleAsync(new CreateEventCommand(_club.Id, "Workshop", -1, Start));

        await act.Should().ThrowAsync<ArgumentException>();
        _events.Verify(r => r.AddAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateEvent_WhenClubNotFound_ThrowsKeyNotFound()
    {
        var act = () => Handler.HandleAsync(new CreateEventCommand(Guid.NewGuid(), "Workshop", 30, Start));

        await act.Should().ThrowAsync<KeyNotFoundException>();
        _events.Verify(r => r.AddAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
