
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Starts a run of the evaluation as it stands. Each field given replaces the evaluation's value for this run only.
    /// </summary>
    public sealed partial class CreateEvaluationRunRequest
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
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </summary>
        /// <example>customer_support</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_key")]
        public string? AgentKey { get; set; }

        /// <summary>
        /// How many times this run plays each scenario, in place of the evaluation's `simulate.repeat_count`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repeat_count")]
        public int? RepeatCount { get; set; }

        /// <summary>
        /// Limits on one run. A limit left out takes the platform's default, and the run records the value it used. A run plays or judges at most 10,000 sessions. A run that plans more than 1,000 sessions must have all three limits set, by the evaluation or by the run.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limits")]
        public global::Vectara.EvaluationRunLimits? Limits { get; set; }

        /// <summary>
        /// Arbitrary metadata associated with the run. It is set when the run starts and cannot be changed afterwards.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Whether the run skips a criterion where the answer key lacks one of its `expected_fields`, instead of being refused. For example, the criterion `cited_the_right_doc` lists `source_doc` in `expected_fields`, and the scenario `upgrade_plan` has no `source_doc` in its `expected`. A run that plays `upgrade_plan` and asks `cited_the_right_doc` there is refused with 400. With `skip_missing_expected` true, the run starts instead. It skips `cited_the_right_doc` on the plays of `upgrade_plan`, still asks the other criteria of its evaluator there, and asks it as usual on the other scenarios.<br/>
        /// - The run skips the criterion on each session whose answer key is missing one of its `expected_fields`. A field is missing only when the answer key does not have it.<br/>
        /// - The result rows of those sessions list the criterion under `not_asked` with reason `missing_expected`.<br/>
        /// - `plan.missing_expected` has one entry for each criterion and missing field. The entry names every scenario whose answer key is missing the field, or, on a run over existing sessions, up to 100 such sessions. Its `session_count` counts the sessions skipped for that field.<br/>
        /// - It is not needed for a session no simulation produced: such a session has no answer key, and the run skips the criteria that list `expected_fields` there with reason `no_answer_key` whatever this says.<br/>
        /// - Treated as false when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skip_missing_expected")]
        public bool? SkipMissingExpected { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateEvaluationRunRequest" /> class.
        /// </summary>
        /// <param name="key">
        /// The key you give a run, unique within its evaluation. A key is never used for a second run of the same evaluation, even after the first run ends.<br/>
        /// Example: baseline
        /// </param>
        /// <param name="agentKey">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
        /// <param name="repeatCount">
        /// How many times this run plays each scenario, in place of the evaluation's `simulate.repeat_count`.
        /// </param>
        /// <param name="limits">
        /// Limits on one run. A limit left out takes the platform's default, and the run records the value it used. A run plays or judges at most 10,000 sessions. A run that plans more than 1,000 sessions must have all three limits set, by the evaluation or by the run.
        /// </param>
        /// <param name="metadata">
        /// Arbitrary metadata associated with the run. It is set when the run starts and cannot be changed afterwards.
        /// </param>
        /// <param name="skipMissingExpected">
        /// Whether the run skips a criterion where the answer key lacks one of its `expected_fields`, instead of being refused. For example, the criterion `cited_the_right_doc` lists `source_doc` in `expected_fields`, and the scenario `upgrade_plan` has no `source_doc` in its `expected`. A run that plays `upgrade_plan` and asks `cited_the_right_doc` there is refused with 400. With `skip_missing_expected` true, the run starts instead. It skips `cited_the_right_doc` on the plays of `upgrade_plan`, still asks the other criteria of its evaluator there, and asks it as usual on the other scenarios.<br/>
        /// - The run skips the criterion on each session whose answer key is missing one of its `expected_fields`. A field is missing only when the answer key does not have it.<br/>
        /// - The result rows of those sessions list the criterion under `not_asked` with reason `missing_expected`.<br/>
        /// - `plan.missing_expected` has one entry for each criterion and missing field. The entry names every scenario whose answer key is missing the field, or, on a run over existing sessions, up to 100 such sessions. Its `session_count` counts the sessions skipped for that field.<br/>
        /// - It is not needed for a session no simulation produced: such a session has no answer key, and the run skips the criteria that list `expected_fields` there with reason `no_answer_key` whatever this says.<br/>
        /// - Treated as false when omitted.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateEvaluationRunRequest(
            string key,
            string? agentKey,
            int? repeatCount,
            global::Vectara.EvaluationRunLimits? limits,
            object? metadata,
            bool? skipMissingExpected)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.AgentKey = agentKey;
            this.RepeatCount = repeatCount;
            this.Limits = limits;
            this.Metadata = metadata;
            this.SkipMissingExpected = skipMissingExpected;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateEvaluationRunRequest" /> class.
        /// </summary>
        public CreateEvaluationRunRequest()
        {
        }

    }
}