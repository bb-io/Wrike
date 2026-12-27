using System.Globalization;
using Apps.Wrike.Auth.OAuth2;
using Apps.Wrike.Constants;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Tests.Wrike;

[TestClass]
public sealed class OAuth2TokenServiceTests
{
    private readonly OAuth2TokenService _service = new(new InvocationContext());

    [TestMethod]
    public void ApiTokenCredentials_WithoutRefreshToken_DoNotTriggerRefreshAndReturnNullMinutes()
    {
        var values = new Dictionary<string, string>
        {
            [CredsNames.AccessToken] = "permanent-api-token",
            [CredsNames.Host] = "www.wrike.com"
        };

        Assert.IsFalse(_service.IsRefreshToken(values));
        Assert.IsNull(_service.GetRefreshTokenExprireInMinutes(values));
    }

    [DataTestMethod]
    [DataRow("", DisplayName = "Empty refresh token")]
    [DataRow("   ", DisplayName = "Whitespace refresh token")]
    public void EmptyOrWhitespaceRefreshToken_DoesNotTriggerRefreshAndReturnsNullMinutes(string refreshToken)
    {
        var values = new Dictionary<string, string>
        {
            [CredsNames.AccessToken] = "access-token",
            [CredsNames.RefreshToken] = refreshToken,
            [CredsNames.ExpiresAt] = DateTimeOffset.UtcNow.AddMinutes(-10).ToString("O", CultureInfo.InvariantCulture)
        };

        Assert.IsFalse(_service.IsRefreshToken(values));
        Assert.IsNull(_service.GetRefreshTokenExprireInMinutes(values));
    }

    [TestMethod]
    public void OAuth2Credentials_ExpiredOrMissingExpiry_RequireRefreshAndReturnZeroMinutes()
    {
        var missingExpiry = new Dictionary<string, string>
        {
            [CredsNames.AccessToken] = "oauth-access-token",
            [CredsNames.RefreshToken] = "oauth-refresh-token"
        };
        var expired = new Dictionary<string, string>
        {
            [CredsNames.AccessToken] = "oauth-access-token",
            [CredsNames.RefreshToken] = "oauth-refresh-token",
            [CredsNames.ExpiresAt] = DateTimeOffset.UtcNow.AddMinutes(1).ToString("O", CultureInfo.InvariantCulture)
        };

        Assert.IsTrue(_service.IsRefreshToken(missingExpiry));
        Assert.AreEqual(0, _service.GetRefreshTokenExprireInMinutes(missingExpiry));

        Assert.IsTrue(_service.IsRefreshToken(expired));
        Assert.AreEqual(0, _service.GetRefreshTokenExprireInMinutes(expired));
    }

    [TestMethod]
    public void OAuth2Credentials_ValidFutureExpiry_DoNotRequireRefreshAndReturnRemainingMinutesMinusBuffer()
    {
        var values = new Dictionary<string, string>
        {
            [CredsNames.AccessToken] = "oauth-access-token",
            [CredsNames.RefreshToken] = "oauth-refresh-token",
            [CredsNames.ExpiresAt] = DateTimeOffset.UtcNow.AddMinutes(60).ToString("O", CultureInfo.InvariantCulture)
        };

        Assert.IsFalse(_service.IsRefreshToken(values));
        var minutes = _service.GetRefreshTokenExprireInMinutes(values);
        Assert.IsNotNull(minutes);
        Assert.IsTrue(minutes.Value is >= 57 and <= 58, $"Expected 57..58 minutes, got {minutes.Value}.");
    }
}
