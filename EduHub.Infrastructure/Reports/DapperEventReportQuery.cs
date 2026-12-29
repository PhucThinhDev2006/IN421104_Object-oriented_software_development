using Dapper;
using EduHub.Application.Reports;
using EduHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Reports;

/// <summary>Truy vấn báo cáo sự kiện bằng Dapper (SQL thuần tham số hóa, dùng chung kết nối DbContext).</summary>
public class DapperEventReportQuery(EduHubDbContext db) : IEventReportQuery
{
    private const string Sql = """
        SELECT e."Name" AS "EventName",
               c."Name" AS "ClubName",
               e."Capacity" AS "Capacity",
               COUNT(r."Id")::int AS "Registered"
        FROM events e
        JOIN clubs c ON c."Id" = e."ClubId"
        LEFT JOIN registrations r
               ON r."EventId" = e."Id"
              AND r."Status" <> 'Cancelled'
        GROUP BY e."Id", e."Name", c."Name", e."Capacity"
        HAVING COUNT(r."Id") >= @minRegistered
        ORDER BY "Registered" DESC, "EventName"
        """;

    /// <inheritdoc />
    public async Task<IReadOnlyList<EventReportRow>> GetRegistrationSummaryAsync(
        int minRegistered, CancellationToken ct = default)
    {
        var connection = db.Database.GetDbConnection();
        var rows = await connection.QueryAsync<EventReportRow>(
            new CommandDefinition(Sql, new { minRegistered }, cancellationToken: ct));

        return rows.AsList();
    }
}
