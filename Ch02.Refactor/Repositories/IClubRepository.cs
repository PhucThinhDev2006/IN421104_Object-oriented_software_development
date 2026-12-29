using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>Kho lưu trữ câu lạc bộ.</summary>
public interface IClubRepository
{
    /// <summary>Thêm một câu lạc bộ mới vào kho.</summary>
    void Add(Club club);

    /// <summary>Lấy danh sách chỉ đọc tất cả câu lạc bộ.</summary>
    IReadOnlyList<Club> GetAll();

    /// <summary>Tìm câu lạc bộ theo mã định danh.</summary>
    Club? GetById(Guid id);
}
