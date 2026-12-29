using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>Cài đặt IEventRepository lưu trữ trong bộ nhớ.</summary>
public class InMemoryEventRepository : IEventRepository
{
    private readonly List<Event> _events = new();

    /// <inheritdoc />
    public void Add(Event ev)
    {
        ArgumentNullException.ThrowIfNull(ev);
        _events.Add(ev);
    }

    /// <inheritdoc />
    public Event? GetById(Guid id) => _events.FirstOrDefault(e => e.Id == id);

    /// <inheritdoc />
    public IReadOnlyList<Event> GetByClub(Guid clubId)
        => _events.Where(e => e.ClubId == clubId).ToList().AsReadOnly();
}
