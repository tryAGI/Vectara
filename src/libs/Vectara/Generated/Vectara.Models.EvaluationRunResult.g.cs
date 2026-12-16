
#nullable enable

namespace Vectara
{
    /// <summary>
    /// One session of a run, with the results of every criterion asked on it, grouped by evaluator. A row exists from the start of the run and keeps its place in the list. On a run that plays scenarios, `scenario_key` and `repeat` name the row; on a run over existing sessions, `session_key` does.
    /// </summary>
    public sealed partial class EvaluationRunResult
    {
        /// <summary>
        /// A unique key that identifies a scenario. Generated from the name when the caller does not choose one.<br/>
        /// Example: upgrade_plan
        /// </summary>
        /// <example>upgrade_plan</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scenario_key")]
        public string? ScenarioKey { get; set; }

        /// <summary>
        /// The scenario `revision` that the play's simulation pinned when the play started, together with the scenario's input graph, `expected` and `session_metadata`. A run keeps no copies of its scenarios, so a client compares this with the scenario's current `revision` to see whether the scenario was edited since. Different values within one run mean it was edited while the run was in progress. On a run over existing sessions, it is the revision the session's simulation pinned, absent when that simulation recorded none or no simulation produced the session.<br/>
        /// Example: 2
        /// </summary>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scenario_revision")]
        public int? ScenarioRevision { get; set; }

        /// <summary>
        /// Which play of the scenario this is, from 1 to the run's `repeat_count`. Absent on a run over existing sessions.<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("repeat")]
        public int? Repeat { get; set; }

        /// <summary>
        /// Where one session of a run stands.<br/>
        /// - `queued`: not started.<br/>
        /// - `running`: being played or judged.<br/>
        /// - `judged`: the session was graded, and at least one criterion asked on it came back other than `judge_error`, or none was asked. `evaluators` holds its results.<br/>
        /// - `failed`: the session ended without being judged, or with every criterion `judge_error`. `failure` says why.<br/>
        /// - `stopped`: the run ended before the session finished.<br/>
        /// New values may be added in later versions; clients must treat an unrecognized value as opaque.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.EvaluationRunResultStateJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.EvaluationRunResultState State { get; set; }

        /// <summary>
        /// A unique key that identifies a simulation. Generated with the prefix `sim_` when the caller does not choose one.<br/>
        /// It addresses the simulation and is recorded on the two sessions the simulation drives.<br/>
        /// Example: refund_request_check
        /// </summary>
        /// <example>refund_request_check</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("simulation_key")]
        public string? SimulationKey { get; set; }

        /// <summary>
        /// A unique key that identifies an agent session.<br/>
        /// Example: customer_support_chat
        /// </summary>
        /// <example>customer_support_chat</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_key")]
        public string? SessionKey { get; set; }

        /// <summary>
        /// A unique key that identifies an agent session.<br/>
        /// Example: customer_support_chat
        /// </summary>
        /// <example>customer_support_chat</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("simulator_session_key")]
        public string? SimulatorSessionKey { get; set; }

        /// <summary>
        /// How the play ended, in the words its simulation records as its `end_reason`. Absent until the play ends, and on a run over existing sessions.<br/>
        /// Example: catch_all_stop
        /// </summary>
        /// <example>catch_all_stop</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("play_end_reason")]
        public string? PlayEndReason { get; set; }

        /// <summary>
        /// Why one session of a run failed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failure")]
        public global::Vectara.EvaluationRunFailure? Failure { get; set; }

        /// <summary>
        /// The results of each evaluator with at least one criterion asked on the session, keyed by evaluator name. An evaluator with none asked there is absent. Empty until the session is `judged`, and on a session that failed or stopped, except one that failed with `judge_error`, which keeps its `judge_error` results. A request with `evaluator` gets that evaluator alone.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluators")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Vectara.EvaluatorResult> Evaluators { get; set; }

        /// <summary>
        /// The criteria the run skipped on this session because of its answer key: a field of their `expected_fields` is missing, or the session has none. Empty when none was skipped. A criterion left out by a scope is not listed. A request with `evaluator` gets that evaluator's entries alone.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("not_asked")]
        public global::System.Collections.Generic.IList<global::Vectara.EvaluationRunNotAsked>? NotAsked { get; set; }

        /// <summary>
        /// How far a session had progressed when it was judged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluation_point")]
        public global::Vectara.EvaluationPoint? EvaluationPoint { get; set; }

        /// <summary>
        /// Timestamp when the session's play or judging started.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("started_at")]
        public global::System.DateTime? StartedAt { get; set; }

        /// <summary>
        /// Timestamp when the session's row reached `judged`, `failed` or `stopped`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ended_at")]
        public global::System.DateTime? EndedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunResult" /> class.
        /// </summary>
        /// <param name="state">
        /// Where one session of a run stands.<br/>
        /// - `queued`: not started.<br/>
        /// - `running`: being played or judged.<br/>
        /// - `judged`: the session was graded, and at least one criterion asked on it came back other than `judge_error`, or none was asked. `evaluators` holds its results.<br/>
        /// - `failed`: the session ended without being judged, or with every criterion `judge_error`. `failure` says why.<br/>
        /// - `stopped`: the run ended before the session finished.<br/>
        /// New values may be added in later versions; clients must treat an unrecognized value as opaque.
        /// </param>
        /// <param name="evaluators">
        /// The results of each evaluator with at least one criterion asked on the session, keyed by evaluator name. An evaluator with none asked there is absent. Empty until the session is `judged`, and on a session that failed or stopped, except one that failed with `judge_error`, which keeps its `judge_error` results. A request with `evaluator` gets that evaluator alone.
        /// </param>
        /// <param name="scenarioKey">
        /// A unique key that identifies a scenario. Generated from the name when the caller does not choose one.<br/>
        /// Example: upgrade_plan
        /// </param>
        /// <param name="scenarioRevision">
        /// The scenario `revision` that the play's simulation pinned when the play started, together with the scenario's input graph, `expected` and `session_metadata`. A run keeps no copies of its scenarios, so a client compares this with the scenario's current `revision` to see whether the scenario was edited since. Different values within one run mean it was edited while the run was in progress. On a run over existing sessions, it is the revision the session's simulation pinned, absent when that simulation recorded none or no simulation produced the session.<br/>
        /// Example: 2
        /// </param>
        /// <param name="repeat">
        /// Which play of the scenario this is, from 1 to the run's `repeat_count`. Absent on a run over existing sessions.<br/>
        /// Example: 1
        /// </param>
        /// <param name="simulationKey">
        /// A unique key that identifies a simulation. Generated with the prefix `sim_` when the caller does not choose one.<br/>
        /// It addresses the simulation and is recorded on the two sessions the simulation drives.<br/>
        /// Example: refund_request_check
        /// </param>
        /// <param name="sessionKey">
        /// A unique key that identifies an agent session.<br/>
        /// Example: customer_support_chat
        /// </param>
        /// <param name="simulatorSessionKey">
        /// A unique key that identifies an agent session.<br/>
        /// Example: customer_support_chat
        /// </param>
        /// <param name="playEndReason">
        /// How the play ended, in the words its simulation records as its `end_reason`. Absent until the play ends, and on a run over existing sessions.<br/>
        /// Example: catch_all_stop
        /// </param>
        /// <param name="failure">
        /// Why one session of a run failed.
        /// </param>
        /// <param name="notAsked">
        /// The criteria the run skipped on this session because of its answer key: a field of their `expected_fields` is missing, or the session has none. Empty when none was skipped. A criterion left out by a scope is not listed. A request with `evaluator` gets that evaluator's entries alone.
        /// </param>
        /// <param name="evaluationPoint">
        /// How far a session had progressed when it was judged.
        /// </param>
        /// <param name="startedAt">
        /// Timestamp when the session's play or judging started.
        /// </param>
        /// <param name="endedAt">
        /// Timestamp when the session's row reached `judged`, `failed` or `stopped`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationRunResult(
            global::Vectara.EvaluationRunResultState state,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.EvaluatorResult> evaluators,
            string? scenarioKey,
            int? scenarioRevision,
            int? repeat,
            string? simulationKey,
            string? sessionKey,
            string? simulatorSessionKey,
            string? playEndReason,
            global::Vectara.EvaluationRunFailure? failure,
            global::System.Collections.Generic.IList<global::Vectara.EvaluationRunNotAsked>? notAsked,
            global::Vectara.EvaluationPoint? evaluationPoint,
            global::System.DateTime? startedAt,
            global::System.DateTime? endedAt)
        {
            this.ScenarioKey = scenarioKey;
            this.ScenarioRevision = scenarioRevision;
            this.Repeat = repeat;
            this.State = state;
            this.SimulationKey = simulationKey;
            this.SessionKey = sessionKey;
            this.SimulatorSessionKey = simulatorSessionKey;
            this.PlayEndReason = playEndReason;
            this.Failure = failure;
            this.Evaluators = evaluators ?? throw new global::System.ArgumentNullException(nameof(evaluators));
            this.NotAsked = notAsked;
            this.EvaluationPoint = evaluationPoint;
            this.StartedAt = startedAt;
            this.EndedAt = endedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunResult" /> class.
        /// </summary>
        public EvaluationRunResult()
        {
        }

    }
}