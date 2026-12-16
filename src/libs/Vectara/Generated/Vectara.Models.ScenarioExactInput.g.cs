#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// An input that sends a verbatim user message to the target, then routes via `next`.
    /// </summary>
    public readonly partial struct ScenarioExactInput : global::System.IEquatable<ScenarioExactInput>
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
        public global::Vectara.ScenarioExactInputVariant2? ScenarioExactInputVariant2 { get; init; }
#else
        public global::Vectara.ScenarioExactInputVariant2? ScenarioExactInputVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ScenarioExactInputVariant2))]
#endif
        public bool IsScenarioExactInputVariant2 => ScenarioExactInputVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickScenarioExactInputVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.ScenarioExactInputVariant2? value)
        {
            value = ScenarioExactInputVariant2;
            return IsScenarioExactInputVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ScenarioExactInputVariant2 PickScenarioExactInputVariant2() => ScenarioExactInputVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ScenarioExactInputVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ScenarioExactInput(global::Vectara.ScenarioInputBase value) => new ScenarioExactInput((global::Vectara.ScenarioInputBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ScenarioInputBase?(ScenarioExactInput @this) => @this.Base;

        /// <summary>
        ///
        /// </summary>
        public ScenarioExactInput(global::Vectara.ScenarioInputBase? value)
        {
            Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ScenarioExactInput FromBase(global::Vectara.ScenarioInputBase? value) => new ScenarioExactInput(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ScenarioExactInput(global::Vectara.ScenarioExactInputVariant2 value) => new ScenarioExactInput((global::Vectara.ScenarioExactInputVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ScenarioExactInputVariant2?(ScenarioExactInput @this) => @this.ScenarioExactInputVariant2;

        /// <summary>
        ///
        /// </summary>
        public ScenarioExactInput(global::Vectara.ScenarioExactInputVariant2? value)
        {
            ScenarioExactInputVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ScenarioExactInput FromScenarioExactInputVariant2(global::Vectara.ScenarioExactInputVariant2? value) => new ScenarioExactInput(value);

        /// <summary>
        ///
        /// </summary>
        public ScenarioExactInput(
            global::Vectara.ScenarioInputBase? @base,
            global::Vectara.ScenarioExactInputVariant2? scenarioExactInputVariant2
            )
        {
            Base = @base;
            ScenarioExactInputVariant2 = scenarioExactInputVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ScenarioExactInputVariant2 as object ??
            Base as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base?.ToString() ??
            ScenarioExactInputVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase && IsScenarioExactInputVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.ScenarioInputBase, TResult>? @base = null,
            global::System.Func<global::Vectara.ScenarioExactInputVariant2, TResult>? scenarioExactInputVariant2 = null,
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
            else if (ScenarioExactInputVariant2 is { } __value1 && scenarioExactInputVariant2 != null)
            {
                return scenarioExactInputVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.ScenarioInputBase>? @base = null,

            global::System.Action<global::Vectara.ScenarioExactInputVariant2>? scenarioExactInputVariant2 = null,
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
            else if (ScenarioExactInputVariant2 is { } __value1)
            {
                scenarioExactInputVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.ScenarioInputBase>? @base = null,
            global::System.Action<global::Vectara.ScenarioExactInputVariant2>? scenarioExactInputVariant2 = null,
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
            else if (ScenarioExactInputVariant2 is { } __value1)
            {
                scenarioExactInputVariant2?.Invoke(__value1);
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
                ScenarioExactInputVariant2,
                typeof(global::Vectara.ScenarioExactInputVariant2),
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
        public bool Equals(ScenarioExactInput other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ScenarioInputBase?>.Default.Equals(Base, other.Base) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ScenarioExactInputVariant2?>.Default.Equals(ScenarioExactInputVariant2, other.ScenarioExactInputVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ScenarioExactInput obj1, ScenarioExactInput obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ScenarioExactInput>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ScenarioExactInput obj1, ScenarioExactInput obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ScenarioExactInput o && Equals(o);
        }
    }
}
