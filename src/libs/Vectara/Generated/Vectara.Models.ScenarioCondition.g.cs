#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// A condition on a routing rule. The scenario evaluates a `deterministic` condition against<br/>
    /// the target's just-completed turn without an LLM call. The simulator agent decides a<br/>
    /// `semantic` condition over the session so far.
    /// </summary>
    public readonly partial struct ScenarioCondition : global::System.IEquatable<ScenarioCondition>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ScenarioConditionDiscriminatorType? Type { get; }

        /// <summary>
        /// A deterministic condition, evaluated without an LLM call.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.ScenarioDeterministicCondition? Deterministic { get; init; }
#else
        public global::Vectara.ScenarioDeterministicCondition? Deterministic { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Deterministic))]
#endif
        public bool IsDeterministic => Deterministic != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDeterministic(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.ScenarioDeterministicCondition? value)
        {
            value = Deterministic;
            return IsDeterministic;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ScenarioDeterministicCondition PickDeterministic() => Deterministic is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Deterministic' but the value was {ToString()}.");

        /// <summary>
        /// A natural-language condition, decided by the simulator agent over the session. Suited<br/>
        /// to judgments no structured signal can express.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.ScenarioSemanticCondition? Semantic { get; init; }
#else
        public global::Vectara.ScenarioSemanticCondition? Semantic { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Semantic))]
#endif
        public bool IsSemantic => Semantic != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSemantic(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.ScenarioSemanticCondition? value)
        {
            value = Semantic;
            return IsSemantic;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ScenarioSemanticCondition PickSemantic() => Semantic is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Semantic' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ScenarioCondition(global::Vectara.ScenarioDeterministicCondition value) => new ScenarioCondition((global::Vectara.ScenarioDeterministicCondition?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ScenarioDeterministicCondition?(ScenarioCondition @this) => @this.Deterministic;

        /// <summary>
        ///
        /// </summary>
        public ScenarioCondition(global::Vectara.ScenarioDeterministicCondition? value)
        {
            Deterministic = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ScenarioCondition FromDeterministic(global::Vectara.ScenarioDeterministicCondition? value) => new ScenarioCondition(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ScenarioCondition(global::Vectara.ScenarioSemanticCondition value) => new ScenarioCondition((global::Vectara.ScenarioSemanticCondition?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ScenarioSemanticCondition?(ScenarioCondition @this) => @this.Semantic;

        /// <summary>
        ///
        /// </summary>
        public ScenarioCondition(global::Vectara.ScenarioSemanticCondition? value)
        {
            Semantic = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ScenarioCondition FromSemantic(global::Vectara.ScenarioSemanticCondition? value) => new ScenarioCondition(value);

        /// <summary>
        ///
        /// </summary>
        public ScenarioCondition(
            global::Vectara.ScenarioConditionDiscriminatorType? type,
            global::Vectara.ScenarioDeterministicCondition? deterministic,
            global::Vectara.ScenarioSemanticCondition? semantic
            )
        {
            Type = type;

            Deterministic = deterministic;
            Semantic = semantic;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Semantic as object ??
            Deterministic as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Deterministic?.ToString() ??
            Semantic?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsDeterministic && !IsSemantic || !IsDeterministic && IsSemantic;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.ScenarioDeterministicCondition, TResult>? deterministic = null,
            global::System.Func<global::Vectara.ScenarioSemanticCondition, TResult>? semantic = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Deterministic is { } __value0 && deterministic != null)
            {
                return deterministic(__value0);
            }
            else if (Semantic is { } __value1 && semantic != null)
            {
                return semantic(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.ScenarioDeterministicCondition>? deterministic = null,

            global::System.Action<global::Vectara.ScenarioSemanticCondition>? semantic = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Deterministic is { } __value0)
            {
                deterministic?.Invoke(__value0);
            }
            else if (Semantic is { } __value1)
            {
                semantic?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.ScenarioDeterministicCondition>? deterministic = null,
            global::System.Action<global::Vectara.ScenarioSemanticCondition>? semantic = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Deterministic is { } __value0)
            {
                deterministic?.Invoke(__value0);
            }
            else if (Semantic is { } __value1)
            {
                semantic?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Deterministic,
                typeof(global::Vectara.ScenarioDeterministicCondition),
                Semantic,
                typeof(global::Vectara.ScenarioSemanticCondition),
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
        public bool Equals(ScenarioCondition other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ScenarioDeterministicCondition?>.Default.Equals(Deterministic, other.Deterministic) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ScenarioSemanticCondition?>.Default.Equals(Semantic, other.Semantic)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ScenarioCondition obj1, ScenarioCondition obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ScenarioCondition>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ScenarioCondition obj1, ScenarioCondition obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ScenarioCondition o && Equals(o);
        }
    }
}
