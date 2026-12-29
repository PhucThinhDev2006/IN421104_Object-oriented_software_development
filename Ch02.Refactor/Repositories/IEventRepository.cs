using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>Kho lưu trữ sự kiện.</summary>
public interface IEventRepository
{
    /// <summary>Thêm một sự kiện mới vào kho.</summary>
    void Add(Event ev);

    /// <summary>Tìm sự kiện theo mã định danh.</summary>
    Event? GetById(Guid id);

    /// <summary>Lấy danh sách chỉ đọc các sự kiện do một câu lạc bộ tổ chức.</summary>
    IReadOnlyList<Event> GetByClub(Guid clubId);
}
