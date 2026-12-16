#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// Criteria that one agent, the judge, answers together. On each session where at least one of its criteria is asked, the evaluator gets one judge session, which answers every criterion asked there. A session where none of them is asked gets no judge session from it.<br/>
    /// For example, an evaluation has two agent evaluators: `tone_grader`, with the criteria `polite` and `no_jargon`, and `accuracy_grader`, with the criterion `right_refund`. A session where all three are asked gets two judge sessions. One answers both `tone_grader` criteria, and the other answers `right_refund`.<br/>
    /// - Each agent evaluator adds one judge session, and one more reading of the transcript, for every session it is asked on. Put questions that read the same evidence in one evaluator.<br/>
    /// - The criteria asked in one judge session can differ from session to session, as their scopes and `expected_fields` decide. The fingerprint on each result row covers the ones asked there.<br/>
    /// - An evaluation holds at most 20 agent evaluators.
    /// </summary>
    public readonly partial struct AgentEvaluator : global::System.IEquatable<AgentEvaluator>
    {
        /// <summary>
        /// The fields common to every evaluator. The kind adds its criteria and how they are answered.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.EvaluatorBase? Base { get; init; }
#else
        public global::Vectara.EvaluatorBase? Base { get; }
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
            out global::Vectara.EvaluatorBase? value)
        {
            value = Base;
            return IsBase;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.EvaluatorBase PickBase() => Base is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Base' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.AgentEvaluatorVariant2? AgentEvaluatorVariant2 { get; init; }
#else
        public global::Vectara.AgentEvaluatorVariant2? AgentEvaluatorVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentEvaluatorVariant2))]
#endif
        public bool IsAgentEvaluatorVariant2 => AgentEvaluatorVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentEvaluatorVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.AgentEvaluatorVariant2? value)
        {
            value = AgentEvaluatorVariant2;
            return IsAgentEvaluatorVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.AgentEvaluatorVariant2 PickAgentEvaluatorVariant2() => AgentEvaluatorVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentEvaluatorVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentEvaluator(global::Vectara.EvaluatorBase value) => new AgentEvaluator((global::Vectara.EvaluatorBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.EvaluatorBase?(AgentEvaluator @this) => @this.Base;

        /// <summary>
        ///
        /// </summary>
        public AgentEvaluator(global::Vectara.EvaluatorBase? value)
        {
            Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentEvaluator FromBase(global::Vectara.EvaluatorBase? value) => new AgentEvaluator(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentEvaluator(global::Vectara.AgentEvaluatorVariant2 value) => new AgentEvaluator((global::Vectara.AgentEvaluatorVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.AgentEvaluatorVariant2?(AgentEvaluator @this) => @this.AgentEvaluatorVariant2;

        /// <summary>
        ///
        /// </summary>
        public AgentEvaluator(global::Vectara.AgentEvaluatorVariant2? value)
        {
            AgentEvaluatorVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentEvaluator FromAgentEvaluatorVariant2(global::Vectara.AgentEvaluatorVariant2? value) => new AgentEvaluator(value);

        /// <summary>
        ///
        /// </summary>
        public AgentEvaluator(
            global::Vectara.EvaluatorBase? @base,
            global::Vectara.AgentEvaluatorVariant2? agentEvaluatorVariant2
            )
        {
            Base = @base;
            AgentEvaluatorVariant2 = agentEvaluatorVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            AgentEvaluatorVariant2 as object ??
            Base as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base?.ToString() ??
            AgentEvaluatorVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase && IsAgentEvaluatorVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.EvaluatorBase, TResult>? @base = null,
            global::System.Func<global::Vectara.AgentEvaluatorVariant2, TResult>? agentEvaluatorVariant2 = null,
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
            else if (AgentEvaluatorVariant2 is { } __value1 && agentEvaluatorVariant2 != null)
            {
                return agentEvaluatorVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.EvaluatorBase>? @base = null,

            global::System.Action<global::Vectara.AgentEvaluatorVariant2>? agentEvaluatorVariant2 = null,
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
            else if (AgentEvaluatorVariant2 is { } __value1)
            {
                agentEvaluatorVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.EvaluatorBase>? @base = null,
            global::System.Action<global::Vectara.AgentEvaluatorVariant2>? agentEvaluatorVariant2 = null,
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
            else if (AgentEvaluatorVariant2 is { } __value1)
            {
                agentEvaluatorVariant2?.Invoke(__value1);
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
                typeof(global::Vectara.EvaluatorBase),
                AgentEvaluatorVariant2,
                typeof(global::Vectara.AgentEvaluatorVariant2),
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
        public bool Equals(AgentEvaluator other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.EvaluatorBase?>.Default.Equals(Base, other.Base) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.AgentEvaluatorVariant2?>.Default.Equals(AgentEvaluatorVariant2, other.AgentEvaluatorVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AgentEvaluator obj1, AgentEvaluator obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AgentEvaluator>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AgentEvaluator obj1, AgentEvaluator obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AgentEvaluator o && Equals(o);
        }
    }
}
