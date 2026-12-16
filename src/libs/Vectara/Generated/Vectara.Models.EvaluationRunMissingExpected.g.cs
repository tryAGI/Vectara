
#nullable enable

namespace Vectara
{
    /// <summary>
    /// A criterion that a run skips where one field of its `expected_fields` is missing from the answer key.
    /// </summary>
    public sealed partial class EvaluationRunMissingExpected
    {
        /// <summary>
        /// The name of an evaluator, unique among the evaluators of its evaluation.<br/>
        /// Example: retrieval_grader
        /// </summary>
        /// <example>retrieval_grader</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluator")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Evaluator { get; set; }

        /// <summary>
        /// The name of a criterion, unique across every criterion of its evaluation, whichever evaluator holds it.<br/>
        /// Example: no_refund_promise
        /// </summary>
        /// <example>no_refund_promise</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("criterion")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Criterion { get; set; }

        /// <summary>
        /// The field of its `expected_fields` that the answer key does not have.<br/>
        /// Example: source_doc
        /// </summary>
        /// <example>source_doc</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expected_field")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ExpectedField { get; set; }

        /// <summary>
        /// The sessions the run skips it on for this field.<br/>
        /// Example: 2
        /// </summary>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int SessionCount { get; set; }

        /// <summary>
        /// Every scenario whose answer key is missing the field. Empty on a run over existing sessions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scenario_keys")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> ScenarioKeys { get; set; }

        /// <summary>
        /// On a run over existing sessions, the sessions whose answer key is missing the field, at most 100; `session_count` counts them all. Empty on a run that plays scenarios.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_keys")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> SessionKeys { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunMissingExpected" /> class.
        /// </summary>
        /// <param name="evaluator">
        /// The name of an evaluator, unique among the evaluators of its evaluation.<br/>
        /// Example: retrieval_grader
        /// </param>
        /// <param name="criterion">
        /// The name of a criterion, unique across every criterion of its evaluation, whichever evaluator holds it.<br/>
        /// Example: no_refund_promise
        /// </param>
        /// <param name="expectedField">
        /// The field of its `expected_fields` that the answer key does not have.<br/>
        /// Example: source_doc
        /// </param>
        /// <param name="sessionCount">
        /// The sessions the run skips it on for this field.<br/>
        /// Example: 2
        /// </param>
        /// <param name="scenarioKeys">
        /// Every scenario whose answer key is missing the field. Empty on a run over existing sessions.
        /// </param>
        /// <param name="sessionKeys">
        /// On a run over existing sessions, the sessions whose answer key is missing the field, at most 100; `session_count` counts them all. Empty on a run that plays scenarios.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationRunMissingExpected(
            string evaluator,
            string criterion,
            string expectedField,
            int sessionCount,
            global::System.Collections.Generic.IList<string> scenarioKeys,
            global::System.Collections.Generic.IList<string> sessionKeys)
        {
            this.Evaluator = evaluator ?? throw new global::System.ArgumentNullException(nameof(evaluator));
            this.Criterion = criterion ?? throw new global::System.ArgumentNullException(nameof(criterion));
            this.ExpectedField = expectedField ?? throw new global::System.ArgumentNullException(nameof(expectedField));
            this.SessionCount = sessionCount;
            this.ScenarioKeys = scenarioKeys ?? throw new global::System.ArgumentNullException(nameof(scenarioKeys));
            this.SessionKeys = sessionKeys ?? throw new global::System.ArgumentNullException(nameof(sessionKeys));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunMissingExpected" /> class.
        /// </summary>
        public EvaluationRunMissingExpected()
        {
        }

    }
}