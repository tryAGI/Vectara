#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// Where a tool may send a typed secret's value or token. `allowed_urls` limits it to the listed URLs. `unrestricted` lets a tool<br/>
    /// send it to any URL it calls, so anyone who can edit the agent's tool configurations or plain secrets can choose where it goes.<br/>
    /// Like every field of a typed secret, it changes only when the secret is replaced as a whole with its plaintext. New `type`<br/>
    /// values may be added; clients should treat a `type` they do not recognize as opaque.
    /// </summary>
    public readonly partial struct AgentSecretDestinations : global::System.IEquatable<AgentSecretDestinations>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Vectara.AgentSecretDestinationsDiscriminatorType? Type { get; }

        /// <summary>
        /// A tool sends the secret only to a URL whose scheme, host and port equal those of one of `urls` and whose path is that URL's<br/>
        /// path or continues it after a `/`; any other target fails the tool call before anything is sent.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.AllowedUrlsAgentSecretDestinations? AllowedUrls { get; init; }
#else
        public global::Vectara.AllowedUrlsAgentSecretDestinations? AllowedUrls { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AllowedUrls))]
#endif
        public bool IsAllowedUrls => AllowedUrls != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAllowedUrls(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.AllowedUrlsAgentSecretDestinations? value)
        {
            value = AllowedUrls;
            return IsAllowedUrls;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.AllowedUrlsAgentSecretDestinations PickAllowedUrls() => AllowedUrls is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AllowedUrls' but the value was {ToString()}.");

        /// <summary>
        /// A tool may send the secret to any URL it calls.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.UnrestrictedAgentSecretDestinations? Unrestricted { get; init; }
#else
        public global::Vectara.UnrestrictedAgentSecretDestinations? Unrestricted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Unrestricted))]
#endif
        public bool IsUnrestricted => Unrestricted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUnrestricted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.UnrestrictedAgentSecretDestinations? value)
        {
            value = Unrestricted;
            return IsUnrestricted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.UnrestrictedAgentSecretDestinations PickUnrestricted() => Unrestricted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Unrestricted' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentSecretDestinations(global::Vectara.AllowedUrlsAgentSecretDestinations value) => new AgentSecretDestinations((global::Vectara.AllowedUrlsAgentSecretDestinations?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.AllowedUrlsAgentSecretDestinations?(AgentSecretDestinations @this) => @this.AllowedUrls;

        /// <summary>
        ///
        /// </summary>
        public AgentSecretDestinations(global::Vectara.AllowedUrlsAgentSecretDestinations? value)
        {
            AllowedUrls = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentSecretDestinations FromAllowedUrls(global::Vectara.AllowedUrlsAgentSecretDestinations? value) => new AgentSecretDestinations(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentSecretDestinations(global::Vectara.UnrestrictedAgentSecretDestinations value) => new AgentSecretDestinations((global::Vectara.UnrestrictedAgentSecretDestinations?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.UnrestrictedAgentSecretDestinations?(AgentSecretDestinations @this) => @this.Unrestricted;

        /// <summary>
        ///
        /// </summary>
        public AgentSecretDestinations(global::Vectara.UnrestrictedAgentSecretDestinations? value)
        {
            Unrestricted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentSecretDestinations FromUnrestricted(global::Vectara.UnrestrictedAgentSecretDestinations? value) => new AgentSecretDestinations(value);

        /// <summary>
        ///
        /// </summary>
        public AgentSecretDestinations(
            global::Vectara.AgentSecretDestinationsDiscriminatorType? type,
            global::Vectara.AllowedUrlsAgentSecretDestinations? allowedUrls,
            global::Vectara.UnrestrictedAgentSecretDestinations? unrestricted
            )
        {
            Type = type;

            AllowedUrls = allowedUrls;
            Unrestricted = unrestricted;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Unrestricted as object ??
            AllowedUrls as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            AllowedUrls?.ToString() ??
            Unrestricted?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAllowedUrls && !IsUnrestricted || !IsAllowedUrls && IsUnrestricted;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.AllowedUrlsAgentSecretDestinations, TResult>? allowedUrls = null,
            global::System.Func<global::Vectara.UnrestrictedAgentSecretDestinations, TResult>? unrestricted = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AllowedUrls is { } __value0 && allowedUrls != null)
            {
                return allowedUrls(__value0);
            }
            else if (Unrestricted is { } __value1 && unrestricted != null)
            {
                return unrestricted(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.AllowedUrlsAgentSecretDestinations>? allowedUrls = null,

            global::System.Action<global::Vectara.UnrestrictedAgentSecretDestinations>? unrestricted = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AllowedUrls is { } __value0)
            {
                allowedUrls?.Invoke(__value0);
            }
            else if (Unrestricted is { } __value1)
            {
                unrestricted?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.AllowedUrlsAgentSecretDestinations>? allowedUrls = null,
            global::System.Action<global::Vectara.UnrestrictedAgentSecretDestinations>? unrestricted = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AllowedUrls is { } __value0)
            {
                allowedUrls?.Invoke(__value0);
            }
            else if (Unrestricted is { } __value1)
            {
                unrestricted?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                AllowedUrls,
                typeof(global::Vectara.AllowedUrlsAgentSecretDestinations),
                Unrestricted,
                typeof(global::Vectara.UnrestrictedAgentSecretDestinations),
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
        public bool Equals(AgentSecretDestinations other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.AllowedUrlsAgentSecretDestinations?>.Default.Equals(AllowedUrls, other.AllowedUrls) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.UnrestrictedAgentSecretDestinations?>.Default.Equals(Unrestricted, other.Unrestricted)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AgentSecretDestinations obj1, AgentSecretDestinations obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AgentSecretDestinations>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AgentSecretDestinations obj1, AgentSecretDestinations obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AgentSecretDestinations o && Equals(o);
        }
    }
}
