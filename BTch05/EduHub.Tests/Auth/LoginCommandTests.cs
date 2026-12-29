using EduHub.Application.Abstractions;
using EduHub.Application.Auth;
using EduHub.Infrastructure.Auth;
using EduHub.Tests.Support;
using Moq;
using Xunit;

namespace EduHub.Tests.Auth;

public class LoginCommandTests
{
    [Fact]
    public async Task Login_WithCorrectPassword_ReturnsToken()
    {
        var (handler, store) = CreateHandler(passwordOk: true);

        var result = await handler.HandleAsync(new LoginCommand("an@eduhub.local", "Matkhau123"));

        Assert.Equal("jwt-token", result.AccessToken);
        Assert.NotEmpty(result.RefreshToken);
        Assert.Single(store.Tokens);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ThrowsUnauthorized()
    {
        var (handler, store) = CreateHandler(passwordOk: false);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => handler.HandleAsync(new LoginCommand("an@eduhub.local", "sai")));

        Assert.Empty(store.Tokens);
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        var hasher = new Argon2PasswordHasher();

        var first = hasher.Hash("Matkhau123");
        var second = hasher.Hash("Matkhau123");

        Assert.True(hasher.Verify("Matkhau123", first));
        Assert.False(hasher.Verify("SaiMatKhau1", first));
        Assert.NotEqual(first, second);
    }

    private static (LoginCommandHandler, InMemoryRefreshTokenStore) CreateHandler(bool passwordOk)
    {
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(a => a.FindByEmailAsync("an@eduhub.local", It.IsAny<CancellationToken>()))
            .ReturnsAsync(TestAccounts.Member());

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(passwordOk);

        var tokens = new Mock<ITokenService>();
        tokens.SetupGet(t => t.ExpiresInSeconds).Returns(3600);
        tokens.SetupGet(t => t.RefreshTokenDays).Returns(7);
        tokens.Setup(t => t.GenerateAccessToken(It.IsAny<Account>())).Returns("jwt-token");

        var store = new InMemoryRefreshTokenStore();
        var clock = new ManualClock(DateTimeOffset.UnixEpoch.AddYears(56));
        return (new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, clock), store);
    }
}
