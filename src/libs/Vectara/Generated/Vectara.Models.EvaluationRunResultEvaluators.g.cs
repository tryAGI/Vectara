
#nullable enable

namespace Vectara
{
    /// <summary>
    /// The results of each evaluator with at least one criterion asked on the session, keyed by evaluator name. An evaluator with none asked there is absent. Empty until the session is `judged`, and on a session that failed or stopped, except one that failed with `judge_error`, which keeps its `judge_error` results. A request with `evaluator` gets that evaluator alone.
    /// </summary>
    public sealed partial class EvaluationRunResultEvaluators
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}