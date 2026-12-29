namespace EduHub.Ch02.Patterns;

public record ClubStat(string ClubName, int Members);

public interface IReportStrategy
{
    string Render(IReadOnlyList<ClubStat> stats);
}

public class ConsoleReportStrategy : IReportStrategy
{
    public string Render(IReadOnlyList<ClubStat> stats) =>
        string.Join(Environment.NewLine,
            stats.Select(s => $"Club: {s.ClubName} | Members: {s.Members}"));
}

public class CsvReportStrategy : IReportStrategy
{
    public string Render(IReadOnlyList<ClubStat> stats) =>
        string.Join(Environment.NewLine,
            stats.Select(s => $"\"{s.ClubName.Replace("\"", "\"\"")}\",{s.Members}")
                 .Prepend("Club,Members"));
}
