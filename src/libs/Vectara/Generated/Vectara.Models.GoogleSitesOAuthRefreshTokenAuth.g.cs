
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Authenticates as the Google Workspace user who consented to the<br/>
    /// `https://www.googleapis.com/auth/ediscovery`,<br/>
    /// `https://www.googleapis.com/auth/devstorage.read_only` and<br/>
    /// `https://www.googleapis.com/auth/drive.metadata.readonly` scopes, by exchanging that user's<br/>
    /// refresh token under the OAuth client it was issued to. The Google Vault API, the Cloud<br/>
    /// Storage API and the Google Drive API must be enabled on the OAuth client's Google Cloud<br/>
    /// project. No domain-wide delegation is involved.
    /// </summary>
    public sealed partial class GoogleSitesOAuthRefreshTokenAuth
    {
        /// <summary>
        /// Must be "oauth_refresh_token" for user OAuth refresh token authentication.<br/>
        /// Default Value: oauth_refresh_token<br/>
        /// Example: oauth_refresh_token
        /// </summary>
        /// <default>"oauth_refresh_token"</default>
        /// <example>oauth_refresh_token</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "oauth_refresh_token";

        /// <summary>
        /// The client ID of the Google Cloud OAuth client the user consented to.<br/>
        /// Example: 123456789012-abcdefghijklmnopqrstuvwxyz012345.apps.googleusercontent.com
        /// </summary>
        /// <example>123456789012-abcdefghijklmnopqrstuvwxyz012345.apps.googleusercontent.com</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ClientId { get; set; }

        /// <summary>
        /// The OAuth client's secret. Encrypted at rest and not returned in responses.<br/>
        /// Included only in requests
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_secret")]
        public string? ClientSecret { get; set; }

        /// <summary>
        /// The refresh token issued to `client_id` when the user consented to the three scopes above.<br/>
        /// Encrypted at rest and not returned in responses.<br/>
        /// Included only in requests
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("refresh_token")]
        public string? RefreshToken { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GoogleSitesOAuthRefreshTokenAuth" /> class.
        /// </summary>
        /// <param name="type">
        /// Must be "oauth_refresh_token" for user OAuth refresh token authentication.<br/>
        /// Default Value: oauth_refresh_token<br/>
        /// Example: oauth_refresh_token
        /// </param>
        /// <param name="clientId">
        /// The client ID of the Google Cloud OAuth client the user consented to.<br/>
        /// Example: 123456789012-abcdefghijklmnopqrstuvwxyz012345.apps.googleusercontent.com
        /// </param>
        /// <param name="clientSecret">
        /// The OAuth client's secret. Encrypted at rest and not returned in responses.<br/>
        /// Included only in requests
        /// </param>
        /// <param name="refreshToken">
        /// The refresh token issued to `client_id` when the user consented to the three scopes above.<br/>
        /// Encrypted at rest and not returned in responses.<br/>
        /// Included only in requests
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GoogleSitesOAuthRefreshTokenAuth(
            string type,
            string clientId,
            string? clientSecret,
            string? refreshToken)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.ClientId = clientId ?? throw new global::System.ArgumentNullException(nameof(clientId));
            this.ClientSecret = clientSecret;
            this.RefreshToken = refreshToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GoogleSitesOAuthRefreshTokenAuth" /> class.
        /// </summary>
        public GoogleSitesOAuthRefreshTokenAuth()
        {
        }

    }
}