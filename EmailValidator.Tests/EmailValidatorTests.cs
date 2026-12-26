using Vineforce;

namespace EmailValidator.Tests;

public class EmailValidatorTests
{
    private readonly Vineforce.EmailValidator _validator = new();

    [Theory]
    [InlineData("user@10minutemail.com")]
    [InlineData("USER@10MINUTEMAIL.COM")]
    [InlineData("test@0-mail.com")]
    [InlineData("user@sub.10minutemail.com")]
    [InlineData("user@a.b.10minutemail.com")]
    public void IsDisposableEmail_DisposableDomain_ReturnsTrue(string email)
    {
        Assert.True(_validator.IsDisposableEmail(email));
    }

    [Theory]
    [InlineData("user@gmail.com")]
    [InlineData("user@outlook.com")]
    [InlineData("user@example.com")]
    [InlineData("user@xmail.com")]
    [InlineData("user@not10minutemail.com")]
    public void IsDisposableEmail_NonDisposableDomain_ReturnsFalse(string email)
    {
        Assert.False(_validator.IsDisposableEmail(email));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-an-email")]
    [InlineData("user@")]
    [InlineData("@10minutemail.com")]
    [InlineData("user@domain")]
    [InlineData("user name@gmail.com")]
    public void IsDisposableEmail_InvalidEmail_ThrowsArgumentException(string email)
    {
        Assert.Throws<ArgumentException>(() => _validator.IsDisposableEmail(email));
    }

    [Fact]
    public void IsDisposableEmail_NullEmail_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => _validator.IsDisposableEmail(null!));
    }

    [Fact]
    public void DisposableDomains_IsNonEmptyAndCaseInsensitive()
    {
        Assert.NotEmpty(DisposableEmailDomains.DisposableDomains);
        Assert.Contains("10MINUTEMAIL.COM", (IReadOnlySet<string>)DisposableEmailDomains.DisposableDomains);
    }
}
