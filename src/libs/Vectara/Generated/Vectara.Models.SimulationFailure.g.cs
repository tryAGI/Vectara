
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Why a simulation failed, in a form a caller can act on.<br/>
    /// The sentence for a person stays in the simulation's `end_reason`.
    /// </summary>
    public sealed partial class SimulationFailure
    {
        /// <summary>
        /// The machine-readable cause.<br/>
        /// - `agent_error`: the agent under test failed. The platform rejected a request to it as invalid, for example because the agent is misconfigured. Or a limit set on the agent or its model was reached. Or its own model failed. Or it refused its session, or was deleted while the simulation ran.<br/>
        /// - `simulator_error`: the simulator agent failed in one of the ways `agent_error` lists. Or it did not answer through `simulator_action`, or chose a next input the scenario does not allow. Or a `semantic` condition's `statement` or an input's `directive` failed to render as a template.<br/>
        /// - `timeout`: the simulation did not reach a stop within its `timeout_seconds`.<br/>
        /// - `unstubbed_client_tool`: the agent under test called a client tool, and the simulation had no output to send it. No client is connected to a simulation, so nothing else answers the call. `tool_name` names the tool.<br/>
        /// - `quota`: a quota set on the account, of tokens or of requests, was used up and refused a request to either agent.<br/>
        /// - `infrastructure`: the platform itself failed. A request to an agent got no answer, or failed on the platform's side, or the platform was too busy to take it. A response interrupted by a user request or by the platform, rather than by the simulation, ends here too. So does any other unexpected failure while the simulation runs.<br/>
        /// New values may be added in later versions. Clients must treat an unrecognized value as opaque.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.SimulationFailureCodeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.SimulationFailureCode Code { get; set; }

        /// <summary>
        /// The client tool that got no answer. Present when `code` is `unstubbed_client_tool`.<br/>
        /// Example: lookup_order
        /// </summary>
        /// <example>lookup_order</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_name")]
        public string? ToolName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SimulationFailure" /> class.
        /// </summary>
        /// <param name="code">
        /// The machine-readable cause.<br/>
        /// - `agent_error`: the agent under test failed. The platform rejected a request to it as invalid, for example because the agent is misconfigured. Or a limit set on the agent or its model was reached. Or its own model failed. Or it refused its session, or was deleted while the simulation ran.<br/>
        /// - `simulator_error`: the simulator agent failed in one of the ways `agent_error` lists. Or it did not answer through `simulator_action`, or chose a next input the scenario does not allow. Or a `semantic` condition's `statement` or an input's `directive` failed to render as a template.<br/>
        /// - `timeout`: the simulation did not reach a stop within its `timeout_seconds`.<br/>
        /// - `unstubbed_client_tool`: the agent under test called a client tool, and the simulation had no output to send it. No client is connected to a simulation, so nothing else answers the call. `tool_name` names the tool.<br/>
        /// - `quota`: a quota set on the account, of tokens or of requests, was used up and refused a request to either agent.<br/>
        /// - `infrastructure`: the platform itself failed. A request to an agent got no answer, or failed on the platform's side, or the platform was too busy to take it. A response interrupted by a user request or by the platform, rather than by the simulation, ends here too. So does any other unexpected failure while the simulation runs.<br/>
        /// New values may be added in later versions. Clients must treat an unrecognized value as opaque.
        /// </param>
        /// <param name="toolName">
        /// The client tool that got no answer. Present when `code` is `unstubbed_client_tool`.<br/>
        /// Example: lookup_order
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SimulationFailure(
            global::Vectara.SimulationFailureCode code,
            string? toolName)
        {
            this.Code = code;
            this.ToolName = toolName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SimulationFailure" /> class.
        /// </summary>
        public SimulationFailure()
        {
        }

    }
}