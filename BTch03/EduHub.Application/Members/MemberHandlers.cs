using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Members;

public record GetMembersQuery;
public record GetMemberByIdQuery(Guid Id);
public record CreateMemberCommand(string StudentId, string Name, string Email);
public record DeleteMemberCommand(Guid Id);

public class GetMembersQueryHandler(IMemberRepository repository)
{
    public Task<IEnumerable<Member>> HandleAsync(GetMembersQuery query, CancellationToken ct = default)
        => repository.GetAllAsync(ct);
}

public class GetMemberByIdQueryHandler(IMemberRepository repository)
{
    public Task<Member?> HandleAsync(GetMemberByIdQuery query, CancellationToken ct = default)
        => repository.GetByIdAsync(query.Id, ct);
}

public class CreateMemberCommandHandler(IMemberRepository repository)
{
    public async Task<Member> HandleAsync(CreateMemberCommand command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.StudentId)
            || string.IsNullOrWhiteSpace(command.Name)
            || string.IsNullOrWhiteSpace(command.Email))
            throw new ArgumentException("Mã sinh viên, tên và email không được để trống.");

        var email = command.Email.Trim();
        if (await repository.GetByEmailAsync(email, ct) is not null)
            throw new InvalidOperationException("Email đã được sử dụng.");

        var member = Member.Create(command.StudentId.Trim(), command.Name.Trim(), email);
        await repository.AddAsync(member, ct);
        return member;
    }
}

public class DeleteMemberCommandHandler(IMemberRepository repository)
{
    public Task HandleAsync(DeleteMemberCommand command, CancellationToken ct = default)
        => repository.DeleteAsync(command.Id, ct);
}
