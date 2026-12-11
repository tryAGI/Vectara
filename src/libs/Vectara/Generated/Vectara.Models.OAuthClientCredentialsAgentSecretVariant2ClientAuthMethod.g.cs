
#nullable enable

namespace Vectara
{
    /// <summary>
    /// How the client ID and secret are presented to the token endpoint, named after the OAuth `token_endpoint_auth_method` registry. `client_secret_basic` sends them in an HTTP Basic `Authorization` header. `client_secret_post` sends them as form fields.<br/>
    /// Default Value: client_secret_basic<br/>
    /// Example: client_secret_basic
    /// </summary>
    public enum OAuthClientCredentialsAgentSecretVariant2ClientAuthMethod
    {
        /// <summary>
        ///
        /// </summary>
        ClientSecretBasic,
        /// <summary>
        ///
        /// </summary>
        ClientSecretPost,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OAuthClientCredentialsAgentSecretVariant2ClientAuthMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OAuthClientCredentialsAgentSecretVariant2ClientAuthMethod value)
        {
            return value switch
            {
                OAuthClientCredentialsAgentSecretVariant2ClientAuthMethod.ClientSecretBasic => "client_secret_basic",
                OAuthClientCredentialsAgentSecretVariant2ClientAuthMethod.ClientSecretPost => "client_secret_post",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OAuthClientCredentialsAgentSecretVariant2ClientAuthMethod? ToEnum(string value)
        {
            return value switch
            {
                "client_secret_basic" => OAuthClientCredentialsAgentSecretVariant2ClientAuthMethod.ClientSecretBasic,
                "client_secret_post" => OAuthClientCredentialsAgentSecretVariant2ClientAuthMethod.ClientSecretPost,
                _ => null,
            };
        }
    }
}