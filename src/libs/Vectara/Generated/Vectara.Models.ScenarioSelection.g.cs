#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// The clause selecting the scenarios a run plays, resolved when the run starts. New variants may be added in later versions; clients must treat an unrecognized variant as opaque.
    /// </summary>
    public readonly partial struct ScenarioSelection : global::System.IEquatable<ScenarioSelection>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ScenarioSelectionDiscriminatorType? Type { get; }

        /// <summary>
        /// Names exact scenarios to play, in play order. A run refuses a key that names no scenario. Resolved when a run starts.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.ScenarioKeysSelection? Keys { get; init; }
#else
        public global::Vectara.ScenarioKeysSelection? Keys { get; }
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
            out global::Vectara.ScenarioKeysSelection? value)
        {
            value = Keys;
            return IsKeys;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ScenarioKeysSelection PickKeys() => Keys is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Keys' but the value was {ToString()}.");

        /// <summary>
        /// Selects scenarios by a filter expression over their `metadata`. Resolved when a run starts, newest first.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.ScenarioMetadataSelection? Metadata { get; init; }
#else
        public global::Vectara.ScenarioMetadataSelection? Metadata { get; }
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
            out global::Vectara.ScenarioMetadataSelection? value)
        {
            value = Metadata;
            return IsMetadata;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ScenarioMetadataSelection PickMetadata() => Metadata is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Metadata' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ScenarioSelection(global::Vectara.ScenarioKeysSelection value) => new ScenarioSelection((global::Vectara.ScenarioKeysSelection?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ScenarioKeysSelection?(ScenarioSelection @this) => @this.Keys;

        /// <summary>
        ///
        /// </summary>
        public ScenarioSelection(global::Vectara.ScenarioKeysSelection? value)
        {
            Keys = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ScenarioSelection FromKeys(global::Vectara.ScenarioKeysSelection? value) => new ScenarioSelection(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ScenarioSelection(global::Vectara.ScenarioMetadataSelection value) => new ScenarioSelection((global::Vectara.ScenarioMetadataSelection?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ScenarioMetadataSelection?(ScenarioSelection @this) => @this.Metadata;

        /// <summary>
        ///
        /// </summary>
        public ScenarioSelection(global::Vectara.ScenarioMetadataSelection? value)
        {
            Metadata = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ScenarioSelection FromMetadata(global::Vectara.ScenarioMetadataSelection? value) => new ScenarioSelection(value);

        /// <summary>
        ///
        /// </summary>
        public ScenarioSelection(
            global::Vectara.ScenarioSelectionDiscriminatorType? type,
            global::Vectara.ScenarioKeysSelection? keys,
            global::Vectara.ScenarioMetadataSelection? metadata
            )
        {
            Type = type;

            Keys = keys;
            Metadata = metadata;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Metadata as object ??
            Keys as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Keys?.ToString() ??
            Metadata?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsKeys && !IsMetadata || !IsKeys && IsMetadata;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.ScenarioKeysSelection, TResult>? keys = null,
            global::System.Func<global::Vectara.ScenarioMetadataSelection, TResult>? metadata = null,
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

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.ScenarioKeysSelection>? keys = null,

            global::System.Action<global::Vectara.ScenarioMetadataSelection>? metadata = null,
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
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.ScenarioKeysSelection>? keys = null,
            global::System.Action<global::Vectara.ScenarioMetadataSelection>? metadata = null,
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
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Keys,
                typeof(global::Vectara.ScenarioKeysSelection),
                Metadata,
                typeof(global::Vectara.ScenarioMetadataSelection),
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
        public bool Equals(ScenarioSelection other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ScenarioKeysSelection?>.Default.Equals(Keys, other.Keys) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ScenarioMetadataSelection?>.Default.Equals(Metadata, other.Metadata)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ScenarioSelection obj1, ScenarioSelection obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ScenarioSelection>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ScenarioSelection obj1, ScenarioSelection obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ScenarioSelection o && Equals(o);
        }
    }
}
