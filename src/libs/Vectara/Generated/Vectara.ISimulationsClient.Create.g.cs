#nullable enable

namespace Vectara
{
    public partial interface ISimulationsClient
    {
        /// <summary>
        /// Create simulation<br/>
        /// Runs a scenario once against a target agent and returns immediately.<br/>
        /// The simulation is returned `pending` with an empty `path`.<br/>
        /// It opens its two sessions, then reads `running`, and from then on `target_session_key` and `simulator_session_key` name them.<br/>
        /// It can also end `failed` or `cancelled` while `pending`, before it has opened both sessions.<br/>
        /// It proceeds asynchronously from there: read `getSimulation` for progress.<br/>
        /// When an agent's run condition refuses its session, or cannot be evaluated, the simulation ends `failed`.<br/>
        /// Its `end_reason` names the request field that pointed at that agent: `target_agent.agent_key` or `simulator_agent.agent_key`.<br/>
        /// The key of a session the simulation never opened stays absent.<br/>
        /// To run the scenario several times, call this several times.<br/>
        /// Each call is an independent simulation with its own `simulation_key` and its own pair of sessions.<br/>
        /// A `simulation_key` the caller chooses names one simulation: a second call under the same key is refused with 409.<br/>
        /// The key of a deleted simulation is refused with 409 too, until the deleted simulation has stopped.<br/>
        /// Once the key is free, the new simulation opens sessions of its own.<br/>
        /// The simulation invokes the real target agent with its real tool configuration, so side effects its tools produce fire once per call.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.Simulation> CreateAsync(

            global::Vectara.CreateSimulationRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create simulation<br/>
        /// Runs a scenario once against a target agent and returns immediately.<br/>
        /// The simulation is returned `pending` with an empty `path`.<br/>
        /// It opens its two sessions, then reads `running`, and from then on `target_session_key` and `simulator_session_key` name them.<br/>
        /// It can also end `failed` or `cancelled` while `pending`, before it has opened both sessions.<br/>
        /// It proceeds asynchronously from there: read `getSimulation` for progress.<br/>
        /// When an agent's run condition refuses its session, or cannot be evaluated, the simulation ends `failed`.<br/>
        /// Its `end_reason` names the request field that pointed at that agent: `target_agent.agent_key` or `simulator_agent.agent_key`.<br/>
        /// The key of a session the simulation never opened stays absent.<br/>
        /// To run the scenario several times, call this several times.<br/>
        /// Each call is an independent simulation with its own `simulation_key` and its own pair of sessions.<br/>
        /// A `simulation_key` the caller chooses names one simulation: a second call under the same key is refused with 409.<br/>
        /// The key of a deleted simulation is refused with 409 too, until the deleted simulation has stopped.<br/>
        /// Once the key is free, the new simulation opens sessions of its own.<br/>
        /// The simulation invokes the real target agent with its real tool configuration, so side effects its tools produce fire once per call.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.AutoSDKHttpResponse<global::Vectara.Simulation>> CreateAsResponseAsync(

            global::Vectara.CreateSimulationRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create simulation<br/>
        /// Runs a scenario once against a target agent and returns immediately.<br/>
        /// The simulation is returned `pending` with an empty `path`.<br/>
        /// It opens its two sessions, then reads `running`, and from then on `target_session_key` and `simulator_session_key` name them.<br/>
        /// It can also end `failed` or `cancelled` while `pending`, before it has opened both sessions.<br/>
        /// It proceeds asynchronously from there: read `getSimulation` for progress.<br/>
        /// When an agent's run condition refuses its session, or cannot be evaluated, the simulation ends `failed`.<br/>
        /// Its `end_reason` names the request field that pointed at that agent: `target_agent.agent_key` or `simulator_agent.agent_key`.<br/>
        /// The key of a session the simulation never opened stays absent.<br/>
        /// To run the scenario several times, call this several times.<br/>
        /// Each call is an independent simulation with its own `simulation_key` and its own pair of sessions.<br/>
        /// A `simulation_key` the caller chooses names one simulation: a second call under the same key is refused with 409.<br/>
        /// The key of a deleted simulation is refused with 409 too, until the deleted simulation has stopped.<br/>
        /// Once the key is free, the new simulation opens sessions of its own.<br/>
        /// The simulation invokes the real target agent with its real tool configuration, so side effects its tools produce fire once per call.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="simulationKey">
        /// A unique key that identifies a simulation. Generated with the prefix `sim_` when the caller does not choose one.<br/>
        /// It addresses the simulation and is recorded on the two sessions the simulation drives.<br/>
        /// Example: refund_request_check
        /// </param>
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
        /// <param name="timeoutSeconds">
        /// How long the simulation may run before it ends as `failed`.<br/>
        /// A graph that never reaches a stop would otherwise keep calling the target agent until the platform stops it.<br/>
        /// Default Value: 600<br/>
        /// Example: 900
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.Simulation> CreateAsync(
            string scenarioKey,
            global::Vectara.SimulationAgentConfig targetAgent,
            global::Vectara.SimulationAgentConfig simulatorAgent,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            string? simulationKey = default,
            int? timeoutSeconds = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}