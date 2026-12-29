using EduHub.Ch02.Logging;
using EduHub.Ch02.Patterns;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

public interface IReportService
{
    string Generate(IReportStrategy strategy);
}

/// <summary>Gom số liệu; việc định dạng giao cho strategy.</summary>
public class ReportService(IClubReader clubs, IMemberReader members, IAppLogger logger) : IReportService
{
    public string Generate(IReportStrategy strategy)
    {
        var stats = clubs.GetAll()
            .Select(c => new ClubStat(c.Name, members.GetByClub(c.Id).Count))
            .ToList();

        logger.Info($"Report generated for {stats.Count} club(s)");
        return strategy.Render(stats);
    }
}
