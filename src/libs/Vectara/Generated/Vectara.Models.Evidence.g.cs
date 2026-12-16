#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// What grounds an answer. New kinds may be added in later versions; clients must treat an unrecognized `type` as opaque.
    /// </summary>
    public readonly partial struct Evidence : global::System.IEquatable<Evidence>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Vectara.EvidenceDiscriminatorType? Type { get; }

        /// <summary>
        /// A session event the answer rests on, with the span of it that was quoted where one was.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.EventEvidence? Event { get; init; }
#else
        public global::Vectara.EventEvidence? Event { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Event))]
#endif
        public bool IsEvent => Event != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEvent(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.EventEvidence? value)
        {
            value = Event;
            return IsEvent;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.EventEvidence PickEvent() => Event is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Event' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Evidence(global::Vectara.EventEvidence value) => new Evidence((global::Vectara.EventEvidence?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.EventEvidence?(Evidence @this) => @this.Event;

        /// <summary>
        ///
        /// </summary>
        public Evidence(global::Vectara.EventEvidence? value)
        {
            Event = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Evidence FromEvent(global::Vectara.EventEvidence? value) => new Evidence(value);

        /// <summary>
        ///
        /// </summary>
        public Evidence(
            global::Vectara.EvidenceDiscriminatorType? type,
            global::Vectara.EventEvidence? @event
            )
        {
            Type = type;

            Event = @event;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Event as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Event?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsEvent;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.EventEvidence, TResult>? @event = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Event is { } __value0 && @event != null)
            {
                return @event(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.EventEvidence>? @event = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Event is { } __value0)
            {
                @event?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.EventEvidence>? @event = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Event is { } __value0)
            {
                @event?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Event,
                typeof(global::Vectara.EventEvidence),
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
        public bool Equals(Evidence other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.EventEvidence?>.Default.Equals(Event, other.Event)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Evidence obj1, Evidence obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Evidence>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Evidence obj1, Evidence obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Evidence o && Equals(o);
        }
    }
}
