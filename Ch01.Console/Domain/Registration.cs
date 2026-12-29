namespace EduHub.Ch01.Domain;

/// <summary>Các trạng thái hợp lệ trong vòng đời của phiếu đăng ký sự kiện.</summary>
public static class RegistrationStatus
{
    /// <summary>Phiếu vừa tạo, đang chờ xác nhận.</summary>
    public const string Pending = "Pending";

    /// <summary>Phiếu đã được xác nhận, được phép check-in.</summary>
    public const string Confirmed = "Confirmed";

    /// <summary>Phiếu đã bị hủy (trạng thái cuối, không thể thay đổi tiếp).</summary>
    public const string Cancelled = "Cancelled";
}

/// <summary>Phiếu đăng ký của Member cho Event (bảng nối M:N).</summary>
public class Registration
{
    /// <summary>Mã định danh duy nhất của phiếu đăng ký.</summary>
    public Guid Id { get; private set; }

    /// <summary>Khoá ngoại trỏ tới thành viên đăng ký.</summary>
    public Guid MemberId { get; private set; }

    /// <summary>Khoá ngoại trỏ tới sự kiện được đăng ký.</summary>
    public Guid EventId { get; private set; }

    /// <summary>Thời điểm gửi đăng ký (UTC).</summary>
    public DateTime RegisteredAt { get; private set; }

    /// <summary>Trạng thái hiện tại của phiếu (dùng hằng số RegistrationStatus).</summary>
    public string Status { get; private set; }

    private Registration(Guid memberId, Guid eventId)
    {
        Id = Guid.NewGuid();
        MemberId = memberId;
        EventId = eventId;
        RegisteredAt = DateTime.UtcNow;
        Status = RegistrationStatus.Pending;
    }

    /// <summary>Tạo mới một phiếu đăng ký ở trạng thái Pending.</summary>
    public static Registration Create(Guid memberId, Guid eventId) => new(memberId, eventId);

    /// <summary>Xác nhận phiếu đăng ký (chỉ hợp lệ khi đang ở trạng thái Pending).</summary>
    /// <exception cref="InvalidOperationException">Ném ra khi phiếu không ở trạng thái Pending.</exception>
    public void Confirm()
    {
        if (Status != RegistrationStatus.Pending)
        {
            throw new InvalidOperationException($"Không thể xác nhận phiếu ở trạng thái {Status}.");
        }

        Status = RegistrationStatus.Confirmed;
    }

    /// <summary>Hủy phiếu đăng ký (hợp lệ khi đang ở Pending hoặc Confirmed).</summary>
    /// <exception cref="InvalidOperationException">Ném ra khi phiếu đã ở trạng thái Cancelled.</exception>
    public void Cancel()
    {
        if (Status == RegistrationStatus.Cancelled)
        {
            throw new InvalidOperationException("Phiếu đăng ký đã bị hủy trước đó.");
        }

        Status = RegistrationStatus.Cancelled;
    }
}
