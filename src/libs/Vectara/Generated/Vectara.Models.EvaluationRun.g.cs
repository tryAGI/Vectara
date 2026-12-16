
#nullable enable

namespace Vectara
{
    /// <summary>
    /// One run of a saved evaluation: the setup it copied when it started, its fingerprint, the agents it resolved, its plan, and how far it has got. The platform plays and judges the run on its own, and `listEvaluationRunResults` reads one result row per session. The run reports what happened; it computes no pass rate.
    /// </summary>
    public sealed partial class EvaluationRun
    {
        /// <summary>
        /// The key you give a run, unique within its evaluation. A key is never used for a second run of the same evaluation, even after the first run ends.<br/>
        /// Example: baseline
        /// </summary>
        /// <example>baseline</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        /// A key that identifies an evaluation, unique within your account. When the caller does not choose one, the platform generates one from the name with the `evl_` prefix.<br/>
        /// Example: evl_billing_support_3f9a
        /// </summary>
        /// <example>evl_billing_support_3f9a</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluation_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EvaluationKey { get; set; }

        /// <summary>
        /// Where a run is in its lifecycle.<br/>
        /// - `pending`: planned, and no session has started. A run waiting for the account's capacity stays `pending` until a slot frees.<br/>
        /// - `running`: playing or judging sessions.<br/>
        /// - `stopping`: stopping its running sessions, after a cancel or for the cause `end_reason` names, until none is running. It ends `cancelled` after a cancel, and otherwise as that cause says.<br/>
        /// - `completed`: every planned session is `judged` or `failed`.<br/>
        /// - `partial`: the run stopped before every session ended. `end_reason` says why.<br/>
        /// - `cancelled`: the run was cancelled.<br/>
        /// - `error`: the run itself failed. `end_reason` says why.<br/>
        /// A run that is `completed`, `partial`, `cancelled` or `error` has ended. New values may be added in later versions; clients must treat an unrecognized value as opaque.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.EvaluationRunStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.EvaluationRunStatus Status { get; set; }

        /// <summary>
        /// Why a run stopped before every session ended, or failed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_reason")]
        public global::Vectara.EvaluationRunEndReason? EndReason { get; set; }

        /// <summary>
        /// A hash of the setup the run copied, computed when the run starts. Equal fingerprints mean the same test: the two runs copied the same setup, apart from the fields the fingerprint leaves out. Two runs of the same test can still differ in the agent they tested, in how many sessions they played or judged, and in their limits.<br/>
        /// - It covers `scenarios` or `session_filter`, `simulate.simulator_agent_key`, the evaluators with their criteria, scopes and pass rules, and the references. It names the simulator and the judges by key only: an edit to one of those agents shows in its `start_fingerprint`, under `agents.simulator` or `agents.judges`, and not here.<br/>
        /// - It leaves out the evaluation's `key`, `revision`, `name`, `description`, `metadata`, `created_at` and `updated_at`, the `label` of every evaluator and criterion, the `description` of every evaluator and `userfn` criterion, and the `aspects`, since none of them changes what a run asks.<br/>
        /// - Each result row carries the fingerprint of what produced each of its results, so results can be compared one criterion at a time even across runs whose setups differ.<br/>
        /// - It leaves out the agent under test, the number of sessions and the limits: `agent_key`, `simulate.repeat_count`, `max_sessions`, `simulate.timeout_seconds` and `limits`. The run's `agents.target`, `repeat_count`, `timeout_seconds` and `limits` record the values it used. So a run's own `agent_key`, `repeat_count` and `limits` do not change the fingerprint, and neither does `skip_missing_expected`.<br/>
        /// - It does not cover the scenarios themselves. Each result row's `scenario_revision` names the revision its play used.<br/>
        /// - Fingerprints are opaque strings. Compare them only for equality.<br/>
        /// Example: 9c4e1a7b3d5f2068
        /// </summary>
        /// <example>9c4e1a7b3d5f2068</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("setup_fingerprint")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SetupFingerprint { get; set; }

        /// <summary>
        /// The agent under test, the simulator and every judge, resolved and recorded when the run started.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agents")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.EvaluationRunAgents Agents { get; set; }

        /// <summary>
        /// How many times the run plays each scenario. Absent on a run over existing sessions.<br/>
        /// Example: 2
        /// </summary>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("repeat_count")]
        public int? RepeatCount { get; set; }

        /// <summary>
        /// How long one play may run, not counting the judging of its session. Absent on a run over existing sessions.<br/>
        /// Example: 600
        /// </summary>
        /// <example>600</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeout_seconds")]
        public int? TimeoutSeconds { get; set; }

        /// <summary>
        /// Limits on one run. A limit left out takes the platform's default, and the run records the value it used. A run plays or judges at most 10,000 sessions. A run that plans more than 1,000 sessions must have all three limits set, by the evaluation or by the run.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limits")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.EvaluationRunLimits Limits { get; set; }

        /// <summary>
        /// Whether the run skips a criterion where one of its `expected_fields` is missing from the answer key of a scenario or session it is asked on.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skip_missing_expected")]
        public bool? SkipMissingExpected { get; set; }

        /// <summary>
        /// A saved evaluation: what a run plays or grades, which evaluators answer which criteria, and how results are read together. Saving it runs nothing. `createEvaluationRun` starts a run, which copies the evaluation as it stands, so a later save never changes an existing run.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("setup")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.EvaluationJsonConverter))]
        public global::Vectara.Evaluation? Setup { get; set; }

        /// <summary>
        /// What a run set out to do, fixed when it started. A row asks the criteria that the answer key its play pinned allows. If a scenario is edited after the run starts, a later play pins the edited answer key, so its row can ask or skip criteria differently from the plan, and the plan's counts can differ from the rows. A row's `not_asked` lists what that row skipped.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("plan")]
        public global::Vectara.EvaluationRunPlan? Plan { get; set; }

        /// <summary>
        /// A run's sessions counted by state. `queued`, `running`, `judged`, `failed` and `stopped` add up to `planned`. A run that has ended has no `queued` or `running` session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("progress")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.EvaluationRunProgress Progress { get; set; }

        /// <summary>
        /// The failed sessions, counted by failure code. A code with no failed session is absent.<br/>
        /// Example: {"timeout":1}
        /// </summary>
        /// <example>{"timeout":1}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("failures")]
        public global::System.Collections.Generic.Dictionary<string, int>? Failures { get; set; }

        /// <summary>
        /// What a run has used.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        public global::Vectara.EvaluationRunUsage? Usage { get; set; }

        /// <summary>
        /// Arbitrary metadata associated with the run. It is set when the run starts and cannot be changed afterwards.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Timestamp when the run was created.<br/>
        /// Example: 2026-11-11T09:00:00Z
        /// </summary>
        /// <example>2026-11-11T09:00:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Timestamp when the run's first session started. Absent while the run is `pending`.<br/>
        /// Example: 2026-11-11T09:00:02Z
        /// </summary>
        /// <example>2026-11-11T09:00:02Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("started_at")]
        public global::System.DateTime? StartedAt { get; set; }

        /// <summary>
        /// Timestamp when the run ended. Absent until it ends.<br/>
        /// Example: 2026-11-11T09:14:12Z
        /// </summary>
        /// <example>2026-11-11T09:14:12Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ended_at")]
        public global::System.DateTime? EndedAt { get; set; }

        /// <summary>
        /// Timestamp of the last change to the run's status or progress.<br/>
        /// Example: 2026-11-11T09:14:12Z
        /// </summary>
        /// <example>2026-11-11T09:14:12Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        public global::System.DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRun" /> class.
        /// </summary>
        /// <param name="key">
        /// The key you give a run, unique within its evaluation. A key is never used for a second run of the same evaluation, even after the first run ends.<br/>
        /// Example: baseline
        /// </param>
        /// <param name="evaluationKey">
        /// A key that identifies an evaluation, unique within your account. When the caller does not choose one, the platform generates one from the name with the `evl_` prefix.<br/>
        /// Example: evl_billing_support_3f9a
        /// </param>
        /// <param name="status">
        /// Where a run is in its lifecycle.<br/>
        /// - `pending`: planned, and no session has started. A run waiting for the account's capacity stays `pending` until a slot frees.<br/>
        /// - `running`: playing or judging sessions.<br/>
        /// - `stopping`: stopping its running sessions, after a cancel or for the cause `end_reason` names, until none is running. It ends `cancelled` after a cancel, and otherwise as that cause says.<br/>
        /// - `completed`: every planned session is `judged` or `failed`.<br/>
        /// - `partial`: the run stopped before every session ended. `end_reason` says why.<br/>
        /// - `cancelled`: the run was cancelled.<br/>
        /// - `error`: the run itself failed. `end_reason` says why.<br/>
        /// A run that is `completed`, `partial`, `cancelled` or `error` has ended. New values may be added in later versions; clients must treat an unrecognized value as opaque.
        /// </param>
        /// <param name="setupFingerprint">
        /// A hash of the setup the run copied, computed when the run starts. Equal fingerprints mean the same test: the two runs copied the same setup, apart from the fields the fingerprint leaves out. Two runs of the same test can still differ in the agent they tested, in how many sessions they played or judged, and in their limits.<br/>
        /// - It covers `scenarios` or `session_filter`, `simulate.simulator_agent_key`, the evaluators with their criteria, scopes and pass rules, and the references. It names the simulator and the judges by key only: an edit to one of those agents shows in its `start_fingerprint`, under `agents.simulator` or `agents.judges`, and not here.<br/>
        /// - It leaves out the evaluation's `key`, `revision`, `name`, `description`, `metadata`, `created_at` and `updated_at`, the `label` of every evaluator and criterion, the `description` of every evaluator and `userfn` criterion, and the `aspects`, since none of them changes what a run asks.<br/>
        /// - Each result row carries the fingerprint of what produced each of its results, so results can be compared one criterion at a time even across runs whose setups differ.<br/>
        /// - It leaves out the agent under test, the number of sessions and the limits: `agent_key`, `simulate.repeat_count`, `max_sessions`, `simulate.timeout_seconds` and `limits`. The run's `agents.target`, `repeat_count`, `timeout_seconds` and `limits` record the values it used. So a run's own `agent_key`, `repeat_count` and `limits` do not change the fingerprint, and neither does `skip_missing_expected`.<br/>
        /// - It does not cover the scenarios themselves. Each result row's `scenario_revision` names the revision its play used.<br/>
        /// - Fingerprints are opaque strings. Compare them only for equality.<br/>
        /// Example: 9c4e1a7b3d5f2068
        /// </param>
        /// <param name="agents">
        /// The agent under test, the simulator and every judge, resolved and recorded when the run started.
        /// </param>
        /// <param name="limits">
        /// Limits on one run. A limit left out takes the platform's default, and the run records the value it used. A run plays or judges at most 10,000 sessions. A run that plans more than 1,000 sessions must have all three limits set, by the evaluation or by the run.
        /// </param>
        /// <param name="progress">
        /// A run's sessions counted by state. `queued`, `running`, `judged`, `failed` and `stopped` add up to `planned`. A run that has ended has no `queued` or `running` session.
        /// </param>
        /// <param name="createdAt">
        /// Timestamp when the run was created.<br/>
        /// Example: 2026-11-11T09:00:00Z
        /// </param>
        /// <param name="endReason">
        /// Why a run stopped before every session ended, or failed.
        /// </param>
        /// <param name="repeatCount">
        /// How many times the run plays each scenario. Absent on a run over existing sessions.<br/>
        /// Example: 2
        /// </param>
        /// <param name="timeoutSeconds">
        /// How long one play may run, not counting the judging of its session. Absent on a run over existing sessions.<br/>
        /// Example: 600
        /// </param>
        /// <param name="skipMissingExpected">
        /// Whether the run skips a criterion where one of its `expected_fields` is missing from the answer key of a scenario or session it is asked on.
        /// </param>
        /// <param name="setup">
        /// A saved evaluation: what a run plays or grades, which evaluators answer which criteria, and how results are read together. Saving it runs nothing. `createEvaluationRun` starts a run, which copies the evaluation as it stands, so a later save never changes an existing run.
        /// </param>
        /// <param name="plan">
        /// What a run set out to do, fixed when it started. A row asks the criteria that the answer key its play pinned allows. If a scenario is edited after the run starts, a later play pins the edited answer key, so its row can ask or skip criteria differently from the plan, and the plan's counts can differ from the rows. A row's `not_asked` lists what that row skipped.
        /// </param>
        /// <param name="failures">
        /// The failed sessions, counted by failure code. A code with no failed session is absent.<br/>
        /// Example: {"timeout":1}
        /// </param>
        /// <param name="usage">
        /// What a run has used.
        /// </param>
        /// <param name="metadata">
        /// Arbitrary metadata associated with the run. It is set when the run starts and cannot be changed afterwards.
        /// </param>
        /// <param name="startedAt">
        /// Timestamp when the run's first session started. Absent while the run is `pending`.<br/>
        /// Example: 2026-11-11T09:00:02Z
        /// </param>
        /// <param name="endedAt">
        /// Timestamp when the run ended. Absent until it ends.<br/>
        /// Example: 2026-11-11T09:14:12Z
        /// </param>
        /// <param name="updatedAt">
        /// Timestamp of the last change to the run's status or progress.<br/>
        /// Example: 2026-11-11T09:14:12Z
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationRun(
            string key,
            string evaluationKey,
            global::Vectara.EvaluationRunStatus status,
            string setupFingerprint,
            global::Vectara.EvaluationRunAgents agents,
            global::Vectara.EvaluationRunLimits limits,
            global::Vectara.EvaluationRunProgress progress,
            global::System.DateTime createdAt,
            global::Vectara.EvaluationRunEndReason? endReason,
            int? repeatCount,
            int? timeoutSeconds,
            bool? skipMissingExpected,
            global::Vectara.Evaluation? setup,
            global::Vectara.EvaluationRunPlan? plan,
            global::System.Collections.Generic.Dictionary<string, int>? failures,
            global::Vectara.EvaluationRunUsage? usage,
            object? metadata,
            global::System.DateTime? startedAt,
            global::System.DateTime? endedAt,
            global::System.DateTime? updatedAt)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.EvaluationKey = evaluationKey ?? throw new global::System.ArgumentNullException(nameof(evaluationKey));
            this.Status = status;
            this.EndReason = endReason;
            this.SetupFingerprint = setupFingerprint ?? throw new global::System.ArgumentNullException(nameof(setupFingerprint));
            this.Agents = agents ?? throw new global::System.ArgumentNullException(nameof(agents));
            this.RepeatCount = repeatCount;
            this.TimeoutSeconds = timeoutSeconds;
            this.Limits = limits ?? throw new global::System.ArgumentNullException(nameof(limits));
            this.SkipMissingExpected = skipMissingExpected;
            this.Setup = setup;
            this.Plan = plan;
            this.Progress = progress ?? throw new global::System.ArgumentNullException(nameof(progress));
            this.Failures = failures;
            this.Usage = usage;
            this.Metadata = metadata;
            this.CreatedAt = createdAt;
            this.StartedAt = startedAt;
            this.EndedAt = endedAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRun" /> class.
        /// </summary>
        public EvaluationRun()
        {
        }

    }
}