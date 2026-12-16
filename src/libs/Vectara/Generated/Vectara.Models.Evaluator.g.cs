#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// A set of criteria that a run answers the same way, discriminated by how: `agent` criteria are answered by a judge agent, and `userfn` criteria are UserFn expressions the run evaluates on its own, with no LLM call. New kinds may be added in later versions; clients must treat an unrecognized `type` as opaque.<br/>
    /// A criterion is asked on a session when all of these hold:<br/>
    /// - Its evaluator's `scenario_keys` are omitted or name the session's scenario.<br/>
    /// - Its own `scenario_keys` are omitted or name the session's scenario.<br/>
    /// - Its `skip_scenario_keys` do not name the session's scenario.<br/>
    /// - The session's answer key has every field of its `expected_fields`, as `expected_fields` describes.<br/>
    /// The evaluator decides how its criteria are answered and where they apply. It does not decide how results are read together: an evaluation's `aspects` do that, and a criterion can be read in several aspects.
    /// </summary>
    public readonly partial struct Evaluator : global::System.IEquatable<Evaluator>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Vectara.EvaluatorDiscriminatorType? Type { get; }

        /// <summary>
        /// Criteria that one agent, the judge, answers together. On each session where at least one of its criteria is asked, the evaluator gets one judge session, which answers every criterion asked there. A session where none of them is asked gets no judge session from it.<br/>
        /// For example, an evaluation has two agent evaluators: `tone_grader`, with the criteria `polite` and `no_jargon`, and `accuracy_grader`, with the criterion `right_refund`. A session where all three are asked gets two judge sessions. One answers both `tone_grader` criteria, and the other answers `right_refund`.<br/>
        /// - Each agent evaluator adds one judge session, and one more reading of the transcript, for every session it is asked on. Put questions that read the same evidence in one evaluator.<br/>
        /// - The criteria asked in one judge session can differ from session to session, as their scopes and `expected_fields` decide. The fingerprint on each result row covers the ones asked there.<br/>
        /// - An evaluation holds at most 20 agent evaluators.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.AgentEvaluator? Agent { get; init; }
#else
        public global::Vectara.AgentEvaluator? Agent { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Agent))]
#endif
        public bool IsAgent => Agent != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgent(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.AgentEvaluator? value)
        {
            value = Agent;
            return IsAgent;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.AgentEvaluator PickAgent() => Agent is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Agent' but the value was {ToString()}.");

        /// <summary>
        /// Criteria the run checks on its own, with no judge: each is a UserFn expression over the whole session, evaluated without an LLM call. Grouping checks in one evaluator, such as every check on which tools the agent called, gives them one label and one scope. Each criterion still has its own scope and `expected_fields`, so one evaluator can hold checks that apply in different scenarios.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.UserFnEvaluator? Userfn { get; init; }
#else
        public global::Vectara.UserFnEvaluator? Userfn { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Userfn))]
#endif
        public bool IsUserfn => Userfn != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserfn(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.UserFnEvaluator? value)
        {
            value = Userfn;
            return IsUserfn;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.UserFnEvaluator PickUserfn() => Userfn is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Userfn' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Evaluator(global::Vectara.AgentEvaluator value) => new Evaluator((global::Vectara.AgentEvaluator?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.AgentEvaluator?(Evaluator @this) => @this.Agent;

        /// <summary>
        ///
        /// </summary>
        public Evaluator(global::Vectara.AgentEvaluator? value)
        {
            Agent = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Evaluator FromAgent(global::Vectara.AgentEvaluator? value) => new Evaluator(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Evaluator(global::Vectara.UserFnEvaluator value) => new Evaluator((global::Vectara.UserFnEvaluator?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.UserFnEvaluator?(Evaluator @this) => @this.Userfn;

        /// <summary>
        ///
        /// </summary>
        public Evaluator(global::Vectara.UserFnEvaluator? value)
        {
            Userfn = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Evaluator FromUserfn(global::Vectara.UserFnEvaluator? value) => new Evaluator(value);

        /// <summary>
        ///
        /// </summary>
        public Evaluator(
            global::Vectara.EvaluatorDiscriminatorType? type,
            global::Vectara.AgentEvaluator? agent,
            global::Vectara.UserFnEvaluator? userfn
            )
        {
            Type = type;

            Agent = agent;
            Userfn = userfn;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Userfn as object ??
            Agent as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Agent?.ToString() ??
            Userfn?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAgent && !IsUserfn || !IsAgent && IsUserfn;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.AgentEvaluator?, TResult>? agent = null,
            global::System.Func<global::Vectara.UserFnEvaluator?, TResult>? userfn = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Agent is { } __value0 && agent != null)
            {
                return agent(__value0);
            }
            else if (Userfn is { } __value1 && userfn != null)
            {
                return userfn(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.AgentEvaluator?>? agent = null,

            global::System.Action<global::Vectara.UserFnEvaluator?>? userfn = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Agent is { } __value0)
            {
                agent?.Invoke(__value0);
            }
            else if (Userfn is { } __value1)
            {
                userfn?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.AgentEvaluator?>? agent = null,
            global::System.Action<global::Vectara.UserFnEvaluator?>? userfn = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Agent is { } __value0)
            {
                agent?.Invoke(__value0);
            }
            else if (Userfn is { } __value1)
            {
                userfn?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Agent,
                typeof(global::Vectara.AgentEvaluator),
                Userfn,
                typeof(global::Vectara.UserFnEvaluator),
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
        public bool Equals(Evaluator other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.AgentEvaluator?>.Default.Equals(Agent, other.Agent) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.UserFnEvaluator?>.Default.Equals(Userfn, other.Userfn)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Evaluator obj1, Evaluator obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Evaluator>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Evaluator obj1, Evaluator obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Evaluator o && Equals(o);
        }
    }
}
