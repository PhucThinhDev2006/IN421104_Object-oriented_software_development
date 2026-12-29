using EduHub.Ch02.Services;

namespace EduHub.Ch02.Patterns.Strategies;

/// <summary>Chiến lược xuất báo cáo dạng CSV (bọc dấu nháy kép an toàn cho tên CLB).</summary>
public class CsvReportStrategy : IReportStrategy
{
    /// <inheritdoc />
    public string Name => "CSV";

    /// <inheritdoc />
    public string Render(IReadOnlyList<ClubStat> stats)
    {
        ArgumentNullException.ThrowIfNull(stats);

        var lines = new List<string> { "Club,Members,Events,Registered,CheckedIn" };
        lines.AddRange(stats.Select(s =>
            $"\"{s.ClubName.Replace("\"", "\"\"")}\",{s.Members},{s.Events},{s.Registered},{s.CheckedIn}"));

        return string.Join(Environment.NewLine, lines);
    }
}
