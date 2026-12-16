
#nullable enable

namespace Vectara
{
    /// <summary>
    /// The agent under test, the simulator and every judge, resolved and recorded when the run started.
    /// </summary>
    public sealed partial class EvaluationRunAgents
    {
        /// <summary>
        /// One agent a run uses, as it was when the run started.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("target")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.EvaluationRunAgent Target { get; set; }

        /// <summary>
        /// One agent a run uses, as it was when the run started.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("simulator")]
        public global::Vectara.EvaluationRunAgent? Simulator { get; set; }

        /// <summary>
        /// The judge of each agent evaluator, keyed by evaluator name: the agent its `agent_key` names, or else the system judge, `agt_system_judge`. An agent evaluator the run asks nowhere is listed too. Empty when the evaluation has no agent evaluator.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("judges")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Vectara.EvaluationRunAgent> Judges { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunAgents" /> class.
        /// </summary>
        /// <param name="target">
        /// One agent a run uses, as it was when the run started.
        /// </param>
        /// <param name="judges">
        /// The judge of each agent evaluator, keyed by evaluator name: the agent its `agent_key` names, or else the system judge, `agt_system_judge`. An agent evaluator the run asks nowhere is listed too. Empty when the evaluation has no agent evaluator.
        /// </param>
        /// <param name="simulator">
        /// One agent a run uses, as it was when the run started.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationRunAgents(
            global::Vectara.EvaluationRunAgent target,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.EvaluationRunAgent> judges,
            global::Vectara.EvaluationRunAgent? simulator)
        {
            this.Target = target ?? throw new global::System.ArgumentNullException(nameof(target));
            this.Simulator = simulator;
            this.Judges = judges ?? throw new global::System.ArgumentNullException(nameof(judges));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunAgents" /> class.
        /// </summary>
        public EvaluationRunAgents()
        {
        }

    }
}