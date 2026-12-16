#nullable enable

namespace Vectara
{
    public partial interface ISimulationsClient
    {
        /// <summary>
        /// Cancel simulation<br/>
        /// Cancels a `pending` or `running` simulation and returns immediately.<br/>
        /// A `running` simulation reaches `cancelled` once the agent currently responding has finished its response.<br/>
        /// A `pending` simulation has no response in progress.<br/>
        /// It still opens both of its sessions, so it can read `running` briefly, then reaches `cancelled` without sending any input.<br/>
        /// If an agent refuses its session while the simulation opens its sessions, it ends `failed` instead.<br/>
        /// A simulation that has stopped making progress without ending reaches `cancelled` at once.<br/>
        /// Read `getSimulation` to observe the end.<br/>
        /// The request body is required.<br/>
        /// Its optional `reason` is kept as the reason the simulation ended.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="simulationKey">
        /// A unique key that identifies a simulation. Generated with the prefix `sim_` when the caller does not choose one.<br/>
        /// It addresses the simulation and is recorded on the two sessions the simulation drives.<br/>
        /// Example: refund_request_check
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task CancelAsync(
            string simulationKey,

            global::Vectara.CancelSimulationRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Cancel simulation<br/>
        /// Cancels a `pending` or `running` simulation and returns immediately.<br/>
        /// A `running` simulation reaches `cancelled` once the agent currently responding has finished its response.<br/>
        /// A `pending` simulation has no response in progress.<br/>
        /// It still opens both of its sessions, so it can read `running` briefly, then reaches `cancelled` without sending any input.<br/>
        /// If an agent refuses its session while the simulation opens its sessions, it ends `failed` instead.<br/>
        /// A simulation that has stopped making progress without ending reaches `cancelled` at once.<br/>
        /// Read `getSimulation` to observe the end.<br/>
        /// The request body is required.<br/>
        /// Its optional `reason` is kept as the reason the simulation ended.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="simulationKey">
        /// A unique key that identifies a simulation. Generated with the prefix `sim_` when the caller does not choose one.<br/>
        /// It addresses the simulation and is recorded on the two sessions the simulation drives.<br/>
        /// Example: refund_request_check
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.AutoSDKHttpResponse> CancelAsResponseAsync(
            string simulationKey,

            global::Vectara.CancelSimulationRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Cancel simulation<br/>
        /// Cancels a `pending` or `running` simulation and returns immediately.<br/>
        /// A `running` simulation reaches `cancelled` once the agent currently responding has finished its response.<br/>
        /// A `pending` simulation has no response in progress.<br/>
        /// It still opens both of its sessions, so it can read `running` briefly, then reaches `cancelled` without sending any input.<br/>
        /// If an agent refuses its session while the simulation opens its sessions, it ends `failed` instead.<br/>
        /// A simulation that has stopped making progress without ending reaches `cancelled` at once.<br/>
        /// Read `getSimulation` to observe the end.<br/>
        /// The request body is required.<br/>
        /// Its optional `reason` is kept as the reason the simulation ended.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="simulationKey">
        /// A unique key that identifies a simulation. Generated with the prefix `sim_` when the caller does not choose one.<br/>
        /// It addresses the simulation and is recorded on the two sessions the simulation drives.<br/>
        /// Example: refund_request_check
        /// </param>
        /// <param name="reason">
        /// An optional reason for the cancellation, kept as the reason the simulation ended.<br/>
        /// When omitted, the simulation ends as `cancelled by user`.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task CancelAsync(
            string simulationKey,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            string? reason = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}