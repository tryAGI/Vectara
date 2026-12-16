#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// A single user input event in a scenario's input graph.<br/>
    /// The `type` field selects the shape: `exact` sends a verbatim message and `simulated` has the simulator improvise in character.
    /// </summary>
    public readonly partial struct ScenarioInput : global::System.IEquatable<ScenarioInput>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ScenarioInputDiscriminatorType? Type { get; }

        /// <summary>
        /// An input that sends a verbatim user message to the target, then routes via `next`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.ScenarioExactInput? Exact { get; init; }
#else
        public global::Vectara.ScenarioExactInput? Exact { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Exact))]
#endif
        public bool IsExact => Exact != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickExact(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.ScenarioExactInput? value)
        {
            value = Exact;
            return IsExact;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ScenarioExactInput PickExact() => Exact is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Exact' but the value was {ToString()}.");

        /// <summary>
        /// An input that has the simulator agent improvise a message in character from `directive`, then routes via `next`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.ScenarioSimulatedInput? Simulated { get; init; }
#else
        public global::Vectara.ScenarioSimulatedInput? Simulated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Simulated))]
#endif
        public bool IsSimulated => Simulated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSimulated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.ScenarioSimulatedInput? value)
        {
            value = Simulated;
            return IsSimulated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ScenarioSimulatedInput PickSimulated() => Simulated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Simulated' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ScenarioInput(global::Vectara.ScenarioExactInput value) => new ScenarioInput((global::Vectara.ScenarioExactInput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ScenarioExactInput?(ScenarioInput @this) => @this.Exact;

        /// <summary>
        ///
        /// </summary>
        public ScenarioInput(global::Vectara.ScenarioExactInput? value)
        {
            Exact = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ScenarioInput FromExact(global::Vectara.ScenarioExactInput? value) => new ScenarioInput(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ScenarioInput(global::Vectara.ScenarioSimulatedInput value) => new ScenarioInput((global::Vectara.ScenarioSimulatedInput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ScenarioSimulatedInput?(ScenarioInput @this) => @this.Simulated;

        /// <summary>
        ///
        /// </summary>
        public ScenarioInput(global::Vectara.ScenarioSimulatedInput? value)
        {
            Simulated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ScenarioInput FromSimulated(global::Vectara.ScenarioSimulatedInput? value) => new ScenarioInput(value);

        /// <summary>
        ///
        /// </summary>
        public ScenarioInput(
            global::Vectara.ScenarioInputDiscriminatorType? type,
            global::Vectara.ScenarioExactInput? exact,
            global::Vectara.ScenarioSimulatedInput? simulated
            )
        {
            Type = type;

            Exact = exact;
            Simulated = simulated;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Simulated as object ??
            Exact as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Exact?.ToString() ??
            Simulated?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsExact && !IsSimulated || !IsExact && IsSimulated;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.ScenarioExactInput?, TResult>? exact = null,
            global::System.Func<global::Vectara.ScenarioSimulatedInput?, TResult>? simulated = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Exact is { } __value0 && exact != null)
            {
                return exact(__value0);
            }
            else if (Simulated is { } __value1 && simulated != null)
            {
                return simulated(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.ScenarioExactInput?>? exact = null,

            global::System.Action<global::Vectara.ScenarioSimulatedInput?>? simulated = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Exact is { } __value0)
            {
                exact?.Invoke(__value0);
            }
            else if (Simulated is { } __value1)
            {
                simulated?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.ScenarioExactInput?>? exact = null,
            global::System.Action<global::Vectara.ScenarioSimulatedInput?>? simulated = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Exact is { } __value0)
            {
                exact?.Invoke(__value0);
            }
            else if (Simulated is { } __value1)
            {
                simulated?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Exact,
                typeof(global::Vectara.ScenarioExactInput),
                Simulated,
                typeof(global::Vectara.ScenarioSimulatedInput),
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
        public bool Equals(ScenarioInput other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ScenarioExactInput?>.Default.Equals(Exact, other.Exact) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ScenarioSimulatedInput?>.Default.Equals(Simulated, other.Simulated)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ScenarioInput obj1, ScenarioInput obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ScenarioInput>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ScenarioInput obj1, ScenarioInput obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ScenarioInput o && Equals(o);
        }
    }
}
