using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Repositories;

/// <summary>Decorator bọc IClubRepository để ghi log mỗi lần truy cập mà không sửa repository gốc.</summary>
public class LoggingClubRepository : IClubRepository
{
    private readonly IClubRepository _inner;
    private readonly IAppLogger _logger;

    /// <summary>Khởi tạo decorator với repository bên trong và logger.</summary>
    public LoggingClubRepository(IClubRepository inner, IAppLogger logger)
    {
        ArgumentNullException.ThrowIfNull(inner);
        ArgumentNullException.ThrowIfNull(logger);

        _inner = inner;
        _logger = logger;
    }

    /// <inheritdoc />
    public void Add(Club club)
    {
        ArgumentNullException.ThrowIfNull(club);
        _logger.Info($"[repo] Add club '{club.Name}'");
        _inner.Add(club);
    }

    /// <inheritdoc />
    public IReadOnlyList<Club> GetAll()
    {
        _logger.Info("[repo] GetAll clubs");
        return _inner.GetAll();
    }

    /// <inheritdoc />
    public Club? GetById(Guid id)
    {
        _logger.Info($"[repo] GetById club {id}");
        return _inner.GetById(id);
    }
}
