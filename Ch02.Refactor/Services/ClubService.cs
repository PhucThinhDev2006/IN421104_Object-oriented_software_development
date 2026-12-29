using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

/// <summary>Điều phối các nghiệp vụ liên quan đến câu lạc bộ và thành viên.</summary>
public class ClubService
{
    private readonly IClubRepository _clubs;
    private readonly IMemberRepository _members;
    private readonly IAppLogger _logger;
    private readonly INotificationService _notifier;

    /// <summary>Khởi tạo ClubService với các phụ thuộc truyền qua constructor (DIP).</summary>
    public ClubService(
        IClubRepository clubs,
        IMemberRepository members,
        IAppLogger logger,
        INotificationService notifier)
    {
        ArgumentNullException.ThrowIfNull(clubs);
        ArgumentNullException.ThrowIfNull(members);
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(notifier);

        _clubs = clubs;
        _members = members;
        _logger = logger;
        _notifier = notifier;
    }

    /// <summary>Tạo mới CLB, lưu kho, ghi log và thông báo cho chủ nhiệm.</summary>
    public Club CreateClub(string name, string description, string presidentEmail)
    {
        var club = Club.Create(name, description);
        _clubs.Add(club);
        _logger.Info($"Club created: '{club.Name}'");
        _notifier.Send(presidentEmail, $"CLB '{club.Name}' đã được tạo thành công.");
        return club;
    }

    /// <summary>Thêm thành viên vào CLB nếu CLB tồn tại và còn chỗ trống.</summary>
    /// <exception cref="InvalidOperationException">Ném ra khi không tìm thấy CLB hoặc CLB đã đủ thành viên.</exception>
    public Member AddMember(Guid clubId, string memberName, string email)
    {
        var club = _clubs.GetById(clubId)
            ?? throw new InvalidOperationException("Club not found.");

        var currentMembers = _members.GetByClub(clubId);
        if (!club.HasRoom(currentMembers.Count))
        {
            throw new InvalidOperationException($"Club is full (max {Club.MaxMembers} members).");
        }

        var member = new Member
        {
            Id = Guid.NewGuid(),
            Name = memberName,
            Email = email,
            ClubId = clubId
        };

        _members.Add(member);
        _logger.Info($"Member '{member.Name}' joined '{club.Name}'");
        _notifier.Send(member.Email, $"Chào mừng {member.Name} gia nhập {club.Name}!");
        return member;
    }

    /// <summary>Lấy danh sách chỉ đọc tất cả câu lạc bộ.</summary>
    public IReadOnlyList<Club> GetAllClubs() => _clubs.GetAll();
}
