using EduHub.Application.Abstractions;
using Moq;
using EduHub.Application.Auth;
using EduHub.Tests.Support;
using Xunit;

namespace EduHub.Tests.Auth;

public class RefreshTokenTests
{
    [Fact]
    public async Task Refresh_WithValidToken_ReturnsNewPairAndRevokesOld()
    {
        var f = await LoginAsync();

        var next = await f.Handler.HandleAsync(new RefreshCommand(f.Token));

        Assert.NotEqual(f.Token, next.RefreshToken);
        Assert.True(f.Store.Tokens.Single(t => t.TokenHash == RefreshTokens.Hash(f.Token)).IsRevoked);
    }

    [Fact]
    public async Task Refresh_ReusingOldToken_RevokesWholeSession()
    {
        var f = await LoginAsync();
        var next = await f.Handler.HandleAsync(new RefreshCommand(f.Token));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => f.Handler.HandleAsync(new RefreshCommand(f.Token)));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => f.Handler.HandleAsync(new RefreshCommand(next.RefreshToken)));
    }

    [Fact]
    public async Task Refresh_AfterExpiry_IsRejected()
    {
        var f = await LoginAsync();

        f.Clock.Advance(TimeSpan.FromDays(8));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => f.Handler.HandleAsync(new RefreshCommand(f.Token)));
    }

    private sealed record Fixture(
        RefreshCommandHandler Handler, InMemoryRefreshTokenStore Store, ManualClock Clock, string Token);

    private static async Task<Fixture> LoginAsync()
    {
        var account = TestAccounts.Member();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(a => a.FindByEmailAsync(account.Email, It.IsAny<CancellationToken>())).ReturnsAsync(account);
        accounts.Setup(a => a.FindByIdAsync(account.Id, It.IsAny<CancellationToken>())).ReturnsAsync(account);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(true);

        var tokens = new Mock<ITokenService>();
        tokens.SetupGet(t => t.ExpiresInSeconds).Returns(3600);
        tokens.SetupGet(t => t.RefreshTokenDays).Returns(7);
        tokens.Setup(t => t.GenerateAccessToken(It.IsAny<Account>())).Returns("jwt-token");

        var store = new InMemoryRefreshTokenStore();
        var clock = new ManualClock(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));
        var login = new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, clock);
        var result = await login.HandleAsync(new LoginCommand(account.Email, "Matkhau123"));

        var refresh = new RefreshCommandHandler(accounts.Object, tokens.Object, store, clock);
        return new Fixture(refresh, store, clock, result.RefreshToken);
    }
}
