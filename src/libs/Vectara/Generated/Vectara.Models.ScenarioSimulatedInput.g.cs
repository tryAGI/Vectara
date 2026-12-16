#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// An input that has the simulator agent improvise a message in character from `directive`, then routes via `next`.
    /// </summary>
    public readonly partial struct ScenarioSimulatedInput : global::System.IEquatable<ScenarioSimulatedInput>
    {
        /// <summary>
        /// Common fields shared by every scenario input regardless of type.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.ScenarioInputBase? Base { get; init; }
#else
        public global::Vectara.ScenarioInputBase? Base { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Base))]
#endif
        public bool IsBase => Base != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBase(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.ScenarioInputBase? value)
        {
            value = Base;
            return IsBase;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ScenarioInputBase PickBase() => Base is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Base' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.ScenarioSimulatedInputVariant2? ScenarioSimulatedInputVariant2 { get; init; }
#else
        public global::Vectara.ScenarioSimulatedInputVariant2? ScenarioSimulatedInputVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ScenarioSimulatedInputVariant2))]
#endif
        public bool IsScenarioSimulatedInputVariant2 => ScenarioSimulatedInputVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickScenarioSimulatedInputVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.ScenarioSimulatedInputVariant2? value)
        {
            value = ScenarioSimulatedInputVariant2;
            return IsScenarioSimulatedInputVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ScenarioSimulatedInputVariant2 PickScenarioSimulatedInputVariant2() => ScenarioSimulatedInputVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ScenarioSimulatedInputVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ScenarioSimulatedInput(global::Vectara.ScenarioInputBase value) => new ScenarioSimulatedInput((global::Vectara.ScenarioInputBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ScenarioInputBase?(ScenarioSimulatedInput @this) => @this.Base;

        /// <summary>
        ///
        /// </summary>
        public ScenarioSimulatedInput(global::Vectara.ScenarioInputBase? value)
        {
            Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ScenarioSimulatedInput FromBase(global::Vectara.ScenarioInputBase? value) => new ScenarioSimulatedInput(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ScenarioSimulatedInput(global::Vectara.ScenarioSimulatedInputVariant2 value) => new ScenarioSimulatedInput((global::Vectara.ScenarioSimulatedInputVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ScenarioSimulatedInputVariant2?(ScenarioSimulatedInput @this) => @this.ScenarioSimulatedInputVariant2;

        /// <summary>
        ///
        /// </summary>
        public ScenarioSimulatedInput(global::Vectara.ScenarioSimulatedInputVariant2? value)
        {
            ScenarioSimulatedInputVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ScenarioSimulatedInput FromScenarioSimulatedInputVariant2(global::Vectara.ScenarioSimulatedInputVariant2? value) => new ScenarioSimulatedInput(value);

        /// <summary>
        ///
        /// </summary>
        public ScenarioSimulatedInput(
            global::Vectara.ScenarioInputBase? @base,
            global::Vectara.ScenarioSimulatedInputVariant2? scenarioSimulatedInputVariant2
            )
        {
            Base = @base;
            ScenarioSimulatedInputVariant2 = scenarioSimulatedInputVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ScenarioSimulatedInputVariant2 as object ??
            Base as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base?.ToString() ??
            ScenarioSimulatedInputVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase && IsScenarioSimulatedInputVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.ScenarioInputBase, TResult>? @base = null,
            global::System.Func<global::Vectara.ScenarioSimulatedInputVariant2, TResult>? scenarioSimulatedInputVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Base is { } __value0 && @base != null)
            {
                return @base(__value0);
            }
            else if (ScenarioSimulatedInputVariant2 is { } __value1 && scenarioSimulatedInputVariant2 != null)
            {
                return scenarioSimulatedInputVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.ScenarioInputBase>? @base = null,

            global::System.Action<global::Vectara.ScenarioSimulatedInputVariant2>? scenarioSimulatedInputVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Base is { } __value0)
            {
                @base?.Invoke(__value0);
            }
            else if (ScenarioSimulatedInputVariant2 is { } __value1)
            {
                scenarioSimulatedInputVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.ScenarioInputBase>? @base = null,
            global::System.Action<global::Vectara.ScenarioSimulatedInputVariant2>? scenarioSimulatedInputVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Base is { } __value0)
            {
                @base?.Invoke(__value0);
            }
            else if (ScenarioSimulatedInputVariant2 is { } __value1)
            {
                scenarioSimulatedInputVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Base,
                typeof(global::Vectara.ScenarioInputBase),
                ScenarioSimulatedInputVariant2,
                typeof(global::Vectara.ScenarioSimulatedInputVariant2),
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
        public bool Equals(ScenarioSimulatedInput other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ScenarioInputBase?>.Default.Equals(Base, other.Base) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ScenarioSimulatedInputVariant2?>.Default.Equals(ScenarioSimulatedInputVariant2, other.ScenarioSimulatedInputVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ScenarioSimulatedInput obj1, ScenarioSimulatedInput obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ScenarioSimulatedInput>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ScenarioSimulatedInput obj1, ScenarioSimulatedInput obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ScenarioSimulatedInput o && Equals(o);
        }
    }
}
