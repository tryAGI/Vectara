#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// A fixed value, such as an API key or a bearer token. Every write replaces the secret as a whole, so it must carry the plaintext<br/>
    /// `value`; the masked `****` a read returns is rejected with `400`.
    /// </summary>
    public readonly partial struct StaticAgentSecret : global::System.IEquatable<StaticAgentSecret>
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
        public global::Vectara.StaticAgentSecretVariant2? StaticAgentSecretVariant2 { get; init; }
#else
        public global::Vectara.StaticAgentSecretVariant2? StaticAgentSecretVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(StaticAgentSecretVariant2))]
#endif
        public bool IsStaticAgentSecretVariant2 => StaticAgentSecretVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickStaticAgentSecretVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.StaticAgentSecretVariant2? value)
        {
            value = StaticAgentSecretVariant2;
            return IsStaticAgentSecretVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.StaticAgentSecretVariant2 PickStaticAgentSecretVariant2() => StaticAgentSecretVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'StaticAgentSecretVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator StaticAgentSecret(global::Vectara.TypedAgentSecretBase value) => new StaticAgentSecret((global::Vectara.TypedAgentSecretBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.TypedAgentSecretBase?(StaticAgentSecret @this) => @this.TypedBase;

        /// <summary>
        ///
        /// </summary>
        public StaticAgentSecret(global::Vectara.TypedAgentSecretBase? value)
        {
            TypedBase = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StaticAgentSecret FromTypedBase(global::Vectara.TypedAgentSecretBase? value) => new StaticAgentSecret(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator StaticAgentSecret(global::Vectara.StaticAgentSecretVariant2 value) => new StaticAgentSecret((global::Vectara.StaticAgentSecretVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.StaticAgentSecretVariant2?(StaticAgentSecret @this) => @this.StaticAgentSecretVariant2;

        /// <summary>
        ///
        /// </summary>
        public StaticAgentSecret(global::Vectara.StaticAgentSecretVariant2? value)
        {
            StaticAgentSecretVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static StaticAgentSecret FromStaticAgentSecretVariant2(global::Vectara.StaticAgentSecretVariant2? value) => new StaticAgentSecret(value);

        /// <summary>
        ///
        /// </summary>
        public StaticAgentSecret(
            global::Vectara.TypedAgentSecretBase? typedBase,
            global::Vectara.StaticAgentSecretVariant2? staticAgentSecretVariant2
            )
        {
            TypedBase = typedBase;
            StaticAgentSecretVariant2 = staticAgentSecretVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            StaticAgentSecretVariant2 as object ??
            TypedBase as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            TypedBase?.ToString() ??
            StaticAgentSecretVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsTypedBase && IsStaticAgentSecretVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.TypedAgentSecretBase, TResult>? typedBase = null,
            global::System.Func<global::Vectara.StaticAgentSecretVariant2, TResult>? staticAgentSecretVariant2 = null,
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
            else if (StaticAgentSecretVariant2 is { } __value1 && staticAgentSecretVariant2 != null)
            {
                return staticAgentSecretVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.TypedAgentSecretBase>? typedBase = null,

            global::System.Action<global::Vectara.StaticAgentSecretVariant2>? staticAgentSecretVariant2 = null,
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
            else if (StaticAgentSecretVariant2 is { } __value1)
            {
                staticAgentSecretVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.TypedAgentSecretBase>? typedBase = null,
            global::System.Action<global::Vectara.StaticAgentSecretVariant2>? staticAgentSecretVariant2 = null,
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
            else if (StaticAgentSecretVariant2 is { } __value1)
            {
                staticAgentSecretVariant2?.Invoke(__value1);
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
                StaticAgentSecretVariant2,
                typeof(global::Vectara.StaticAgentSecretVariant2),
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
        public bool Equals(StaticAgentSecret other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.TypedAgentSecretBase?>.Default.Equals(TypedBase, other.TypedBase) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.StaticAgentSecretVariant2?>.Default.Equals(StaticAgentSecretVariant2, other.StaticAgentSecretVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(StaticAgentSecret obj1, StaticAgentSecret obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<StaticAgentSecret>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(StaticAgentSecret obj1, StaticAgentSecret obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is StaticAgentSecret o && Equals(o);
        }
    }
}
