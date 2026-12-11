
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OAuthClientCredentialsAgentSecretVariant2
    {
        /// <summary>
        /// Discriminator selecting the kind of typed secret. Always `oauth_client_credentials`.<br/>
        /// Default Value: oauth_client_credentials<br/>
        /// Example: oauth_client_credentials
        /// </summary>
        /// <default>"oauth_client_credentials"</default>
        /// <example>oauth_client_credentials</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "oauth_client_credentials";

        /// <summary>
        /// The OAuth 2.0 client ID.<br/>
        /// Example: devops-agent
        /// </summary>
        /// <example>devops-agent</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ClientId { get; set; }

        /// <summary>
        /// The OAuth 2.0 client secret. Masked as `****` on read.<br/>
        /// Example: s3cr3t...
        /// </summary>
        /// <example>s3cr3t...</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_secret")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ClientSecret { get; set; }

        /// <summary>
        /// The identity provider's token endpoint, where the platform exchanges the client credentials for an access token. Must be an<br/>
        /// absolute `https` URL; `http` is accepted only for a loopback host.<br/>
        /// Example: https://auth.example.com/oauth2/token
        /// </summary>
        /// <example>https://auth.example.com/oauth2/token</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("token_endpoint")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TokenEndpoint { get; set; }

        /// <summary>
        /// The identity provider's issuer URL. An access token is verified against the keys published at the `jwks_uri` of<br/>
        /// `&lt;issuer&gt;/.well-known/openid-configuration`, and only when its `iss` claim equals this value; a token that fails<br/>
        /// verification still reaches the tool, with an unverified principal. Must be an absolute `https` URL; `http` is accepted<br/>
        /// only for a loopback host.<br/>
        /// Example: https://auth.example.com
        /// </summary>
        /// <example>https://auth.example.com</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("issuer")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Issuer { get; set; }

        /// <summary>
        /// The OAuth 2.0 scopes requested with each access token. When omitted or empty, no `scope` parameter is sent and the identity provider grants the client's default scopes.<br/>
        /// Example: [kube.reveal.env_values]
        /// </summary>
        /// <example>[kube.reveal.env_values]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopes")]
        public global::System.Collections.Generic.IList<string>? Scopes { get; set; }

        /// <summary>
        /// Sent as the OAuth `audience` form parameter. A token is verified only when its `aud` claim contains this value; otherwise the tool still receives it, with an unverified principal. When omitted or empty, no `audience` parameter is sent and the `aud` claim is not checked.<br/>
        /// Example: https://kube.example.com
        /// </summary>
        /// <example>https://kube.example.com</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("audience")]
        public string? Audience { get; set; }

        /// <summary>
        /// How the client ID and secret are presented to the token endpoint, named after the OAuth `token_endpoint_auth_method` registry. `client_secret_basic` sends them in an HTTP Basic `Authorization` header. `client_secret_post` sends them as form fields.<br/>
        /// Default Value: client_secret_basic<br/>
        /// Example: client_secret_basic
        /// </summary>
        /// <example>client_secret_basic</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_auth_method")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.OAuthClientCredentialsAgentSecretVariant2ClientAuthMethodJsonConverter))]
        public global::Vectara.OAuthClientCredentialsAgentSecretVariant2ClientAuthMethod? ClientAuthMethod { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OAuthClientCredentialsAgentSecretVariant2" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the kind of typed secret. Always `oauth_client_credentials`.<br/>
        /// Default Value: oauth_client_credentials<br/>
        /// Example: oauth_client_credentials
        /// </param>
        /// <param name="clientId">
        /// The OAuth 2.0 client ID.<br/>
        /// Example: devops-agent
        /// </param>
        /// <param name="clientSecret">
        /// The OAuth 2.0 client secret. Masked as `****` on read.<br/>
        /// Example: s3cr3t...
        /// </param>
        /// <param name="tokenEndpoint">
        /// The identity provider's token endpoint, where the platform exchanges the client credentials for an access token. Must be an<br/>
        /// absolute `https` URL; `http` is accepted only for a loopback host.<br/>
        /// Example: https://auth.example.com/oauth2/token
        /// </param>
        /// <param name="issuer">
        /// The identity provider's issuer URL. An access token is verified against the keys published at the `jwks_uri` of<br/>
        /// `&lt;issuer&gt;/.well-known/openid-configuration`, and only when its `iss` claim equals this value; a token that fails<br/>
        /// verification still reaches the tool, with an unverified principal. Must be an absolute `https` URL; `http` is accepted<br/>
        /// only for a loopback host.<br/>
        /// Example: https://auth.example.com
        /// </param>
        /// <param name="scopes">
        /// The OAuth 2.0 scopes requested with each access token. When omitted or empty, no `scope` parameter is sent and the identity provider grants the client's default scopes.<br/>
        /// Example: [kube.reveal.env_values]
        /// </param>
        /// <param name="audience">
        /// Sent as the OAuth `audience` form parameter. A token is verified only when its `aud` claim contains this value; otherwise the tool still receives it, with an unverified principal. When omitted or empty, no `audience` parameter is sent and the `aud` claim is not checked.<br/>
        /// Example: https://kube.example.com
        /// </param>
        /// <param name="clientAuthMethod">
        /// How the client ID and secret are presented to the token endpoint, named after the OAuth `token_endpoint_auth_method` registry. `client_secret_basic` sends them in an HTTP Basic `Authorization` header. `client_secret_post` sends them as form fields.<br/>
        /// Default Value: client_secret_basic<br/>
        /// Example: client_secret_basic
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OAuthClientCredentialsAgentSecretVariant2(
            string type,
            string clientId,
            string clientSecret,
            string tokenEndpoint,
            string issuer,
            global::System.Collections.Generic.IList<string>? scopes,
            string? audience,
            global::Vectara.OAuthClientCredentialsAgentSecretVariant2ClientAuthMethod? clientAuthMethod)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.ClientId = clientId ?? throw new global::System.ArgumentNullException(nameof(clientId));
            this.ClientSecret = clientSecret ?? throw new global::System.ArgumentNullException(nameof(clientSecret));
            this.TokenEndpoint = tokenEndpoint ?? throw new global::System.ArgumentNullException(nameof(tokenEndpoint));
            this.Issuer = issuer ?? throw new global::System.ArgumentNullException(nameof(issuer));
            this.Scopes = scopes;
            this.Audience = audience;
            this.ClientAuthMethod = clientAuthMethod;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OAuthClientCredentialsAgentSecretVariant2" /> class.
        /// </summary>
        public OAuthClientCredentialsAgentSecretVariant2()
        {
        }

    }
}