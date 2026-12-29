using EduHub.Application.Abstractions;

namespace EduHub.Application.Auth;

public record RefreshCommand(string RefreshToken);

/// <summary>Đổi refresh token lấy cặp token mới (xoay vòng) hoặc đăng xuất (thu hồi).</summary>
public class RefreshCommandHandler(
    IAccountRepository accounts,
    ITokenService tokens,
    IRefreshTokenStore store,
    TimeProvider clock)
{
    public async Task<LoginResult> HandleAsync(RefreshCommand command, CancellationToken ct = default)
    {
        const string error = "Refresh token không hợp lệ.";
        var stored = await store.FindByHashAsync(RefreshTokens.Hash(command.RefreshToken ?? ""), ct)
            ?? throw new UnauthorizedAccessException(error);
        var now = clock.GetUtcNow().UtcDateTime;

        if (stored.IsRevoked)   // token cũ bị dùng lại: thu hồi cả phiên
        {
            await store.RevokeAllAsync(stored.UserId, now, ct);
            await store.SaveChangesAsync(ct);
            throw new UnauthorizedAccessException(error);
        }
        if (stored.IsExpired(now)) throw new UnauthorizedAccessException(error);

        var account = await accounts.FindByIdAsync(stored.UserId, ct)
            ?? throw new UnauthorizedAccessException(error);
        stored.Revoke(now);     // mỗi refresh token chỉ dùng một lần
        return await LoginCommandHandler.IssueAsync(account, tokens, store, clock, ct);
    }

    public async Task LogoutAsync(RefreshCommand command, CancellationToken ct = default)
    {
        var stored = await store.FindByHashAsync(RefreshTokens.Hash(command.RefreshToken ?? ""), ct);
        if (stored is null) return;
        if (!stored.IsRevoked) stored.Revoke(clock.GetUtcNow().UtcDateTime);
        await store.SaveChangesAsync(ct);
    }
}
