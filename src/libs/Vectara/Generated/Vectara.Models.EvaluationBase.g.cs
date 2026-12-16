
#nullable enable

namespace Vectara
{
    /// <summary>
    /// The fields of a saved evaluation that a save sets: what a run plays or grades, which evaluators answer which criteria, and how results are read together.
    /// </summary>
    public sealed partial class EvaluationBase
    {
        /// <summary>
        /// The evaluation's name, for people.<br/>
        /// Example: Billing support
        /// </summary>
        /// <example>Billing support</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// What the evaluation is for, for people.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </summary>
        /// <example>customer_support</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_key")]
        public string? AgentKey { get; set; }

        /// <summary>
        /// The clause selecting the scenarios a run plays, resolved when the run starts. New variants may be added in later versions; clients must treat an unrecognized variant as opaque.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scenarios")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.ScenarioSelectionJsonConverter))]
        public global::Vectara.ScenarioSelection? Scenarios { get; set; }

        /// <summary>
        /// The clause selecting the existing sessions a run judges. Every clause narrows the selection, so a run never judges every session of an agent. Fields inside the clause are AND; alternatives belong inside the clause, e.g. a metadata expression's own `or`. A clause selects the target sessions of earlier runs' plays like any other session of the agent under test, although `listAgentSessions` leaves them out. It never selects a run's judge session, nor a session a run's session created, such as a sub-agent's session; a key naming one is skipped like the simulator's side of a simulation. New variants may be added in later versions; clients must treat an unrecognized variant as opaque.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_filter")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.SessionFilterJsonConverter))]
        public global::Vectara.SessionFilter? SessionFilter { get; set; }

        /// <summary>
        /// The cap on the sessions `session_filter` selects, newest first. Treated as 1,000 when omitted. At most 10,000, the most sessions one run judges.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_sessions")]
        public int? MaxSessions { get; set; }

        /// <summary>
        /// How a run plays each scenario.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("simulate")]
        public global::Vectara.SimulateSettings? Simulate { get; set; }

        /// <summary>
        /// The evaluators, each a set of criteria answered the same way: by a judge agent (`agent`) or by UserFn expressions (`userfn`). Returned in the order saved, each under a name unique among the evaluators. At most 20 are of type `agent`, each with at most 25 criteria. The evaluation holds at most 500 criteria in all, under names unique across the evaluation. A save may hold no evaluator, but a run refuses an evaluation with no criterion.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluators")]
        public global::System.Collections.Generic.IList<global::Vectara.Evaluator>? Evaluators { get; set; }

        /// <summary>
        /// Optional ways to read results together, each a named set of criteria from one evaluator or several. Returned in the order saved, at most 20, each under a name unique among the aspects. Aspects never change what a run asks or records.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aspects")]
        public global::System.Collections.Generic.IList<global::Vectara.EvaluationAspect>? Aspects { get; set; }

        /// <summary>
        /// Texts every judge session shows before the questions, whichever agent evaluator it answers for. At most 20, under unique names; the texts together may not exceed 32,000 characters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("references")]
        public global::System.Collections.Generic.IList<global::Vectara.EvaluationReference>? References { get; set; }

        /// <summary>
        /// Limits on one run. A limit left out takes the platform's default, and the run records the value it used. A run plays or judges at most 10,000 sessions. A run that plans more than 1,000 sessions must have all three limits set, by the evaluation or by the run.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limits")]
        public global::Vectara.EvaluationRunLimits? Limits { get; set; }

        /// <summary>
        /// Arbitrary metadata associated with the evaluation. At most 256 KiB.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationBase" /> class.
        /// </summary>
        /// <param name="name">
        /// The evaluation's name, for people.<br/>
        /// Example: Billing support
        /// </param>
        /// <param name="description">
        /// What the evaluation is for, for people.
        /// </param>
        /// <param name="agentKey">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
        /// <param name="scenarios">
        /// The clause selecting the scenarios a run plays, resolved when the run starts. New variants may be added in later versions; clients must treat an unrecognized variant as opaque.
        /// </param>
        /// <param name="sessionFilter">
        /// The clause selecting the existing sessions a run judges. Every clause narrows the selection, so a run never judges every session of an agent. Fields inside the clause are AND; alternatives belong inside the clause, e.g. a metadata expression's own `or`. A clause selects the target sessions of earlier runs' plays like any other session of the agent under test, although `listAgentSessions` leaves them out. It never selects a run's judge session, nor a session a run's session created, such as a sub-agent's session; a key naming one is skipped like the simulator's side of a simulation. New variants may be added in later versions; clients must treat an unrecognized variant as opaque.
        /// </param>
        /// <param name="maxSessions">
        /// The cap on the sessions `session_filter` selects, newest first. Treated as 1,000 when omitted. At most 10,000, the most sessions one run judges.
        /// </param>
        /// <param name="simulate">
        /// How a run plays each scenario.
        /// </param>
        /// <param name="evaluators">
        /// The evaluators, each a set of criteria answered the same way: by a judge agent (`agent`) or by UserFn expressions (`userfn`). Returned in the order saved, each under a name unique among the evaluators. At most 20 are of type `agent`, each with at most 25 criteria. The evaluation holds at most 500 criteria in all, under names unique across the evaluation. A save may hold no evaluator, but a run refuses an evaluation with no criterion.
        /// </param>
        /// <param name="aspects">
        /// Optional ways to read results together, each a named set of criteria from one evaluator or several. Returned in the order saved, at most 20, each under a name unique among the aspects. Aspects never change what a run asks or records.
        /// </param>
        /// <param name="references">
        /// Texts every judge session shows before the questions, whichever agent evaluator it answers for. At most 20, under unique names; the texts together may not exceed 32,000 characters.
        /// </param>
        /// <param name="limits">
        /// Limits on one run. A limit left out takes the platform's default, and the run records the value it used. A run plays or judges at most 10,000 sessions. A run that plans more than 1,000 sessions must have all three limits set, by the evaluation or by the run.
        /// </param>
        /// <param name="metadata">
        /// Arbitrary metadata associated with the evaluation. At most 256 KiB.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationBase(
            string name,
            string? description,
            string? agentKey,
            global::Vectara.ScenarioSelection? scenarios,
            global::Vectara.SessionFilter? sessionFilter,
            int? maxSessions,
            global::Vectara.SimulateSettings? simulate,
            global::System.Collections.Generic.IList<global::Vectara.Evaluator>? evaluators,
            global::System.Collections.Generic.IList<global::Vectara.EvaluationAspect>? aspects,
            global::System.Collections.Generic.IList<global::Vectara.EvaluationReference>? references,
            global::Vectara.EvaluationRunLimits? limits,
            object? metadata)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.AgentKey = agentKey;
            this.Scenarios = scenarios;
            this.SessionFilter = sessionFilter;
            this.MaxSessions = maxSessions;
            this.Simulate = simulate;
            this.Evaluators = evaluators;
            this.Aspects = aspects;
            this.References = references;
            this.Limits = limits;
            this.Metadata = metadata;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationBase" /> class.
        /// </summary>
        public EvaluationBase()
        {
        }

    }
}