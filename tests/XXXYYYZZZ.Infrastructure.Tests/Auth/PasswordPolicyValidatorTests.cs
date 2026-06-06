using XXXYYYZZZ.Infrastructure.Auth;

namespace XXXYYYZZZ.Infrastructure.Tests.Auth;

public sealed class PasswordPolicyValidatorTests
{
    [Fact]
    public void Validate_ReturnsErrorsForWeakPassword()
    {
        var validator = new PasswordPolicyValidator();

        var result = validator.Validate("abc");

        Assert.False(result.IsValid);
        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public void Validate_AcceptsStrongPassword()
    {
        var validator = new PasswordPolicyValidator();

        var result = validator.Validate("StrongTest123!");

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_AcceptsEightCharacterPassword_Test123Exclamation()
    {
        var validator = new PasswordPolicyValidator();

        var result = validator.Validate("Test123!");

        Assert.True(result.IsValid);
    }
}
