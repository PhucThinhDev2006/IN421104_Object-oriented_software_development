namespace EduHub.Ch01.Domain;

/// <summary>Các hình thức điểm danh (check-in) hợp lệ.</summary>
public static class CheckInMethod
{
    /// <summary>Ban tổ chức điểm danh thủ công.</summary>
    public const string Manual = "Manual";

    /// <summary>Sinh viên quét mã QR để điểm danh.</summary>
    public const string QrCode = "QrCode";
}

/// <summary>Ghi nhận sự hiện diện thực tế của một Registration (quan hệ 1–1).</summary>
public class CheckIn
{
    /// <summary>Mã định danh duy nhất của bản ghi check-in.</summary>
    public Guid Id { get; private set; }

    /// <summary>Khoá ngoại trỏ tới phiếu đăng ký đã được xác nhận.</summary>
    public Guid RegistrationId { get; private set; }

    /// <summary>Thời điểm thực hiện check-in (UTC).</summary>
    public DateTime CheckedInAt { get; private set; }

    /// <summary>Hình thức điểm danh (dùng hằng số CheckInMethod).</summary>
    public string Method { get; private set; }

    private CheckIn(Guid registrationId, string method)
    {
        Id = Guid.NewGuid();
        RegistrationId = registrationId;
        CheckedInAt = DateTime.UtcNow;
        Method = method;
    }

    /// <summary>Tạo bản ghi check-in cho phiếu đăng ký đã ở trạng thái Confirmed.</summary>
    /// <exception cref="ArgumentNullException">Ném ra khi phiếu đăng ký là null.</exception>
    /// <exception cref="InvalidOperationException">Ném ra khi phiếu đăng ký chưa ở trạng thái Confirmed.</exception>
    /// <exception cref="ArgumentException">Ném ra khi hình thức check-in không hợp lệ.</exception>
    public static CheckIn Create(Registration registration, string method = CheckInMethod.Manual)
    {
        ArgumentNullException.ThrowIfNull(registration);

        if (registration.Status != RegistrationStatus.Confirmed)
        {
            throw new InvalidOperationException(
                $"Chỉ phiếu Confirmed mới được check-in (hiện tại: {registration.Status}).");
        }

        if (method != CheckInMethod.Manual && method != CheckInMethod.QrCode)
        {
            throw new ArgumentException($"Hình thức check-in không hợp lệ: {method}.", nameof(method));
        }

        return new CheckIn(registration.Id, method);
    }

    /// <summary>Trả về chuỗi mô tả ngắn gọn để in báo cáo điểm danh.</summary>
    public string Summary()
        => $"Check-in [{Method}] lúc {CheckedInAt:dd/MM/yyyy HH:mm:ss} UTC (Phiếu: {RegistrationId.ToString("N")[..8]})";
}
