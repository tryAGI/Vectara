
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Request object for running a scenario once against a target agent.<br/>
    /// The simulation invokes the real target agent with its real tool configuration, so side effects<br/>
    /// its tools produce (escalations, tickets, refunds) fire for real, once per simulation.
    /// </summary>
    public sealed partial class CreateSimulationRequest
    {
        /// <summary>
        /// A unique key that identifies a simulation. Generated with the prefix `sim_` when the caller does not choose one.<br/>
        /// It addresses the simulation and is recorded on the two sessions the simulation drives.<br/>
        /// Example: refund_request_check
        /// </summary>
        /// <example>refund_request_check</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("simulation_key")]
        public string? SimulationKey { get; set; }

        /// <summary>
        /// A unique key that identifies a scenario. Generated from the name when the caller does not choose one.<br/>
        /// Example: upgrade_plan
        /// </summary>
        /// <example>upgrade_plan</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scenario_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ScenarioKey { get; set; }

        /// <summary>
        /// One of the two agents a simulation drives, and how the session it runs on starts.<br/>
        /// The simulation creates that session against this agent and drives it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("target_agent")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.SimulationAgentConfig TargetAgent { get; set; }

        /// <summary>
        /// One of the two agents a simulation drives, and how the session it runs on starts.<br/>
        /// The simulation creates that session against this agent and drives it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("simulator_agent")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.SimulationAgentConfig SimulatorAgent { get; set; }

        /// <summary>
        /// How long the simulation may run before it ends as `failed`.<br/>
        /// A graph that never reaches a stop would otherwise keep calling the target agent until the platform stops it.<br/>
        /// Default Value: 600<br/>
        /// Example: 900
        /// </summary>
        /// <example>900</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeout_seconds")]
        public int? TimeoutSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateSimulationRequest" /> class.
        /// </summary>
        /// <param name="scenarioKey">
        /// A unique key that identifies a scenario. Generated from the name when the caller does not choose one.<br/>
        /// Example: upgrade_plan
        /// </param>
        /// <param name="targetAgent">
        /// One of the two agents a simulation drives, and how the session it runs on starts.<br/>
        /// The simulation creates that session against this agent and drives it.
        /// </param>
        /// <param name="simulatorAgent">
        /// One of the two agents a simulation drives, and how the session it runs on starts.<br/>
        /// The simulation creates that session against this agent and drives it.
        /// </param>
        /// <param name="simulationKey">
        /// A unique key that identifies a simulation. Generated with the prefix `sim_` when the caller does not choose one.<br/>
        /// It addresses the simulation and is recorded on the two sessions the simulation drives.<br/>
        /// Example: refund_request_check
        /// </param>
        /// <param name="timeoutSeconds">
        /// How long the simulation may run before it ends as `failed`.<br/>
        /// A graph that never reaches a stop would otherwise keep calling the target agent until the platform stops it.<br/>
        /// Default Value: 600<br/>
        /// Example: 900
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateSimulationRequest(
            string scenarioKey,
            global::Vectara.SimulationAgentConfig targetAgent,
            global::Vectara.SimulationAgentConfig simulatorAgent,
            string? simulationKey,
            int? timeoutSeconds)
        {
            this.SimulationKey = simulationKey;
            this.ScenarioKey = scenarioKey ?? throw new global::System.ArgumentNullException(nameof(scenarioKey));
            this.TargetAgent = targetAgent ?? throw new global::System.ArgumentNullException(nameof(targetAgent));
            this.SimulatorAgent = simulatorAgent ?? throw new global::System.ArgumentNullException(nameof(simulatorAgent));
            this.TimeoutSeconds = timeoutSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateSimulationRequest" /> class.
        /// </summary>
        public CreateSimulationRequest()
        {
        }

    }
}