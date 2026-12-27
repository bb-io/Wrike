using Apps.Wrike.Connections;
using Apps.Wrike.Constants;
using Blackbird.Applications.Sdk.Common.Connections;

namespace Tests.Wrike;

[TestClass]
public sealed class ConnectionDefinitionTests
{
    private readonly ConnectionDefinition _definition = new();

    [TestMethod]
    public void ConnectionPropertyGroups_ContainsOAuth2AndApiTokenGroups()
    {
        var groups = _definition.ConnectionPropertyGroups.ToList();

        Assert.AreEqual(2, groups.Count);

        var oauthGroup = groups.SingleOrDefault(x => x.Name == "OAuth 2.0");
        Assert.IsNotNull(oauthGroup);
        Assert.AreEqual(ConnectionAuthenticationType.OAuth2, oauthGroup.AuthenticationType);
        CollectionAssert.AreEqual(
            new[] { CredsNames.ClientId, CredsNames.ClientSecret, CredsNames.Host, CredsNames.PermissionProfile },
            oauthGroup.ConnectionProperties.Select(x => x.Name).ToArray());

        var tokenGroup = groups.SingleOrDefault(x => x.Name == "API token");
        Assert.IsNotNull(tokenGroup);
        Assert.AreEqual("API token", tokenGroup.DisplayName);
        Assert.AreEqual(ConnectionAuthenticationType.Undefined, tokenGroup.AuthenticationType);

        var tokenProperties = tokenGroup.ConnectionProperties.ToList();
        Assert.AreEqual(2, tokenProperties.Count);

        var accessTokenProperty = tokenProperties[0];
        Assert.AreEqual(CredsNames.AccessToken, accessTokenProperty.Name);
        Assert.AreEqual("Access token", accessTokenProperty.DisplayName);
        Assert.AreEqual("Wrike permanent access token.", accessTokenProperty.Description);
        Assert.IsTrue(accessTokenProperty.Sensitive);

        var hostProperty = tokenProperties[1];
        Assert.AreEqual(CredsNames.Host, hostProperty.Name);
        Assert.AreEqual("Wrike host", hostProperty.DisplayName);
        Assert.AreEqual("Must match your Wrike account data center.", hostProperty.Description);
        Assert.IsFalse(hostProperty.Sensitive);
        CollectionAssert.AreEqual(
            new[] { "www.wrike.com", "app-eu.wrike.com", "app-us2.wrike.com" },
            hostProperty.DataItems?.Select(x => x.Value).ToArray());
    }

    [TestMethod]
    public void CreateAuthorizationCredentialsProviders_MapsTokenAuthValues()
    {
        var values = new Dictionary<string, string>
        {
            [CredsNames.AccessToken] = "perm-token-value",
            [CredsNames.Host] = "www.wrike.com"
        };

        var providers = _definition.CreateAuthorizationCredentialsProviders(values).ToDictionary(x => x.KeyName, x => x.Value);

        Assert.AreEqual(2, providers.Count);
        Assert.AreEqual("perm-token-value", providers[CredsNames.AccessToken]);
        Assert.AreEqual("www.wrike.com", providers[CredsNames.Host]);
    }
}
