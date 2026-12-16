
#nullable enable

namespace Vectara
{
    /// <summary>
    /// One agent a run uses, as it was when the run started.
    /// </summary>
    public sealed partial class EvaluationRunAgent
    {
        /// <summary>
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </summary>
        /// <example>customer_support</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentKey { get; set; }

        /// <summary>
        /// The agent's name when the run started.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// The name of the agent's model when the run started.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        /// A hash of the agent's model, instructions, steps and tool configurations when the run started, and of what each lambda tool the agent reaches runs: its code, execution limits, own tool configurations, description, description template and enabled flag, or that the tool no longer exists. For a judge, it also covers the platform's own judging instructions. A different fingerprint means one of those changed, or that the platform widened what the fingerprint covers, which changes it once without any edit; an equal one does not rule out other edits to the agent.<br/>
        /// Example: 3b9e5c0d1f2a4b68
        /// </summary>
        /// <example>3b9e5c0d1f2a4b68</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_fingerprint")]
        public string? StartFingerprint { get; set; }

        /// <summary>
        /// The same hash when the run ended, so a change to the agent during the run shows as a difference from `start_fingerprint`. Absent until the run ends, on a run cancelled before it started, and for an agent that no longer exists or could not be read when the run ends.<br/>
        /// Example: 3b9e5c0d1f2a4b68
        /// </summary>
        /// <example>3b9e5c0d1f2a4b68</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_fingerprint")]
        public string? EndFingerprint { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunAgent" /> class.
        /// </summary>
        /// <param name="agentKey">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
        /// <param name="name">
        /// The agent's name when the run started.
        /// </param>
        /// <param name="model">
        /// The name of the agent's model when the run started.
        /// </param>
        /// <param name="startFingerprint">
        /// A hash of the agent's model, instructions, steps and tool configurations when the run started, and of what each lambda tool the agent reaches runs: its code, execution limits, own tool configurations, description, description template and enabled flag, or that the tool no longer exists. For a judge, it also covers the platform's own judging instructions. A different fingerprint means one of those changed, or that the platform widened what the fingerprint covers, which changes it once without any edit; an equal one does not rule out other edits to the agent.<br/>
        /// Example: 3b9e5c0d1f2a4b68
        /// </param>
        /// <param name="endFingerprint">
        /// The same hash when the run ended, so a change to the agent during the run shows as a difference from `start_fingerprint`. Absent until the run ends, on a run cancelled before it started, and for an agent that no longer exists or could not be read when the run ends.<br/>
        /// Example: 3b9e5c0d1f2a4b68
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationRunAgent(
            string agentKey,
            string? name,
            string? model,
            string? startFingerprint,
            string? endFingerprint)
        {
            this.AgentKey = agentKey ?? throw new global::System.ArgumentNullException(nameof(agentKey));
            this.Name = name;
            this.Model = model;
            this.StartFingerprint = startFingerprint;
            this.EndFingerprint = endFingerprint;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunAgent" /> class.
        /// </summary>
        public EvaluationRunAgent()
        {
        }

    }
}