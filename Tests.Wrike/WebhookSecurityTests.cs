using System.Net;
using System.Security.Cryptography;
using System.Text;
using Apps.Wrike.Constants;
using Apps.Wrike.Webhooks;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Webhooks;

namespace Tests.Wrike;

[TestClass]
public sealed class WebhookSecurityTests
{
    private static string ExpectedSecret(string material)
        => Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(material), Encoding.UTF8.GetBytes("Blackbird.Wrike.webhook.v1"))).ToLowerInvariant();

    [TestMethod]
    public void Secret_BothClientSecretAndAccessTokenPresent_PrefersClientSecret()
    {
        var credentials = new AuthenticationCredentialsProvider[]
        {
            new(CredsNames.ClientSecret, "oauth-client-secret"),
            new(CredsNames.AccessToken, "access-token-value")
        };

        var secret = WebhookSecurity.Secret(credentials);

        Assert.AreEqual(ExpectedSecret("oauth-client-secret"), secret);
        Assert.AreNotEqual(ExpectedSecret("access-token-value"), secret);
    }

    [DataTestMethod]
    [DataRow(null, DisplayName = "ClientSecret absent")]
    [DataRow("", DisplayName = "ClientSecret empty")]
    [DataRow("   ", DisplayName = "ClientSecret whitespace")]
    public void Secret_ClientSecretMissingOrWhitespace_FallsBackToAccessToken(string? clientSecret)
    {
        var credentials = new List<AuthenticationCredentialsProvider>
        {
            new(CredsNames.AccessToken, "permanent-api-token")
        };
        if (clientSecret is not null)
            credentials.Add(new(CredsNames.ClientSecret, clientSecret));

        var secret = WebhookSecurity.Secret(credentials);

        Assert.AreEqual(ExpectedSecret("permanent-api-token"), secret);
    }

    [DataTestMethod]
    [DataRow(null, null, DisplayName = "Neither provided")]
    [DataRow("", "", DisplayName = "Both empty")]
    [DataRow("   ", "\t\n", DisplayName = "Both whitespace")]
    public void Secret_NeitherClientSecretNorAccessTokenProvided_ThrowsMisconfigurationException(string? clientSecret, string? accessToken)
    {
        var credentials = new List<AuthenticationCredentialsProvider>();
        if (clientSecret is not null)
            credentials.Add(new(CredsNames.ClientSecret, clientSecret));
        if (accessToken is not null)
            credentials.Add(new(CredsNames.AccessToken, accessToken));

        var ex = Assert.ThrowsException<PluginMisconfigurationException>(() => WebhookSecurity.Secret(credentials));
        StringAssert.Contains(ex.Message, "Client Secret or Access token");
    }

    [TestMethod]
    public void Verify_WithTokenAuthCredentials_AcceptsValidSignatureAndRejectsInvalidSignature()
    {
        var credentials = new AuthenticationCredentialsProvider[]
        {
            new(CredsNames.Host, "www.wrike.com"),
            new(CredsNames.AccessToken, "permanent-api-token")
        };
        var secret = WebhookSecurity.Secret(credentials);
        const string body = "[{\"taskId\":\"IEAG5PPMKQAAAAAA\",\"eventType\":\"TaskStatusChanged\"}]";
        var validSignature = WebhookSecurity.Sign(secret, body);

        var validRequest = new WebhookRequest
        {
            Body = body,
            Headers = new Dictionary<string, string> { ["x-hook-signature"] = validSignature }
        };
        var tamperedBodyRequest = new WebhookRequest
        {
            Body = "[{\"taskId\":\"IEAG5PPMKQBBBBBB\",\"eventType\":\"TaskStatusChanged\"}]",
            Headers = new Dictionary<string, string> { ["X-Hook-Signature"] = validSignature }
        };
        var wrongLengthSignatureRequest = new WebhookRequest
        {
            Body = body,
            Headers = new Dictionary<string, string> { ["X-Hook-Signature"] = "abc123" }
        };
        var nonHexSignatureRequest = new WebhookRequest
        {
            Body = body,
            Headers = new Dictionary<string, string> { ["X-Hook-Signature"] = new string('z', 64) }
        };

        Assert.IsTrue(WebhookSecurity.Verify(secret, validRequest));
        Assert.IsFalse(WebhookSecurity.Verify(secret, tamperedBodyRequest));
        Assert.IsFalse(WebhookSecurity.Verify(secret, wrongLengthSignatureRequest));
        Assert.IsFalse(WebhookSecurity.Verify(secret, nonHexSignatureRequest));
    }

    [TestMethod]
    public async Task TaskWebhooks_HandshakeAndStatusChanged_WorkWithTokenAuthCredentials()
    {
        var credentials = new AuthenticationCredentialsProvider[]
        {
            new(CredsNames.Host, "www.wrike.com"),
            new(CredsNames.AccessToken, "permanent-api-token")
        };
        var webhooks = new TaskWebhooks(new InvocationContext { AuthenticationCredentialsProviders = credentials });
        var secret = WebhookSecurity.Secret(credentials);

        const string challenge = "AbCdEf123456";
        var handshakeRequest = new WebhookRequest
        {
            Body = string.Empty,
            Headers = new Dictionary<string, string>
            {
                ["X-Hook-Secret"] = challenge,
                ["X-Hook-Signature"] = WebhookSecurity.Sign(secret, string.Empty)
            }
        };

        var handshakeResponse = await webhooks.HandleHandshakeAsync(handshakeRequest);
        Assert.IsNotNull(handshakeResponse);
        Assert.AreEqual(HttpStatusCode.OK, handshakeResponse.StatusCode);
        Assert.AreEqual(WebhookSecurity.Sign(secret, challenge), handshakeResponse.Headers.GetValues("X-Hook-Secret").Single());

        var invalidHandshake = new WebhookRequest
        {
            Body = string.Empty,
            Headers = new Dictionary<string, string>
            {
                ["X-Hook-Secret"] = challenge,
                ["X-Hook-Signature"] = new string('0', 64)
            }
        };
        var rejectedHandshake = await webhooks.HandleHandshakeAsync(invalidHandshake);
        Assert.IsNotNull(rejectedHandshake);
        Assert.AreEqual(HttpStatusCode.Unauthorized, rejectedHandshake.StatusCode);

        const string payload = "[{\"taskId\":\"MAAAAAEUItba\",\"eventType\":\"TaskStatusChanged\"}]";
        var validEventRequest = new WebhookRequest
        {
            Body = payload,
            Headers = new Dictionary<string, string>
            {
                ["X-Hook-Signature"] = WebhookSecurity.Sign(secret, payload),
                ["Idempotency-Key"] = "delivery-1"
            }
        };
        var eventResponse = await webhooks.OnTaskStatusChanged(validEventRequest, new EventInput { SpaceId = "MQAAAAEUItbb" });
        Assert.AreEqual(WebhookRequestType.Default, eventResponse.ReceivedWebhookRequestType);
        Assert.IsNotNull(eventResponse.Result);
        Assert.AreEqual(1, eventResponse.Result.Count);
        Assert.AreEqual("MAAAAAEUItba", eventResponse.Result[0].TaskId);
        Assert.AreEqual("delivery-1", eventResponse.Result[0].DeliveryId);

        var invalidEventRequest = new WebhookRequest
        {
            Body = payload,
            Headers = new Dictionary<string, string>
            {
                ["X-Hook-Signature"] = new string('0', 64)
            }
        };
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(
            () => webhooks.OnTaskStatusChanged(invalidEventRequest, new EventInput { SpaceId = "MQAAAAEUItbb" }));
    }
}
