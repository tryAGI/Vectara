
#nullable enable

namespace Vectara
{
    /// <summary>
    /// One of the two agents a simulation drives, and how the session it runs on starts.<br/>
    /// The simulation creates that session against this agent and drives it.
    /// </summary>
    public sealed partial class SimulationAgentConfig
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
        /// Arbitrary metadata applied to the session the simulation creates against this agent.<br/>
        /// Use it to set context the agent reads, such as tenant, tier, or whether the user is logged in,<br/>
        /// or to label the session so `listAgentSessions`' `metadata_filter` finds it again.<br/>
        /// On the target agent, these keys are merged over the scenario's `session_metadata` key by key, and these values win.<br/>
        /// Default Value: {}<br/>
        /// Example: {"tenant":"us","tier":"gold","logged_in":true}
        /// </summary>
        /// <example>{"tenant":"us","tier":"gold","logged_in":true}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_metadata")]
        public object? SessionMetadata { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SimulationAgentConfig" /> class.
        /// </summary>
        /// <param name="agentKey">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
        /// <param name="sessionMetadata">
        /// Arbitrary metadata applied to the session the simulation creates against this agent.<br/>
        /// Use it to set context the agent reads, such as tenant, tier, or whether the user is logged in,<br/>
        /// or to label the session so `listAgentSessions`' `metadata_filter` finds it again.<br/>
        /// On the target agent, these keys are merged over the scenario's `session_metadata` key by key, and these values win.<br/>
        /// Default Value: {}<br/>
        /// Example: {"tenant":"us","tier":"gold","logged_in":true}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SimulationAgentConfig(
            string agentKey,
            object? sessionMetadata)
        {
            this.AgentKey = agentKey ?? throw new global::System.ArgumentNullException(nameof(agentKey));
            this.SessionMetadata = sessionMetadata;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SimulationAgentConfig" /> class.
        /// </summary>
        public SimulationAgentConfig()
        {
        }

    }
}