
#nullable enable

namespace Vectara
{
    /// <summary>
    /// One criterion that a run skipped on one session because of the session's answer key, and why.
    /// </summary>
    public sealed partial class EvaluationRunNotAsked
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
        /// Why it was skipped.<br/>
        /// - `missing_expected`: the answer key is missing a field of its `expected_fields`, and either the run sets `skip_missing_expected` or the scenario was edited after the run started to drop the field.<br/>
        /// - `no_answer_key`: no simulation produced the session, so it has no answer key, and the criterion lists `expected_fields`.<br/>
        /// New values may be added in later versions; clients must treat an unrecognized value as opaque.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.EvaluationRunNotAskedReasonJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.EvaluationRunNotAskedReason Reason { get; set; }

        /// <summary>
        /// The fields of its `expected_fields` that the answer key does not have. Set when `reason` is `missing_expected`, and empty otherwise.<br/>
        /// Example: [source_doc]
        /// </summary>
        /// <example>[source_doc]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("missing_fields")]
        public global::System.Collections.Generic.IList<string>? MissingFields { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunNotAsked" /> class.
        /// </summary>
        /// <param name="evaluator">
        /// The name of an evaluator, unique among the evaluators of its evaluation.<br/>
        /// Example: retrieval_grader
        /// </param>
        /// <param name="criterion">
        /// The name of a criterion, unique across every criterion of its evaluation, whichever evaluator holds it.<br/>
        /// Example: no_refund_promise
        /// </param>
        /// <param name="reason">
        /// Why it was skipped.<br/>
        /// - `missing_expected`: the answer key is missing a field of its `expected_fields`, and either the run sets `skip_missing_expected` or the scenario was edited after the run started to drop the field.<br/>
        /// - `no_answer_key`: no simulation produced the session, so it has no answer key, and the criterion lists `expected_fields`.<br/>
        /// New values may be added in later versions; clients must treat an unrecognized value as opaque.
        /// </param>
        /// <param name="missingFields">
        /// The fields of its `expected_fields` that the answer key does not have. Set when `reason` is `missing_expected`, and empty otherwise.<br/>
        /// Example: [source_doc]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationRunNotAsked(
            string evaluator,
            string criterion,
            global::Vectara.EvaluationRunNotAskedReason reason,
            global::System.Collections.Generic.IList<string>? missingFields)
        {
            this.Evaluator = evaluator ?? throw new global::System.ArgumentNullException(nameof(evaluator));
            this.Criterion = criterion ?? throw new global::System.ArgumentNullException(nameof(criterion));
            this.Reason = reason;
            this.MissingFields = missingFields;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunNotAsked" /> class.
        /// </summary>
        public EvaluationRunNotAsked()
        {
        }

    }
}