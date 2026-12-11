#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// A secret with a declared kind and the destinations a tool may send it to. A `static` secret is a fixed value, and an<br/>
    /// `oauth_client_credentials` secret is a credential: when a tool call references it, the platform obtains a token with the credential<br/>
    /// and passes the tool the token, never the credential. New `type` values may be added; clients should ignore secrets with a `type`<br/>
    /// they do not recognize.
    /// </summary>
    public readonly partial struct TypedAgentSecret : global::System.IEquatable<TypedAgentSecret>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Vectara.TypedAgentSecretDiscriminatorType? Type { get; }

        /// <summary>
        /// A fixed value, such as an API key or a bearer token. Every write replaces the secret as a whole, so it must carry the plaintext<br/>
        /// `value`; the masked `****` a read returns is rejected with `400`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.StaticAgentSecret? Static { get; init; }
#else
        public global::Vectara.StaticAgentSecret? Static { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Static))]
#endif
        public bool IsStatic => Static != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickStatic(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.StaticAgentSecret? value)
        {
            value = Static;
            return IsStatic;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.StaticAgentSecret PickStatic() => Static is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Static' but the value was {ToString()}.");

        /// <summary>
        /// An OAuth 2.0 client registered with an identity provider. The platform obtains access tokens with the client credentials grant<br/>
        /// at `token_endpoint`, and verifies each token against the signing keys `issuer` publishes to learn the principal it was issued to:<br/>
        /// its subject, scopes and groups. A tool that acts on the principal sees it. A token that fails verification still reaches the<br/>
        /// tool, with an unverified principal, which holds no scopes or groups, so the tool allows nothing that requires a scope or a group.<br/>
        /// Every write replaces the secret as a whole, so it must carry the plaintext `client_secret`; the masked `****` a read returns is rejected with `400`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.OAuthClientCredentialsAgentSecret? OauthClientCredentials { get; init; }
#else
        public global::Vectara.OAuthClientCredentialsAgentSecret? OauthClientCredentials { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OauthClientCredentials))]
#endif
        public bool IsOauthClientCredentials => OauthClientCredentials != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOauthClientCredentials(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.OAuthClientCredentialsAgentSecret? value)
        {
            value = OauthClientCredentials;
            return IsOauthClientCredentials;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.OAuthClientCredentialsAgentSecret PickOauthClientCredentials() => OauthClientCredentials is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OauthClientCredentials' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator TypedAgentSecret(global::Vectara.StaticAgentSecret value) => new TypedAgentSecret((global::Vectara.StaticAgentSecret?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.StaticAgentSecret?(TypedAgentSecret @this) => @this.Static;

        /// <summary>
        ///
        /// </summary>
        public TypedAgentSecret(global::Vectara.StaticAgentSecret? value)
        {
            Static = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TypedAgentSecret FromStatic(global::Vectara.StaticAgentSecret? value) => new TypedAgentSecret(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TypedAgentSecret(global::Vectara.OAuthClientCredentialsAgentSecret value) => new TypedAgentSecret((global::Vectara.OAuthClientCredentialsAgentSecret?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.OAuthClientCredentialsAgentSecret?(TypedAgentSecret @this) => @this.OauthClientCredentials;

        /// <summary>
        ///
        /// </summary>
        public TypedAgentSecret(global::Vectara.OAuthClientCredentialsAgentSecret? value)
        {
            OauthClientCredentials = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TypedAgentSecret FromOauthClientCredentials(global::Vectara.OAuthClientCredentialsAgentSecret? value) => new TypedAgentSecret(value);

        /// <summary>
        ///
        /// </summary>
        public TypedAgentSecret(
            global::Vectara.TypedAgentSecretDiscriminatorType? type,
            global::Vectara.StaticAgentSecret? @static,
            global::Vectara.OAuthClientCredentialsAgentSecret? oauthClientCredentials
            )
        {
            Type = type;

            Static = @static;
            OauthClientCredentials = oauthClientCredentials;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            OauthClientCredentials as object ??
            Static as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Static?.ToString() ??
            OauthClientCredentials?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsStatic && !IsOauthClientCredentials || !IsStatic && IsOauthClientCredentials;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.StaticAgentSecret?, TResult>? @static = null,
            global::System.Func<global::Vectara.OAuthClientCredentialsAgentSecret?, TResult>? oauthClientCredentials = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Static is { } __value0 && @static != null)
            {
                return @static(__value0);
            }
            else if (OauthClientCredentials is { } __value1 && oauthClientCredentials != null)
            {
                return oauthClientCredentials(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.StaticAgentSecret?>? @static = null,

            global::System.Action<global::Vectara.OAuthClientCredentialsAgentSecret?>? oauthClientCredentials = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Static is { } __value0)
            {
                @static?.Invoke(__value0);
            }
            else if (OauthClientCredentials is { } __value1)
            {
                oauthClientCredentials?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.StaticAgentSecret?>? @static = null,
            global::System.Action<global::Vectara.OAuthClientCredentialsAgentSecret?>? oauthClientCredentials = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Static is { } __value0)
            {
                @static?.Invoke(__value0);
            }
            else if (OauthClientCredentials is { } __value1)
            {
                oauthClientCredentials?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Static,
                typeof(global::Vectara.StaticAgentSecret),
                OauthClientCredentials,
                typeof(global::Vectara.OAuthClientCredentialsAgentSecret),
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
        public bool Equals(TypedAgentSecret other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.StaticAgentSecret?>.Default.Equals(Static, other.Static) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.OAuthClientCredentialsAgentSecret?>.Default.Equals(OauthClientCredentials, other.OauthClientCredentials)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(TypedAgentSecret obj1, TypedAgentSecret obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<TypedAgentSecret>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(TypedAgentSecret obj1, TypedAgentSecret obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is TypedAgentSecret o && Equals(o);
        }
    }
}
