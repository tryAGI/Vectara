#nullable enable

namespace Vectara
{
    public partial interface ITrustedTokenIssuersClient
    {
        /// <summary>
        /// Replace trusted token issuer<br/>
        /// Replaces a trusted token issuer registration in full.<br/>
        /// The `issuer` is immutable and is not part of the request.<br/>
        /// Disabling the registration refuses new sign-ins and later requests from end users already signed in with this issuer's tokens.<br/>
        /// Changes might not take effect immediately.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="trustedTokenIssuerId">
        /// The unique identifier of a trusted token issuer.<br/>
        /// Example: tki_9Kx2QpVn4mZr8YbLc5TdWe
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.TrustedTokenIssuer> ReplaceAsync(
            string trustedTokenIssuerId,

            global::Vectara.ReplaceTrustedTokenIssuerRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace trusted token issuer<br/>
        /// Replaces a trusted token issuer registration in full.<br/>
        /// The `issuer` is immutable and is not part of the request.<br/>
        /// Disabling the registration refuses new sign-ins and later requests from end users already signed in with this issuer's tokens.<br/>
        /// Changes might not take effect immediately.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="trustedTokenIssuerId">
        /// The unique identifier of a trusted token issuer.<br/>
        /// Example: tki_9Kx2QpVn4mZr8YbLc5TdWe
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.AutoSDKHttpResponse<global::Vectara.TrustedTokenIssuer>> ReplaceAsResponseAsync(
            string trustedTokenIssuerId,

            global::Vectara.ReplaceTrustedTokenIssuerRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace trusted token issuer<br/>
        /// Replaces a trusted token issuer registration in full.<br/>
        /// The `issuer` is immutable and is not part of the request.<br/>
        /// Disabling the registration refuses new sign-ins and later requests from end users already signed in with this issuer's tokens.<br/>
        /// Changes might not take effect immediately.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="trustedTokenIssuerId">
        /// The unique identifier of a trusted token issuer.<br/>
        /// Example: tki_9Kx2QpVn4mZr8YbLc5TdWe
        /// </param>
        /// <param name="name">
        /// The human-readable name of the trusted issuer.<br/>
        /// Example: Acme Okta production
        /// </param>
        /// <param name="description">
        /// A detailed description of what this trust registration is for.<br/>
        /// Example: Lets Acme portal users chat with the support agent.
        /// </param>
        /// <param name="audience">
        /// The value the identity provider's tokens carry in the `aud` claim, such as the OAuth client id or API identifier the tokens are issued to.<br/>
        /// Example: 0oa1b2c3d4e5f6g7h8i9
        /// </param>
        /// <param name="jwksUri">
        /// The HTTPS URL of the issuer's JSON Web Key Set.<br/>
        /// Example: https://acme.okta.com/oauth2/default/v1/keys
        /// </param>
        /// <param name="enabled">
        /// Whether the registration accepts tokens. Disabling refuses new sign-ins and later requests from end users already signed in with this issuer's tokens. Changes might not take effect immediately.<br/>
        /// Default Value: true<br/>
        /// Example: true
        /// </param>
        /// <param name="claims">
        /// The token claims a signed-in end user carries into each input they send as `inputs.user.latest.caller.claims.&lt;name&gt;`, beyond `sub` and `email`. When omitted, no claims are carried.<br/>
        /// A request that names a standard JWT claim (`iss`, `sub`, `aud`, `exp`, `nbf`, `iat`, `jti`) or `email`, or repeats a name, is rejected with `400`.<br/>
        /// A token whose listed claims exceed 8 KB, serialized as JSON, is rejected with `401` on end-user session requests.<br/>
        /// Example: [entitledProductIDList, isOEM, https://acme.com/roles]
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.TrustedTokenIssuer> ReplaceAsync(
            string trustedTokenIssuerId,
            string name,
            string audience,
            string jwksUri,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            string? description = default,
            bool? enabled = default,
            global::System.Collections.Generic.IList<string>? claims = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}