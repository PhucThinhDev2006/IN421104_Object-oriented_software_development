using EduHub.Ch02.Services;

namespace EduHub.Ch02.Patterns.Strategies;

/// <summary>Chiến lược xuất báo cáo dạng văn bản dễ đọc trên Console.</summary>
public class ConsoleReportStrategy : IReportStrategy
{
    /// <inheritdoc />
    public string Name => "Console";

    /// <inheritdoc />
    public string Render(IReadOnlyList<ClubStat> stats)
    {
        ArgumentNullException.ThrowIfNull(stats);

        return string.Join(
            Environment.NewLine,
            stats.Select(s =>
                $"Club: {s.ClubName} | Members: {s.Members} | Events: {s.Events} | Registered: {s.Registered} | CheckedIn: {s.CheckedIn}"));
    }
}
