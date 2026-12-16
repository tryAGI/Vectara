
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Arbitrary metadata applied to the session the simulation creates against this agent.<br/>
    /// Use it to set context the agent reads, such as tenant, tier, or whether the user is logged in,<br/>
    /// or to label the session so `listAgentSessions`' `metadata_filter` finds it again.<br/>
    /// On the target agent, these keys are merged over the scenario's `session_metadata` key by key, and these values win.<br/>
    /// Default Value: {}<br/>
    /// Example: {"tenant":"us","tier":"gold","logged_in":true}
    /// </summary>
    public sealed partial class SimulationAgentConfigSessionMetadata
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}