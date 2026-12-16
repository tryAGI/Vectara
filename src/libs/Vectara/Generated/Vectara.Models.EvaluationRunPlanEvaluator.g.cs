
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Where a run asks one evaluator.
    /// </summary>
    public sealed partial class EvaluationRunPlanEvaluator
    {
        /// <summary>
        /// The sessions where at least one of the evaluator's criteria is asked. For an agent evaluator, these are its judge sessions. 0 means the run asks it nowhere.<br/>
        /// Example: 4
        /// </summary>
        /// <example>4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("asked_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int AskedCount { get; set; }

        /// <summary>
        /// Where the run asks each criterion of the evaluator, keyed by criterion name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Vectara.EvaluationRunPlanCounts> Criteria { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunPlanEvaluator" /> class.
        /// </summary>
        /// <param name="askedCount">
        /// The sessions where at least one of the evaluator's criteria is asked. For an agent evaluator, these are its judge sessions. 0 means the run asks it nowhere.<br/>
        /// Example: 4
        /// </param>
        /// <param name="criteria">
        /// Where the run asks each criterion of the evaluator, keyed by criterion name.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationRunPlanEvaluator(
            int askedCount,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.EvaluationRunPlanCounts> criteria)
        {
            this.AskedCount = askedCount;
            this.Criteria = criteria ?? throw new global::System.ArgumentNullException(nameof(criteria));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunPlanEvaluator" /> class.
        /// </summary>
        public EvaluationRunPlanEvaluator()
        {
        }

    }
}