using XXXYYYZZZ.Infrastructure.Auth;

namespace XXXYYYZZZ.Infrastructure.Tests.Auth;

public sealed class PasswordHasherTests
{
    [Fact]
    public void HashPassword_ProducesVerifiableHash()
    {
        var hasher = new Pbkdf2PasswordHasher();

        var hash = hasher.HashPassword("Test123!Ab");

        Assert.StartsWith("PBKDF2$SHA256$100000$", hash, StringComparison.Ordinal);
        Assert.True(hasher.VerifyPassword("Test123!Ab", hash));
        Assert.False(hasher.VerifyPassword("WrongPassword1!", hash));
    }
}
