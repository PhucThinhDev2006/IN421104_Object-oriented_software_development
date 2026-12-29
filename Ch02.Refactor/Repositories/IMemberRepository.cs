using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>Kho lưu trữ thành viên câu lạc bộ.</summary>
public interface IMemberRepository
{
    /// <summary>Thêm một thành viên mới vào kho.</summary>
    void Add(Member member);

    /// <summary>Lấy danh sách chỉ đọc các thành viên thuộc một câu lạc bộ.</summary>
    IReadOnlyList<Member> GetByClub(Guid clubId);
}
