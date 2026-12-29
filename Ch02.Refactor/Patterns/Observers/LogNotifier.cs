using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Patterns.Observers;

/// <summary>Observer ghi log khi có sự kiện mới được tạo.</summary>
public class LogNotifier : IEventObserver
{
    private readonly IAppLogger _logger;

    /// <summary>Khởi tạo LogNotifier với logger được tiêm qua constructor.</summary>
    public LogNotifier(IAppLogger logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    /// <inheritdoc />
    public void OnEventCreated(Event ev, Club club)
        => _logger.Info($"Event created: '{ev.Title}' ({club.Name})");
}
