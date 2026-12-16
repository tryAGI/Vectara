
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Where the run asks each evaluator and each of its criteria, keyed by evaluator name. Every evaluator of the setup is listed, also one the run asks nowhere.
    /// </summary>
    public sealed partial class EvaluationRunPlanEvaluators
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}