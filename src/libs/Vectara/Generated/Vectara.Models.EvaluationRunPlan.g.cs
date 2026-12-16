
#nullable enable

namespace Vectara
{
    /// <summary>
    /// What a run set out to do, fixed when it started. A row asks the criteria that the answer key its play pinned allows. If a scenario is edited after the run starts, a later play pins the edited answer key, so its row can ask or skip criteria differently from the plan, and the plan's counts can differ from the rows. A row's `not_asked` lists what that row skipped.
    /// </summary>
    public sealed partial class EvaluationRunPlan
    {
        /// <summary>
        /// The sessions the run sets out to grade, one result row each: every scenario played `repeat_count` times, or the sessions `session_filter` selected after `max_sessions`.<br/>
        /// Example: 6
        /// </summary>
        /// <example>6</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int SessionCount { get; set; }

        /// <summary>
        /// The scenarios the run plays. Absent on a run over existing sessions.<br/>
        /// Example: 3
        /// </summary>
        /// <example>3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scenario_count")]
        public int? ScenarioCount { get; set; }

        /// <summary>
        /// The sessions `session_filter` matched before `max_sessions` capped them. Absent on a run that plays scenarios.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("matched_session_count")]
        public int? MatchedSessionCount { get; set; }

        /// <summary>
        /// The judge sessions the run creates: one for each agent evaluator on each session where at least one of its criteria is asked.<br/>
        /// Example: 10
        /// </summary>
        /// <example>10</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("judge_session_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int JudgeSessionCount { get; set; }

        /// <summary>
        /// Where the run asks each evaluator and each of its criteria, keyed by evaluator name. Every evaluator of the setup is listed, also one the run asks nowhere.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluators")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Vectara.EvaluationRunPlanEvaluator> Evaluators { get; set; }

        /// <summary>
        /// The criteria the run skips where a field of their `expected_fields` is missing from an answer key. Empty unless the run sets `skip_missing_expected`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("missing_expected")]
        public global::System.Collections.Generic.IList<global::Vectara.EvaluationRunMissingExpected>? MissingExpected { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunPlan" /> class.
        /// </summary>
        /// <param name="sessionCount">
        /// The sessions the run sets out to grade, one result row each: every scenario played `repeat_count` times, or the sessions `session_filter` selected after `max_sessions`.<br/>
        /// Example: 6
        /// </param>
        /// <param name="judgeSessionCount">
        /// The judge sessions the run creates: one for each agent evaluator on each session where at least one of its criteria is asked.<br/>
        /// Example: 10
        /// </param>
        /// <param name="evaluators">
        /// Where the run asks each evaluator and each of its criteria, keyed by evaluator name. Every evaluator of the setup is listed, also one the run asks nowhere.
        /// </param>
        /// <param name="scenarioCount">
        /// The scenarios the run plays. Absent on a run over existing sessions.<br/>
        /// Example: 3
        /// </param>
        /// <param name="matchedSessionCount">
        /// The sessions `session_filter` matched before `max_sessions` capped them. Absent on a run that plays scenarios.
        /// </param>
        /// <param name="missingExpected">
        /// The criteria the run skips where a field of their `expected_fields` is missing from an answer key. Empty unless the run sets `skip_missing_expected`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationRunPlan(
            int sessionCount,
            int judgeSessionCount,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.EvaluationRunPlanEvaluator> evaluators,
            int? scenarioCount,
            int? matchedSessionCount,
            global::System.Collections.Generic.IList<global::Vectara.EvaluationRunMissingExpected>? missingExpected)
        {
            this.SessionCount = sessionCount;
            this.ScenarioCount = scenarioCount;
            this.MatchedSessionCount = matchedSessionCount;
            this.JudgeSessionCount = judgeSessionCount;
            this.Evaluators = evaluators ?? throw new global::System.ArgumentNullException(nameof(evaluators));
            this.MissingExpected = missingExpected;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunPlan" /> class.
        /// </summary>
        public EvaluationRunPlan()
        {
        }

    }
}