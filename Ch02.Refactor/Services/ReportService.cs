using EduHub.Ch02.Patterns.Strategies;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

/// <summary>Tổng hợp số liệu thống kê câu lạc bộ (không lo phần định dạng xuất).</summary>
public class ReportService
{
    private readonly IClubRepository _clubs;
    private readonly IMemberRepository _members;
    private readonly IEventRepository _events;

    /// <summary>Khởi tạo ReportService với các repository chỉ đọc cần thiết.</summary>
    public ReportService(
        IClubRepository clubs,
        IMemberRepository members,
        IEventRepository events)
    {
        ArgumentNullException.ThrowIfNull(clubs);
        ArgumentNullException.ThrowIfNull(members);
        ArgumentNullException.ThrowIfNull(events);

        _clubs = clubs;
        _members = members;
        _events = events;
    }

    /// <summary>Thu thập số liệu thống kê hiện tại của toàn bộ câu lạc bộ.</summary>
    public IReadOnlyList<ClubStat> CollectStats()
    {
        var clubs = _clubs.GetAll();
        var stats = new List<ClubStat>(clubs.Count);

        foreach (var club in clubs)
        {
            var memberCount = _members.GetByClub(club.Id).Count;
            var events = _events.GetByClub(club.Id);
            var registered = events.Sum(e => e.RegisteredMemberIds.Count);
            var checkedIn = events.Sum(e => e.CheckedInMemberIds.Count);

            stats.Add(new ClubStat(club.Name, memberCount, events.Count, registered, checkedIn));
        }

        return stats.AsReadOnly();
    }

    /// <summary>Xuất báo cáo theo chiến lược định dạng do nơi gọi truyền vào (OCP / Strategy).</summary>
    public string Generate(IReportStrategy strategy)
    {
        ArgumentNullException.ThrowIfNull(strategy);
        return strategy.Render(CollectStats());
    }
}
