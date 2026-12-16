#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// The clause selecting the existing sessions a run judges. Every clause narrows the selection, so a run never judges every session of an agent. Fields inside the clause are AND; alternatives belong inside the clause, e.g. a metadata expression's own `or`. A clause selects the target sessions of earlier runs' plays like any other session of the agent under test, although `listAgentSessions` leaves them out. It never selects a run's judge session, nor a session a run's session created, such as a sub-agent's session; a key naming one is skipped like the simulator's side of a simulation. New variants may be added in later versions; clients must treat an unrecognized variant as opaque.
    /// </summary>
    public readonly partial struct SessionFilter : global::System.IEquatable<SessionFilter>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Vectara.SessionFilterDiscriminatorType? Type { get; }

        /// <summary>
        /// Names exact sessions to judge. A run refuses a key that matches no live session of the agent under test. A key naming the simulator's side of a simulation, a judge session of an earlier run, or a session an earlier run's sessions created is skipped, not refused, and is never judged or counted. Resolved when a run starts, newest first, capped by `max_sessions`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.KeysFilter? Keys { get; init; }
#else
        public global::Vectara.KeysFilter? Keys { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Keys))]
#endif
        public bool IsKeys => Keys != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickKeys(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.KeysFilter? value)
        {
            value = Keys;
            return IsKeys;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.KeysFilter PickKeys() => Keys is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Keys' but the value was {ToString()}.");

        /// <summary>
        /// Selects sessions by a `listAgentSessions` metadata filter expression, optionally bounded to a creation-time window. The bounds are AND with the expression. Resolved when a run starts, newest first, capped by `max_sessions`. `created_before` is clamped to the run's start, so a session created after the run starts never joins it.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.MetadataFilter? Metadata { get; init; }
#else
        public global::Vectara.MetadataFilter? Metadata { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Metadata))]
#endif
        public bool IsMetadata => Metadata != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMetadata(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.MetadataFilter? value)
        {
            value = Metadata;
            return IsMetadata;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.MetadataFilter PickMetadata() => Metadata is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Metadata' but the value was {ToString()}.");

        /// <summary>
        /// Selects sessions by creation time alone. At least one bound is required, so a clause with `type` alone is refused. Both bounds are AND, and an inverted window is refused. Resolved when a run starts, newest first, capped by `max_sessions`. `created_before` is clamped to the run's start, so a session created after the run starts never joins it.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.DateFilter? Date { get; init; }
#else
        public global::Vectara.DateFilter? Date { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Date))]
#endif
        public bool IsDate => Date != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDate(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.DateFilter? value)
        {
            value = Date;
            return IsDate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.DateFilter PickDate() => Date is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Date' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator SessionFilter(global::Vectara.KeysFilter value) => new SessionFilter((global::Vectara.KeysFilter?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.KeysFilter?(SessionFilter @this) => @this.Keys;

        /// <summary>
        ///
        /// </summary>
        public SessionFilter(global::Vectara.KeysFilter? value)
        {
            Keys = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SessionFilter FromKeys(global::Vectara.KeysFilter? value) => new SessionFilter(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator SessionFilter(global::Vectara.MetadataFilter value) => new SessionFilter((global::Vectara.MetadataFilter?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.MetadataFilter?(SessionFilter @this) => @this.Metadata;

        /// <summary>
        ///
        /// </summary>
        public SessionFilter(global::Vectara.MetadataFilter? value)
        {
            Metadata = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SessionFilter FromMetadata(global::Vectara.MetadataFilter? value) => new SessionFilter(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator SessionFilter(global::Vectara.DateFilter value) => new SessionFilter((global::Vectara.DateFilter?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.DateFilter?(SessionFilter @this) => @this.Date;

        /// <summary>
        ///
        /// </summary>
        public SessionFilter(global::Vectara.DateFilter? value)
        {
            Date = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SessionFilter FromDate(global::Vectara.DateFilter? value) => new SessionFilter(value);

        /// <summary>
        ///
        /// </summary>
        public SessionFilter(
            global::Vectara.SessionFilterDiscriminatorType? type,
            global::Vectara.KeysFilter? keys,
            global::Vectara.MetadataFilter? metadata,
            global::Vectara.DateFilter? date
            )
        {
            Type = type;

            Keys = keys;
            Metadata = metadata;
            Date = date;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Date as object ??
            Metadata as object ??
            Keys as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Keys?.ToString() ??
            Metadata?.ToString() ??
            Date?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsKeys && !IsMetadata && !IsDate || !IsKeys && IsMetadata && !IsDate || !IsKeys && !IsMetadata && IsDate;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.KeysFilter, TResult>? keys = null,
            global::System.Func<global::Vectara.MetadataFilter, TResult>? metadata = null,
            global::System.Func<global::Vectara.DateFilter, TResult>? date = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Keys is { } __value0 && keys != null)
            {
                return keys(__value0);
            }
            else if (Metadata is { } __value1 && metadata != null)
            {
                return metadata(__value1);
            }
            else if (Date is { } __value2 && date != null)
            {
                return date(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.KeysFilter>? keys = null,

            global::System.Action<global::Vectara.MetadataFilter>? metadata = null,

            global::System.Action<global::Vectara.DateFilter>? date = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Keys is { } __value0)
            {
                keys?.Invoke(__value0);
            }
            else if (Metadata is { } __value1)
            {
                metadata?.Invoke(__value1);
            }
            else if (Date is { } __value2)
            {
                date?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.KeysFilter>? keys = null,
            global::System.Action<global::Vectara.MetadataFilter>? metadata = null,
            global::System.Action<global::Vectara.DateFilter>? date = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Keys is { } __value0)
            {
                keys?.Invoke(__value0);
            }
            else if (Metadata is { } __value1)
            {
                metadata?.Invoke(__value1);
            }
            else if (Date is { } __value2)
            {
                date?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Keys,
                typeof(global::Vectara.KeysFilter),
                Metadata,
                typeof(global::Vectara.MetadataFilter),
                Date,
                typeof(global::Vectara.DateFilter),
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
        public bool Equals(SessionFilter other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.KeysFilter?>.Default.Equals(Keys, other.Keys) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.MetadataFilter?>.Default.Equals(Metadata, other.Metadata) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.DateFilter?>.Default.Equals(Date, other.Date)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(SessionFilter obj1, SessionFilter obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<SessionFilter>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(SessionFilter obj1, SessionFilter obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is SessionFilter o && Equals(o);
        }
    }
}
