
#nullable enable

namespace Vectara
{
    /// <summary>
    /// The judge of each agent evaluator, keyed by evaluator name: the agent its `agent_key` names, or else the system judge, `agt_system_judge`. An agent evaluator the run asks nowhere is listed too. Empty when the evaluation has no agent evaluator.
    /// </summary>
    public sealed partial class EvaluationRunAgentsJudges
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}