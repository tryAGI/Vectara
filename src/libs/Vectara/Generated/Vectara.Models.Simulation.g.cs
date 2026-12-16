
#nullable enable

namespace Vectara
{
    /// <summary>
    /// One run of a scenario: what it ran, the two sessions it drives, and how far it has got.<br/>
    /// A simulation plays the scenario as it stood when the simulation was created, at the revision in `scenario_revision`.<br/>
    /// Later updates and deletes of the scenario do not change what it plays.<br/>
    /// A simulation is `pending` from the moment it is created until it has opened both of its sessions, then `running`.<br/>
    /// It can also end `failed` or `cancelled` while `pending`, before it has opened both sessions.<br/>
    /// It is rewritten each time the target agent answers an input, until it ends. `getSimulation` reads one, `listSimulations` reads a scenario's.<br/>
    /// A simulation can stop making progress without ending, and then stays `pending` or `running`.<br/>
    /// `cancelSimulation` ends such a simulation as `cancelled` at once.<br/>
    /// An evaluation run plays each scenario as a simulation of its own, which the play's result row names in `simulation_key`.<br/>
    /// `listSimulations` lists a run's simulations, and `getSimulation` reads them, like any other.<br/>
    /// Each session is reachable through `target_session_key` or `simulator_session_key` once the simulation has opened it.<br/>
    /// A simulation that ended before opening a session names none for that side.<br/>
    /// Each of those sessions carries the run tag under the metadata key `__simulation__`. The tag is an object with exactly three fields: `simulation_key`, the simulation this session belongs to; `scenario_key`, the scenario it ran; and `role`, either `target` or `simulator`, saying which side the session plays.<br/>
    /// The tag carries nothing else. The answer key the run is graded against is on the simulation, in `expected`, and is never written onto a session: a session's metadata is readable by the agent running on it.<br/>
    /// The tag is there for whoever reads the session. Evaluations find a session's simulation through the simulation itself, not through the tag.<br/>
    /// Deleting the target session deletes the simulation with it. Deleting the scenario does not: a<br/>
    /// simulation says what it ran even after the scenario is gone.
    /// </summary>
    public sealed partial class Simulation
    {
        /// <summary>
        /// A unique key that identifies a simulation. Generated with the prefix `sim_` when the caller does not choose one.<br/>
        /// It addresses the simulation and is recorded on the two sessions the simulation drives.<br/>
        /// Example: refund_request_check
        /// </summary>
        /// <example>refund_request_check</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("simulation_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SimulationKey { get; set; }

        /// <summary>
        /// A unique key that identifies a scenario. Generated from the name when the caller does not choose one.<br/>
        /// Example: upgrade_plan
        /// </summary>
        /// <example>upgrade_plan</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scenario_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ScenarioKey { get; set; }

        /// <summary>
        /// The `revision` of the scenario that the simulation plays, read when the simulation was created. The simulation plays the `inputs` of that revision, even after the scenario is updated or deleted. A scenario created with the key of a deleted scenario continues from the deleted scenario's last revision, so `scenario_key` and `scenario_revision` always name the version the simulation played.<br/>
        /// Included only in responses<br/>
        /// Example: 3
        /// </summary>
        /// <example>3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scenario_revision")]
        public int? ScenarioRevision { get; set; }

        /// <summary>
        /// How a simulation stands.<br/>
        /// - `pending`: the simulation is accepted and has not opened its two sessions yet.<br/>
        /// - `running`: the simulation is driving its sessions.<br/>
        /// - `completed`: the graph reached a stop.<br/>
        /// - `cancelled`: the simulation was cancelled before it reached one.<br/>
        /// - `failed`: the simulation stopped without reaching a stop. `end_reason` names why.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.SimulationStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.SimulationStatus Status { get; set; }

        /// <summary>
        /// The inputs the simulation has walked through the scenario's graph, in order, the first being<br/>
        /// the scenario's `first_input_name`. Empty until the target agent has answered the first input.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vectara.SimulationPathStep> Path { get; set; }

        /// <summary>
        /// Why the simulation stopped, absent while it is `pending` or `running`.<br/>
        /// A `completed` simulation names the stop it reached; a `failed` or `cancelled` one names what stopped it.<br/>
        /// A stop reached on a `semantic` condition names it in the simulator's own words.<br/>
        /// Example: timeout: the simulation did not reach a stop within 600 seconds
        /// </summary>
        /// <example>timeout: the simulation did not reach a stop within 600 seconds</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_reason")]
        public string? EndReason { get; set; }

        /// <summary>
        /// Why a simulation failed, in a form a caller can act on.<br/>
        /// The sentence for a person stays in the simulation's `end_reason`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failure")]
        public global::Vectara.SimulationFailure? Failure { get; set; }

        /// <summary>
        /// The timeout the simulation was created with.<br/>
        /// Example: 900
        /// </summary>
        /// <example>900</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeout_seconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int TimeoutSeconds { get; set; }

        /// <summary>
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </summary>
        /// <example>customer_support</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("target_agent_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TargetAgentKey { get; set; }

        /// <summary>
        /// A unique key that identifies an agent session.<br/>
        /// Example: customer_support_chat
        /// </summary>
        /// <example>customer_support_chat</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("target_session_key")]
        public string? TargetSessionKey { get; set; }

        /// <summary>
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </summary>
        /// <example>customer_support</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("simulator_agent_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SimulatorAgentKey { get; set; }

        /// <summary>
        /// A unique key that identifies an agent session.<br/>
        /// Example: customer_support_chat
        /// </summary>
        /// <example>customer_support_chat</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("simulator_session_key")]
        public string? SimulatorSessionKey { get; set; }

        /// <summary>
        /// The scenario's `expected` as it stood when the simulation was created, so a later edit of the scenario does not change what this run is graded against.<br/>
        /// Empty when the scenario carried no answer key.<br/>
        /// Included only in responses<br/>
        /// Example: {"tool":"upgrade_subscription","answer":"The plan is now annual."}
        /// </summary>
        /// <example>{"tool":"upgrade_subscription","answer":"The plan is now annual."}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expected")]
        public object? Expected { get; set; }

        /// <summary>
        /// Timestamp when the simulation was created.<br/>
        /// Example: 2026-05-26T14:00:00Z
        /// </summary>
        /// <example>2026-05-26T14:00:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Timestamp of the last status or path write.<br/>
        /// Example: 2026-05-26T14:00:00Z
        /// </summary>
        /// <example>2026-05-26T14:00:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        public global::System.DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Simulation" /> class.
        /// </summary>
        /// <param name="simulationKey">
        /// A unique key that identifies a simulation. Generated with the prefix `sim_` when the caller does not choose one.<br/>
        /// It addresses the simulation and is recorded on the two sessions the simulation drives.<br/>
        /// Example: refund_request_check
        /// </param>
        /// <param name="scenarioKey">
        /// A unique key that identifies a scenario. Generated from the name when the caller does not choose one.<br/>
        /// Example: upgrade_plan
        /// </param>
        /// <param name="status">
        /// How a simulation stands.<br/>
        /// - `pending`: the simulation is accepted and has not opened its two sessions yet.<br/>
        /// - `running`: the simulation is driving its sessions.<br/>
        /// - `completed`: the graph reached a stop.<br/>
        /// - `cancelled`: the simulation was cancelled before it reached one.<br/>
        /// - `failed`: the simulation stopped without reaching a stop. `end_reason` names why.
        /// </param>
        /// <param name="path">
        /// The inputs the simulation has walked through the scenario's graph, in order, the first being<br/>
        /// the scenario's `first_input_name`. Empty until the target agent has answered the first input.
        /// </param>
        /// <param name="timeoutSeconds">
        /// The timeout the simulation was created with.<br/>
        /// Example: 900
        /// </param>
        /// <param name="targetAgentKey">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
        /// <param name="simulatorAgentKey">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
        /// <param name="createdAt">
        /// Timestamp when the simulation was created.<br/>
        /// Example: 2026-05-26T14:00:00Z
        /// </param>
        /// <param name="scenarioRevision">
        /// The `revision` of the scenario that the simulation plays, read when the simulation was created. The simulation plays the `inputs` of that revision, even after the scenario is updated or deleted. A scenario created with the key of a deleted scenario continues from the deleted scenario's last revision, so `scenario_key` and `scenario_revision` always name the version the simulation played.<br/>
        /// Included only in responses<br/>
        /// Example: 3
        /// </param>
        /// <param name="endReason">
        /// Why the simulation stopped, absent while it is `pending` or `running`.<br/>
        /// A `completed` simulation names the stop it reached; a `failed` or `cancelled` one names what stopped it.<br/>
        /// A stop reached on a `semantic` condition names it in the simulator's own words.<br/>
        /// Example: timeout: the simulation did not reach a stop within 600 seconds
        /// </param>
        /// <param name="failure">
        /// Why a simulation failed, in a form a caller can act on.<br/>
        /// The sentence for a person stays in the simulation's `end_reason`.
        /// </param>
        /// <param name="targetSessionKey">
        /// A unique key that identifies an agent session.<br/>
        /// Example: customer_support_chat
        /// </param>
        /// <param name="simulatorSessionKey">
        /// A unique key that identifies an agent session.<br/>
        /// Example: customer_support_chat
        /// </param>
        /// <param name="expected">
        /// The scenario's `expected` as it stood when the simulation was created, so a later edit of the scenario does not change what this run is graded against.<br/>
        /// Empty when the scenario carried no answer key.<br/>
        /// Included only in responses<br/>
        /// Example: {"tool":"upgrade_subscription","answer":"The plan is now annual."}
        /// </param>
        /// <param name="updatedAt">
        /// Timestamp of the last status or path write.<br/>
        /// Example: 2026-05-26T14:00:00Z
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Simulation(
            string simulationKey,
            string scenarioKey,
            global::Vectara.SimulationStatus status,
            global::System.Collections.Generic.IList<global::Vectara.SimulationPathStep> path,
            int timeoutSeconds,
            string targetAgentKey,
            string simulatorAgentKey,
            global::System.DateTime createdAt,
            int? scenarioRevision,
            string? endReason,
            global::Vectara.SimulationFailure? failure,
            string? targetSessionKey,
            string? simulatorSessionKey,
            object? expected,
            global::System.DateTime? updatedAt)
        {
            this.SimulationKey = simulationKey ?? throw new global::System.ArgumentNullException(nameof(simulationKey));
            this.ScenarioKey = scenarioKey ?? throw new global::System.ArgumentNullException(nameof(scenarioKey));
            this.ScenarioRevision = scenarioRevision;
            this.Status = status;
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
            this.EndReason = endReason;
            this.Failure = failure;
            this.TimeoutSeconds = timeoutSeconds;
            this.TargetAgentKey = targetAgentKey ?? throw new global::System.ArgumentNullException(nameof(targetAgentKey));
            this.TargetSessionKey = targetSessionKey;
            this.SimulatorAgentKey = simulatorAgentKey ?? throw new global::System.ArgumentNullException(nameof(simulatorAgentKey));
            this.SimulatorSessionKey = simulatorSessionKey;
            this.Expected = expected;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Simulation" /> class.
        /// </summary>
        public Simulation()
        {
        }

    }
}