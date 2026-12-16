#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// A routing rule that advances to the input named by `input_name` when its `condition`<br/>
    /// holds. May target its own input (a self-edge).
    /// </summary>
    public readonly partial struct ScenarioGoto : global::System.IEquatable<ScenarioGoto>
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
        public global::Vectara.ScenarioGotoVariant2? ScenarioGotoVariant2 { get; init; }
#else
        public global::Vectara.ScenarioGotoVariant2? ScenarioGotoVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ScenarioGotoVariant2))]
#endif
        public bool IsScenarioGotoVariant2 => ScenarioGotoVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickScenarioGotoVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.ScenarioGotoVariant2? value)
        {
            value = ScenarioGotoVariant2;
            return IsScenarioGotoVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ScenarioGotoVariant2 PickScenarioGotoVariant2() => ScenarioGotoVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ScenarioGotoVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ScenarioGoto(global::Vectara.ScenarioNextBase value) => new ScenarioGoto((global::Vectara.ScenarioNextBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ScenarioNextBase?(ScenarioGoto @this) => @this.NextBase;

        /// <summary>
        ///
        /// </summary>
        public ScenarioGoto(global::Vectara.ScenarioNextBase? value)
        {
            NextBase = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ScenarioGoto FromNextBase(global::Vectara.ScenarioNextBase? value) => new ScenarioGoto(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ScenarioGoto(global::Vectara.ScenarioGotoVariant2 value) => new ScenarioGoto((global::Vectara.ScenarioGotoVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ScenarioGotoVariant2?(ScenarioGoto @this) => @this.ScenarioGotoVariant2;

        /// <summary>
        ///
        /// </summary>
        public ScenarioGoto(global::Vectara.ScenarioGotoVariant2? value)
        {
            ScenarioGotoVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ScenarioGoto FromScenarioGotoVariant2(global::Vectara.ScenarioGotoVariant2? value) => new ScenarioGoto(value);

        /// <summary>
        ///
        /// </summary>
        public ScenarioGoto(
            global::Vectara.ScenarioNextBase? nextBase,
            global::Vectara.ScenarioGotoVariant2? scenarioGotoVariant2
            )
        {
            NextBase = nextBase;
            ScenarioGotoVariant2 = scenarioGotoVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ScenarioGotoVariant2 as object ??
            NextBase as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            NextBase?.ToString() ??
            ScenarioGotoVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsNextBase && IsScenarioGotoVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.ScenarioNextBase, TResult>? nextBase = null,
            global::System.Func<global::Vectara.ScenarioGotoVariant2, TResult>? scenarioGotoVariant2 = null,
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
            else if (ScenarioGotoVariant2 is { } __value1 && scenarioGotoVariant2 != null)
            {
                return scenarioGotoVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.ScenarioNextBase>? nextBase = null,

            global::System.Action<global::Vectara.ScenarioGotoVariant2>? scenarioGotoVariant2 = null,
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
            else if (ScenarioGotoVariant2 is { } __value1)
            {
                scenarioGotoVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.ScenarioNextBase>? nextBase = null,
            global::System.Action<global::Vectara.ScenarioGotoVariant2>? scenarioGotoVariant2 = null,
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
            else if (ScenarioGotoVariant2 is { } __value1)
            {
                scenarioGotoVariant2?.Invoke(__value1);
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
                ScenarioGotoVariant2,
                typeof(global::Vectara.ScenarioGotoVariant2),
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
        public bool Equals(ScenarioGoto other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ScenarioNextBase?>.Default.Equals(NextBase, other.NextBase) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ScenarioGotoVariant2?>.Default.Equals(ScenarioGotoVariant2, other.ScenarioGotoVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ScenarioGoto obj1, ScenarioGoto obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ScenarioGoto>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ScenarioGoto obj1, ScenarioGoto obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ScenarioGoto o && Equals(o);
        }
    }
}
