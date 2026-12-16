
#nullable enable

namespace Vectara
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
    public enum SimulationFailureCode
    {
        /// <summary>
        /// the agent under test failed. The platform rejected a request to it as invalid, for example because the agent is misconfigured. Or a limit set on the agent or its model was reached. Or its own model failed. Or it refused its session, or was deleted while the simulation ran.
        /// </summary>
        AgentError,
        /// <summary>
        /// the platform itself failed. A request to an agent got no answer, or failed on the platform's side, or the platform was too busy to take it. A response interrupted by a user request or by the platform, rather than by the simulation, ends here too. So does any other unexpected failure while the simulation runs.
        /// </summary>
        Infrastructure,
        /// <summary>
        /// a quota set on the account, of tokens or of requests, was used up and refused a request to either agent.
        /// </summary>
        Quota,
        /// <summary>
        /// the simulator agent failed in one of the ways `agent_error` lists. Or it did not answer through `simulator_action`, or chose a next input the scenario does not allow. Or a `semantic` condition's `statement` or an input's `directive` failed to render as a template.
        /// </summary>
        SimulatorError,
        /// <summary>
        /// the simulation did not reach a stop within its `timeout_seconds`.
        /// </summary>
        Timeout,
        /// <summary>
        /// the agent under test called a client tool, and the simulation had no output to send it. No client is connected to a simulation, so nothing else answers the call. `tool_name` names the tool.
        /// </summary>
        UnstubbedClientTool,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SimulationFailureCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SimulationFailureCode value)
        {
            return value switch
            {
                SimulationFailureCode.AgentError => "agent_error",
                SimulationFailureCode.Infrastructure => "infrastructure",
                SimulationFailureCode.Quota => "quota",
                SimulationFailureCode.SimulatorError => "simulator_error",
                SimulationFailureCode.Timeout => "timeout",
                SimulationFailureCode.UnstubbedClientTool => "unstubbed_client_tool",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SimulationFailureCode? ToEnum(string value)
        {
            return value switch
            {
                "agent_error" => SimulationFailureCode.AgentError,
                "infrastructure" => SimulationFailureCode.Infrastructure,
                "quota" => SimulationFailureCode.Quota,
                "simulator_error" => SimulationFailureCode.SimulatorError,
                "timeout" => SimulationFailureCode.Timeout,
                "unstubbed_client_tool" => SimulationFailureCode.UnstubbedClientTool,
                _ => null,
            };
        }
    }
}