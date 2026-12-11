#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// An OAuth 2.0 client registered with an identity provider. The platform obtains access tokens with the client credentials grant<br/>
    /// at `token_endpoint`, and verifies each token against the signing keys `issuer` publishes to learn the principal it was issued to:<br/>
    /// its subject, scopes and groups. A tool that acts on the principal sees it. A token that fails verification still reaches the<br/>
    /// tool, with an unverified principal, which holds no scopes or groups, so the tool allows nothing that requires a scope or a group.<br/>
    /// Every write replaces the secret as a whole, so it must carry the plaintext `client_secret`; the masked `****` a read returns is rejected with `400`.
    /// </summary>
    public readonly partial struct OAuthClientCredentialsAgentSecret : global::System.IEquatable<OAuthClientCredentialsAgentSecret>
    {
        /// <summary>
        /// Fields every typed secret carries.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.TypedAgentSecretBase? TypedBase { get; init; }
#else
        public global::Vectara.TypedAgentSecretBase? TypedBase { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TypedBase))]
#endif
        public bool IsTypedBase => TypedBase != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTypedBase(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.TypedAgentSecretBase? value)
        {
            value = TypedBase;
            return IsTypedBase;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.TypedAgentSecretBase PickTypedBase() => TypedBase is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TypedBase' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.OAuthClientCredentialsAgentSecretVariant2? OAuthClientCredentialsAgentSecretVariant2 { get; init; }
#else
        public global::Vectara.OAuthClientCredentialsAgentSecretVariant2? OAuthClientCredentialsAgentSecretVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OAuthClientCredentialsAgentSecretVariant2))]
#endif
        public bool IsOAuthClientCredentialsAgentSecretVariant2 => OAuthClientCredentialsAgentSecretVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOAuthClientCredentialsAgentSecretVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.OAuthClientCredentialsAgentSecretVariant2? value)
        {
            value = OAuthClientCredentialsAgentSecretVariant2;
            return IsOAuthClientCredentialsAgentSecretVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.OAuthClientCredentialsAgentSecretVariant2 PickOAuthClientCredentialsAgentSecretVariant2() => OAuthClientCredentialsAgentSecretVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OAuthClientCredentialsAgentSecretVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator OAuthClientCredentialsAgentSecret(global::Vectara.TypedAgentSecretBase value) => new OAuthClientCredentialsAgentSecret((global::Vectara.TypedAgentSecretBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.TypedAgentSecretBase?(OAuthClientCredentialsAgentSecret @this) => @this.TypedBase;

        /// <summary>
        ///
        /// </summary>
        public OAuthClientCredentialsAgentSecret(global::Vectara.TypedAgentSecretBase? value)
        {
            TypedBase = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OAuthClientCredentialsAgentSecret FromTypedBase(global::Vectara.TypedAgentSecretBase? value) => new OAuthClientCredentialsAgentSecret(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OAuthClientCredentialsAgentSecret(global::Vectara.OAuthClientCredentialsAgentSecretVariant2 value) => new OAuthClientCredentialsAgentSecret((global::Vectara.OAuthClientCredentialsAgentSecretVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.OAuthClientCredentialsAgentSecretVariant2?(OAuthClientCredentialsAgentSecret @this) => @this.OAuthClientCredentialsAgentSecretVariant2;

        /// <summary>
        ///
        /// </summary>
        public OAuthClientCredentialsAgentSecret(global::Vectara.OAuthClientCredentialsAgentSecretVariant2? value)
        {
            OAuthClientCredentialsAgentSecretVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OAuthClientCredentialsAgentSecret FromOAuthClientCredentialsAgentSecretVariant2(global::Vectara.OAuthClientCredentialsAgentSecretVariant2? value) => new OAuthClientCredentialsAgentSecret(value);

        /// <summary>
        ///
        /// </summary>
        public OAuthClientCredentialsAgentSecret(
            global::Vectara.TypedAgentSecretBase? typedBase,
            global::Vectara.OAuthClientCredentialsAgentSecretVariant2? oAuthClientCredentialsAgentSecretVariant2
            )
        {
            TypedBase = typedBase;
            OAuthClientCredentialsAgentSecretVariant2 = oAuthClientCredentialsAgentSecretVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            OAuthClientCredentialsAgentSecretVariant2 as object ??
            TypedBase as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            TypedBase?.ToString() ??
            OAuthClientCredentialsAgentSecretVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsTypedBase && IsOAuthClientCredentialsAgentSecretVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.TypedAgentSecretBase, TResult>? typedBase = null,
            global::System.Func<global::Vectara.OAuthClientCredentialsAgentSecretVariant2, TResult>? oAuthClientCredentialsAgentSecretVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TypedBase is { } __value0 && typedBase != null)
            {
                return typedBase(__value0);
            }
            else if (OAuthClientCredentialsAgentSecretVariant2 is { } __value1 && oAuthClientCredentialsAgentSecretVariant2 != null)
            {
                return oAuthClientCredentialsAgentSecretVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.TypedAgentSecretBase>? typedBase = null,

            global::System.Action<global::Vectara.OAuthClientCredentialsAgentSecretVariant2>? oAuthClientCredentialsAgentSecretVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TypedBase is { } __value0)
            {
                typedBase?.Invoke(__value0);
            }
            else if (OAuthClientCredentialsAgentSecretVariant2 is { } __value1)
            {
                oAuthClientCredentialsAgentSecretVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.TypedAgentSecretBase>? typedBase = null,
            global::System.Action<global::Vectara.OAuthClientCredentialsAgentSecretVariant2>? oAuthClientCredentialsAgentSecretVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TypedBase is { } __value0)
            {
                typedBase?.Invoke(__value0);
            }
            else if (OAuthClientCredentialsAgentSecretVariant2 is { } __value1)
            {
                oAuthClientCredentialsAgentSecretVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                TypedBase,
                typeof(global::Vectara.TypedAgentSecretBase),
                OAuthClientCredentialsAgentSecretVariant2,
                typeof(global::Vectara.OAuthClientCredentialsAgentSecretVariant2),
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
        public bool Equals(OAuthClientCredentialsAgentSecret other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.TypedAgentSecretBase?>.Default.Equals(TypedBase, other.TypedBase) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.OAuthClientCredentialsAgentSecretVariant2?>.Default.Equals(OAuthClientCredentialsAgentSecretVariant2, other.OAuthClientCredentialsAgentSecretVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(OAuthClientCredentialsAgentSecret obj1, OAuthClientCredentialsAgentSecret obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<OAuthClientCredentialsAgentSecret>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(OAuthClientCredentialsAgentSecret obj1, OAuthClientCredentialsAgentSecret obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is OAuthClientCredentialsAgentSecret o && Equals(o);
        }
    }
}
