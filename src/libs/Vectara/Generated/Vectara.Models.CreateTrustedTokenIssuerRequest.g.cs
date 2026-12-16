
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Request object for registering a trusted token issuer.
    /// </summary>
    public sealed partial class CreateTrustedTokenIssuerRequest
    {
        /// <summary>
        /// The human-readable name of the trusted issuer.<br/>
        /// Example: Acme Okta production
        /// </summary>
        /// <example>Acme Okta production</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// A detailed description of what this trust registration is for.<br/>
        /// Example: Lets Acme portal users chat with the support agent.
        /// </summary>
        /// <example>Lets Acme portal users chat with the support agent.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The issuer URL exactly as it appears in the `iss` claim of the identity provider's tokens. Immutable after creation.<br/>
        /// A customer may register an issuer once; a duplicate registration returns `409`.<br/>
        /// Example: https://acme.okta.com/oauth2/default
        /// </summary>
        /// <example>https://acme.okta.com/oauth2/default</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("issuer")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Issuer { get; set; }

        /// <summary>
        /// The value the identity provider's tokens carry in the `aud` claim, such as the OAuth client id or API identifier the tokens are issued to.<br/>
        /// Example: 0oa1b2c3d4e5f6g7h8i9
        /// </summary>
        /// <example>0oa1b2c3d4e5f6g7h8i9</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("audience")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Audience { get; set; }

        /// <summary>
        /// The HTTPS URL of the issuer's JSON Web Key Set.<br/>
        /// Example: https://acme.okta.com/oauth2/default/v1/keys
        /// </summary>
        /// <example>https://acme.okta.com/oauth2/default/v1/keys</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("jwks_uri")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string JwksUri { get; set; }

        /// <summary>
        /// Whether the registration accepts tokens upon creation.<br/>
        /// Default Value: true<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// The token claims a signed-in end user carries into each input they send as `inputs.user.latest.caller.claims.&lt;name&gt;`, beyond `sub` and `email`. When omitted, no claims are carried.<br/>
        /// A request that names a standard JWT claim (`iss`, `sub`, `aud`, `exp`, `nbf`, `iat`, `jti`) or `email`, or repeats a name, is rejected with `400`.<br/>
        /// A token whose listed claims exceed 8 KB, serialized as JSON, is rejected with `401` on end-user session requests.<br/>
        /// Example: [entitledProductIDList, isOEM, https://acme.com/roles]
        /// </summary>
        /// <example>[entitledProductIDList, isOEM, https://acme.com/roles]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("claims")]
        public global::System.Collections.Generic.IList<string>? Claims { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTrustedTokenIssuerRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// The human-readable name of the trusted issuer.<br/>
        /// Example: Acme Okta production
        /// </param>
        /// <param name="issuer">
        /// The issuer URL exactly as it appears in the `iss` claim of the identity provider's tokens. Immutable after creation.<br/>
        /// A customer may register an issuer once; a duplicate registration returns `409`.<br/>
        /// Example: https://acme.okta.com/oauth2/default
        /// </param>
        /// <param name="audience">
        /// The value the identity provider's tokens carry in the `aud` claim, such as the OAuth client id or API identifier the tokens are issued to.<br/>
        /// Example: 0oa1b2c3d4e5f6g7h8i9
        /// </param>
        /// <param name="jwksUri">
        /// The HTTPS URL of the issuer's JSON Web Key Set.<br/>
        /// Example: https://acme.okta.com/oauth2/default/v1/keys
        /// </param>
        /// <param name="description">
        /// A detailed description of what this trust registration is for.<br/>
        /// Example: Lets Acme portal users chat with the support agent.
        /// </param>
        /// <param name="enabled">
        /// Whether the registration accepts tokens upon creation.<br/>
        /// Default Value: true<br/>
        /// Example: true
        /// </param>
        /// <param name="claims">
        /// The token claims a signed-in end user carries into each input they send as `inputs.user.latest.caller.claims.&lt;name&gt;`, beyond `sub` and `email`. When omitted, no claims are carried.<br/>
        /// A request that names a standard JWT claim (`iss`, `sub`, `aud`, `exp`, `nbf`, `iat`, `jti`) or `email`, or repeats a name, is rejected with `400`.<br/>
        /// A token whose listed claims exceed 8 KB, serialized as JSON, is rejected with `401` on end-user session requests.<br/>
        /// Example: [entitledProductIDList, isOEM, https://acme.com/roles]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateTrustedTokenIssuerRequest(
            string name,
            string issuer,
            string audience,
            string jwksUri,
            string? description,
            bool? enabled,
            global::System.Collections.Generic.IList<string>? claims)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Issuer = issuer ?? throw new global::System.ArgumentNullException(nameof(issuer));
            this.Audience = audience ?? throw new global::System.ArgumentNullException(nameof(audience));
            this.JwksUri = jwksUri ?? throw new global::System.ArgumentNullException(nameof(jwksUri));
            this.Enabled = enabled;
            this.Claims = claims;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateTrustedTokenIssuerRequest" /> class.
        /// </summary>
        public CreateTrustedTokenIssuerRequest()
        {
        }

    }
}