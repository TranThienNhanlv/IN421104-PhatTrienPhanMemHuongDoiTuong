using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

// ISP: tách phần đọc và phần ghi, nơi nào chỉ đọc thì chỉ phụ thuộc Reader.
public interface IClubReader
{
    IReadOnlyList<Club> GetAll();
    Club? GetById(Guid id);
}

public interface IClubRepository : IClubReader
{
    void Add(Club club);
}

public interface IMemberReader
{
    IReadOnlyList<Member> GetByClub(Guid clubId);
}

public interface IMemberRepository : IMemberReader
{
    void Add(Member member);
}

public interface IEventRepository
{
    void Add(Event ev);
    Event? GetById(Guid id);
}
