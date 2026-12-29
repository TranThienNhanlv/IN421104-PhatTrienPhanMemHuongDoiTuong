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
        var parts = (payload ?? "").Split('.');
        if (parts.Length != 2) return QrValidation.Invalid;
        try
        {
            // Kiểm tra chữ ký trước, sau đó mới tin nội dung
            var signature = Base64Url.DecodeFromChars(parts[1]);
            if (!CryptographicOperations.FixedTimeEquals(Sign(parts[0]), signature))
                return QrValidation.Invalid;

            var body = JsonSerializer.Deserialize<Body>(Base64Url.DecodeFromChars(parts[0]));
            if (body is null) return QrValidation.Invalid;

            eventId = body.EventId;
            var expires = DateTimeOffset.FromUnixTimeSeconds(body.IssuedAt).Add(Lifetime);
            return clock.GetUtcNow() > expires ? QrValidation.Expired : QrValidation.Valid;
        }
        catch (Exception ex) when (ex is FormatException or JsonException)
        {
            return QrValidation.Invalid;
        }
    }

    private byte[] Sign(string data)
    {
        var secret = config["QrSettings:Secret"];
        if (string.IsNullOrEmpty(secret)) secret = config["JwtSettings:Secret"];
        if (string.IsNullOrEmpty(secret) || Encoding.UTF8.GetByteCount(secret) < 32)
            throw new InvalidOperationException("Secret ký QR phải có ít nhất 32 byte.");
        return HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(data));
    }

    private sealed record Body(Guid EventId, long IssuedAt);
}
