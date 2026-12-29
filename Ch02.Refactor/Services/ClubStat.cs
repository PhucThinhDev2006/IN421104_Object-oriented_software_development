namespace EduHub.Ch02.Services;

/// <summary>Số liệu thống kê tóm tắt của một câu lạc bộ.</summary>
/// <param name="ClubName">Tên câu lạc bộ.</param>
/// <param name="Members">Tổng số thành viên.</param>
/// <param name="Events">Tổng số sự kiện đã tổ chức.</param>
/// <param name="Registered">Tổng số lượt đăng ký sự kiện.</param>
/// <param name="CheckedIn">Tổng số lượt check-in thực tế.</param>
public sealed record ClubStat(
    string ClubName,
    int Members,
    int Events,
    int Registered,
    int CheckedIn);
