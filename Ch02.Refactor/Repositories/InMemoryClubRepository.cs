using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>Cài đặt IClubRepository lưu trữ trong bộ nhớ.</summary>
public class InMemoryClubRepository : IClubRepository
{
    private readonly List<Club> _clubs = new();

    /// <inheritdoc />
    public void Add(Club club)
    {
        ArgumentNullException.ThrowIfNull(club);
        _clubs.Add(club);
    }

    /// <inheritdoc />
    public IReadOnlyList<Club> GetAll() => _clubs.AsReadOnly();

    /// <inheritdoc />
    public Club? GetById(Guid id) => _clubs.FirstOrDefault(c => c.Id == id);
}
