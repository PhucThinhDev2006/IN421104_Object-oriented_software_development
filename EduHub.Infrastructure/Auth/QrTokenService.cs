using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using EduHub.Application.CheckIns;
using Microsoft.Extensions.Configuration;

namespace EduHub.Infrastructure.Auth;

/// <summary>
/// Payload QR = base64url(json{eventId, issuedAt}) + "." + base64url(HMAC-SHA256).
/// Sống 15 phút. Ký bằng QrSettings:Secret (nếu không có thì dùng JwtSettings:Secret).
/// </summary>
public class QrTokenService(IConfiguration config, TimeProvider clock) : IQrTokenService
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(15);

    private sealed record Body(Guid EventId, long IssuedAt);

    public QrPayload Generate(Guid eventId)
    {
        var issued = clock.GetUtcNow();
        var json = JsonSerializer.SerializeToUtf8Bytes(new Body(eventId, issued.ToUnixTimeSeconds()));
        var body = Base64Url.EncodeToString(json);
        var signature = Base64Url.EncodeToString(Sign(body));

        return new QrPayload($"{body}.{signature}", issued.UtcDateTime.Add(Lifetime));
    }

    public QrValidation Validate(string payload, out Guid eventId)
    {
        eventId = Guid.Empty;
        if (string.IsNullOrWhiteSpace(payload))
        {
            return QrValidation.Invalid;
        }

        try
        {
            var parts = payload.Split('.');
            if (parts.Length != 2)
            {
                return QrValidation.Invalid;
            }

            // 1. Kiểm tra CHỮ KÝ trước: chưa hợp lệ thì không tin bất kỳ nội dung nào.
            var signature = Base64Url.DecodeFromChars(parts[1]);
            if (!CryptographicOperations.FixedTimeEquals(Sign(parts[0]), signature))
            {
                return QrValidation.Invalid;
            }

            // 2. Chỉ khi chữ ký đúng mới đọc JSON và xét thời hạn 15 phút.
            var json = Base64Url.DecodeFromChars(parts[0]);
            var body = JsonSerializer.Deserialize<Body>(json);
            if (body is null || body.EventId == Guid.Empty)
            {
                return QrValidation.Invalid;
            }

            eventId = body.EventId;
            var expiresAt = DateTimeOffset.FromUnixTimeSeconds(body.IssuedAt).Add(Lifetime);
            return clock.GetUtcNow() > expiresAt ? QrValidation.Expired : QrValidation.Valid;
        }
        catch (Exception ex) when (ex is FormatException or JsonException or ArgumentOutOfRangeException)
        {
            return QrValidation.Invalid;
        }
    }

    private byte[] Sign(string data)
    {
        var secret = config["QrSettings:Secret"];
        if (string.IsNullOrEmpty(secret))
        {
            secret = config["JwtSettings:Secret"];
        }

        if (string.IsNullOrEmpty(secret))
        {
            throw new InvalidOperationException("Thiếu QrSettings:Secret (hoặc JwtSettings:Secret) để ký QR.");
        }

        return HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(data));
    }
}
