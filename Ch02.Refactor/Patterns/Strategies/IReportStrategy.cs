using EduHub.Ch02.Services;

namespace EduHub.Ch02.Patterns.Strategies;

/// <summary>Chiến lược xuất báo cáo câu lạc bộ theo các định dạng khác nhau.</summary>
public interface IReportStrategy
{
    /// <summary>Tên định dạng báo cáo.</summary>
    string Name { get; }

    /// <summary>Chuyển danh sách số liệu thống kê thành chuỗi báo cáo hoàn chỉnh.</summary>
    string Render(IReadOnlyList<ClubStat> stats);
}
