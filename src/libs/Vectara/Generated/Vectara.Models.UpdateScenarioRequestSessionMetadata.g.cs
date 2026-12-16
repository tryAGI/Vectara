
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Arbitrary metadata applied to the target agent's session on every simulation of the scenario, such as tier or locale. Unlike `expected`, it is visible to the agent under test. A simulation's own `target_agent.session_metadata` is merged over it key by key, and the simulation's value wins. Omit it to clear it. Simulations created earlier keep the session metadata they started with. At most 16 KiB. The key `__simulation__` is reserved.<br/>
    /// Example: {"tier":"gold","locale":"en-US"}
    /// </summary>
    public sealed partial class UpdateScenarioRequestSessionMetadata
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}