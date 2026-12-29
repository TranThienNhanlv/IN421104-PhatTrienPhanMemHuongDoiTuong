using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Repositories;

/// <summary>Decorator: thêm ghi log cho IClubRepository mà không sửa lớp gốc.</summary>
public class LoggingClubRepository(IClubRepository inner, IAppLogger logger) : IClubRepository
{
    public void Add(Club club)
    {
        logger.Info($"[repo] Add club '{club.Name}'");
        inner.Add(club);
    }

    public IReadOnlyList<Club> GetAll()
    {
        logger.Info("[repo] GetAll clubs");
        return inner.GetAll();
    }

    public Club? GetById(Guid id)
    {
        logger.Info($"[repo] GetById {id}");
        return inner.GetById(id);
    }
}
