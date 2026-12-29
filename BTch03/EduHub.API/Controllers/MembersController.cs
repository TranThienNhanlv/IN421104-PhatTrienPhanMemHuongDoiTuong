using EduHub.Application.Members;
using EduHub.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Controllers;

/// <summary>Quản lý thành viên.</summary>
[ApiController]
[Route("api/members")]
public class MembersController(
    GetMembersQueryHandler getAll,
    GetMemberByIdQueryHandler getById,
    CreateMemberCommandHandler create,
    DeleteMemberCommandHandler delete) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Member>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await getAll.HandleAsync(new GetMembersQuery(), ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Member), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var member = await getById.HandleAsync(new GetMemberByIdQuery(id), ct);
        return member is null ? NotFound() : Ok(member);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Member), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateMemberRequest request, CancellationToken ct)
    {
        try
        {
            var command = new CreateMemberCommand(request.StudentId, request.Name, request.Email);
            var member = await create.HandleAsync(command, ct);
            return CreatedAtAction(nameof(GetById), new { id = member.Id }, member);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try
        {
            await delete.HandleAsync(new DeleteMemberCommand(id), ct);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}

public record CreateMemberRequest(string StudentId, string Name, string Email);
