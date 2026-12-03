#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// Credential for the Google Sites source, discriminated by `type`. `oauth_refresh_token`<br/>
    /// authenticates as a Google Workspace user with that user's refresh token. New types may be<br/>
    /// added. Clients should ignore unknown values.
    /// </summary>
    public readonly partial struct GoogleSitesAuth : global::System.IEquatable<GoogleSitesAuth>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Vectara.GoogleSitesAuthDiscriminatorType? Type { get; }

        /// <summary>
        /// Authenticates as the Google Workspace user who consented to the<br/>
        /// `https://www.googleapis.com/auth/ediscovery`,<br/>
        /// `https://www.googleapis.com/auth/devstorage.read_only` and<br/>
        /// `https://www.googleapis.com/auth/drive.metadata.readonly` scopes, by exchanging that user's<br/>
        /// refresh token under the OAuth client it was issued to. The Google Vault API, the Cloud<br/>
        /// Storage API and the Google Drive API must be enabled on the OAuth client's Google Cloud<br/>
        /// project. No domain-wide delegation is involved.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.GoogleSitesOAuthRefreshTokenAuth? OauthRefreshToken { get; init; }
#else
        public global::Vectara.GoogleSitesOAuthRefreshTokenAuth? OauthRefreshToken { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OauthRefreshToken))]
#endif
        public bool IsOauthRefreshToken => OauthRefreshToken != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOauthRefreshToken(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.GoogleSitesOAuthRefreshTokenAuth? value)
        {
            value = OauthRefreshToken;
            return IsOauthRefreshToken;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.GoogleSitesOAuthRefreshTokenAuth PickOauthRefreshToken() => OauthRefreshToken is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OauthRefreshToken' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator GoogleSitesAuth(global::Vectara.GoogleSitesOAuthRefreshTokenAuth value) => new GoogleSitesAuth((global::Vectara.GoogleSitesOAuthRefreshTokenAuth?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.GoogleSitesOAuthRefreshTokenAuth?(GoogleSitesAuth @this) => @this.OauthRefreshToken;

        /// <summary>
        ///
        /// </summary>
        public GoogleSitesAuth(global::Vectara.GoogleSitesOAuthRefreshTokenAuth? value)
        {
            OauthRefreshToken = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static GoogleSitesAuth FromOauthRefreshToken(global::Vectara.GoogleSitesOAuthRefreshTokenAuth? value) => new GoogleSitesAuth(value);

        /// <summary>
        ///
        /// </summary>
        public GoogleSitesAuth(
            global::Vectara.GoogleSitesAuthDiscriminatorType? type,
            global::Vectara.GoogleSitesOAuthRefreshTokenAuth? oauthRefreshToken
            )
        {
            Type = type;

            OauthRefreshToken = oauthRefreshToken;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            OauthRefreshToken as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            OauthRefreshToken?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsOauthRefreshToken;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.GoogleSitesOAuthRefreshTokenAuth, TResult>? oauthRefreshToken = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (OauthRefreshToken is { } __value0 && oauthRefreshToken != null)
            {
                return oauthRefreshToken(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.GoogleSitesOAuthRefreshTokenAuth>? oauthRefreshToken = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (OauthRefreshToken is { } __value0)
            {
                oauthRefreshToken?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.GoogleSitesOAuthRefreshTokenAuth>? oauthRefreshToken = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (OauthRefreshToken is { } __value0)
            {
                oauthRefreshToken?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                OauthRefreshToken,
                typeof(global::Vectara.GoogleSitesOAuthRefreshTokenAuth),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(GoogleSitesAuth other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.GoogleSitesOAuthRefreshTokenAuth?>.Default.Equals(OauthRefreshToken, other.OauthRefreshToken)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(GoogleSitesAuth obj1, GoogleSitesAuth obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<GoogleSitesAuth>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(GoogleSitesAuth obj1, GoogleSitesAuth obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is GoogleSitesAuth o && Equals(o);
        }
    }
}
