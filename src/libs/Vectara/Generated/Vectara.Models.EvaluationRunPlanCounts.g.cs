
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Where a run asks one criterion. The four counts add up to the plan's `session_count`.
    /// </summary>
    public sealed partial class EvaluationRunPlanCounts
    {
        /// <summary>
        /// The sessions it is asked on. 0 means the run asks it nowhere.<br/>
        /// Example: 4
        /// </summary>
        /// <example>4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("asked_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int AskedCount { get; set; }

        /// <summary>
        /// The sessions its evaluator's `scenario_keys`, its own `scenario_keys` or its `skip_scenario_keys` leave out.<br/>
        /// Example: 2
        /// </summary>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("out_of_scope_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int OutOfScopeCount { get; set; }

        /// <summary>
        /// The sessions in scope where a field of its `expected_fields` is missing from the answer key, so the run skips it. Above 0 only on a run that sets `skip_missing_expected`.<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("missing_expected_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MissingExpectedCount { get; set; }

        /// <summary>
        /// The sessions in scope that no simulation produced, where it lists `expected_fields` and so is skipped. Above 0 only on a run over existing sessions.<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("no_answer_key_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int NoAnswerKeyCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunPlanCounts" /> class.
        /// </summary>
        /// <param name="askedCount">
        /// The sessions it is asked on. 0 means the run asks it nowhere.<br/>
        /// Example: 4
        /// </param>
        /// <param name="outOfScopeCount">
        /// The sessions its evaluator's `scenario_keys`, its own `scenario_keys` or its `skip_scenario_keys` leave out.<br/>
        /// Example: 2
        /// </param>
        /// <param name="missingExpectedCount">
        /// The sessions in scope where a field of its `expected_fields` is missing from the answer key, so the run skips it. Above 0 only on a run that sets `skip_missing_expected`.<br/>
        /// Example: 0
        /// </param>
        /// <param name="noAnswerKeyCount">
        /// The sessions in scope that no simulation produced, where it lists `expected_fields` and so is skipped. Above 0 only on a run over existing sessions.<br/>
        /// Example: 0
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationRunPlanCounts(
            int askedCount,
            int outOfScopeCount,
            int missingExpectedCount,
            int noAnswerKeyCount)
        {
            this.AskedCount = askedCount;
            this.OutOfScopeCount = outOfScopeCount;
            this.MissingExpectedCount = missingExpectedCount;
            this.NoAnswerKeyCount = noAnswerKeyCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunPlanCounts" /> class.
        /// </summary>
        public EvaluationRunPlanCounts()
        {
        }

    }
}