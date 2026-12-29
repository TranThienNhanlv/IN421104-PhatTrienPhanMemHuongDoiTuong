using Dapper;
using EduHub.Application.Reports;
using EduHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Reports;

// Dapper: SQL tự viết, tham số hóa nên không bị SQL injection. Dùng chung kết nối của DbContext.
public class DapperEventReportQuery(EduHubDbContext db) : IEventReportQuery
{
    private const string Sql = """
        SELECT e."Name" AS "EventName",
               c."Name" AS "ClubName",
               e."Capacity" AS "Capacity",
               CAST(COUNT(r."Id") AS int) AS "Registered"
        FROM events e
        JOIN clubs c ON c."Id" = e."ClubId"
        LEFT JOIN registrations r ON r."EventId" = e."Id" AND r."Status" <> 'Cancelled'
        GROUP BY e."Id", e."Name", c."Name", e."Capacity"
        HAVING COUNT(r."Id") >= @minRegistered
        ORDER BY "Registered" DESC, e."Name"
        """;

    public async Task<IReadOnlyList<EventReportRow>> GetRegistrationSummaryAsync(
        int minRegistered, CancellationToken ct = default)
    {
        var connection = db.Database.GetDbConnection();
        var command = new CommandDefinition(Sql, new { minRegistered }, cancellationToken: ct);
        var rows = await connection.QueryAsync<EventReportRow>(command);
        return rows.ToList();
    }
}
