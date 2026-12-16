#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// A routing rule that ends the session when its `condition` holds. The session's end reason<br/>
    /// records the condition itself: a `deterministic` condition's `expression`, or the simulator's<br/>
    /// `reason` when a `semantic` condition fires. A catch-all `stop` records `catch_all_stop`.
    /// </summary>
    public readonly partial struct ScenarioStop : global::System.IEquatable<ScenarioStop>
    {
        /// <summary>
        /// Common fields shared by every routing rule regardless of type.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.ScenarioNextBase? NextBase { get; init; }
#else
        public global::Vectara.ScenarioNextBase? NextBase { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(NextBase))]
#endif
        public bool IsNextBase => NextBase != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickNextBase(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.ScenarioNextBase? value)
        {
            value = NextBase;
            return IsNextBase;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ScenarioNextBase PickNextBase() => NextBase is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'NextBase' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.ScenarioStopVariant2? ScenarioStopVariant2 { get; init; }
#else
        public global::Vectara.ScenarioStopVariant2? ScenarioStopVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ScenarioStopVariant2))]
#endif
        public bool IsScenarioStopVariant2 => ScenarioStopVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickScenarioStopVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.ScenarioStopVariant2? value)
        {
            value = ScenarioStopVariant2;
            return IsScenarioStopVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ScenarioStopVariant2 PickScenarioStopVariant2() => ScenarioStopVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ScenarioStopVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ScenarioStop(global::Vectara.ScenarioNextBase value) => new ScenarioStop((global::Vectara.ScenarioNextBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ScenarioNextBase?(ScenarioStop @this) => @this.NextBase;

        /// <summary>
        ///
        /// </summary>
        public ScenarioStop(global::Vectara.ScenarioNextBase? value)
        {
            NextBase = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ScenarioStop FromNextBase(global::Vectara.ScenarioNextBase? value) => new ScenarioStop(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ScenarioStop(global::Vectara.ScenarioStopVariant2 value) => new ScenarioStop((global::Vectara.ScenarioStopVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ScenarioStopVariant2?(ScenarioStop @this) => @this.ScenarioStopVariant2;

        /// <summary>
        ///
        /// </summary>
        public ScenarioStop(global::Vectara.ScenarioStopVariant2? value)
        {
            ScenarioStopVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ScenarioStop FromScenarioStopVariant2(global::Vectara.ScenarioStopVariant2? value) => new ScenarioStop(value);

        /// <summary>
        ///
        /// </summary>
        public ScenarioStop(
            global::Vectara.ScenarioNextBase? nextBase,
            global::Vectara.ScenarioStopVariant2? scenarioStopVariant2
            )
        {
            NextBase = nextBase;
            ScenarioStopVariant2 = scenarioStopVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ScenarioStopVariant2 as object ??
            NextBase as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            NextBase?.ToString() ??
            ScenarioStopVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsNextBase && IsScenarioStopVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.ScenarioNextBase, TResult>? nextBase = null,
            global::System.Func<global::Vectara.ScenarioStopVariant2, TResult>? scenarioStopVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (NextBase is { } __value0 && nextBase != null)
            {
                return nextBase(__value0);
            }
            else if (ScenarioStopVariant2 is { } __value1 && scenarioStopVariant2 != null)
            {
                return scenarioStopVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.ScenarioNextBase>? nextBase = null,

            global::System.Action<global::Vectara.ScenarioStopVariant2>? scenarioStopVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (NextBase is { } __value0)
            {
                nextBase?.Invoke(__value0);
            }
            else if (ScenarioStopVariant2 is { } __value1)
            {
                scenarioStopVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.ScenarioNextBase>? nextBase = null,
            global::System.Action<global::Vectara.ScenarioStopVariant2>? scenarioStopVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (NextBase is { } __value0)
            {
                nextBase?.Invoke(__value0);
            }
            else if (ScenarioStopVariant2 is { } __value1)
            {
                scenarioStopVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                NextBase,
                typeof(global::Vectara.ScenarioNextBase),
                ScenarioStopVariant2,
                typeof(global::Vectara.ScenarioStopVariant2),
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
        public bool Equals(ScenarioStop other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ScenarioNextBase?>.Default.Equals(NextBase, other.NextBase) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ScenarioStopVariant2?>.Default.Equals(ScenarioStopVariant2, other.ScenarioStopVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ScenarioStop obj1, ScenarioStop obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ScenarioStop>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ScenarioStop obj1, ScenarioStop obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ScenarioStop o && Equals(o);
        }
    }
}
