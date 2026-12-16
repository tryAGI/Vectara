#nullable enable

namespace Vectara
{
    public partial interface ISimulationsClient
    {
        /// <summary>
        /// Delete simulation<br/>
        /// Deletes a simulation.<br/>
        /// A simulation that has not stopped yet is cancelled first, as `cancelSimulation` cancels it, so the agents it drives stop.<br/>
        /// The simulation is removed at once: `getSimulation` answers 404 and `listSimulations` leaves it out.<br/>
        /// Until the deleted simulation has stopped, a create under its `simulation_key` is refused with 409, saying the simulation is being deleted.<br/>
        /// Only the simulation record goes: the sessions it opened stay, and are deleted with their agents.<br/>
        /// Deleting the target session deletes the simulation too, so a caller that deletes the session need not call this.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="simulationKey">
        /// A unique key that identifies a simulation. Generated with the prefix `sim_` when the caller does not choose one.<br/>
        /// It addresses the simulation and is recorded on the two sessions the simulation drives.<br/>
        /// Example: refund_request_check
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteAsync(
            string simulationKey,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete simulation<br/>
        /// Deletes a simulation.<br/>
        /// A simulation that has not stopped yet is cancelled first, as `cancelSimulation` cancels it, so the agents it drives stop.<br/>
        /// The simulation is removed at once: `getSimulation` answers 404 and `listSimulations` leaves it out.<br/>
        /// Until the deleted simulation has stopped, a create under its `simulation_key` is refused with 409, saying the simulation is being deleted.<br/>
        /// Only the simulation record goes: the sessions it opened stay, and are deleted with their agents.<br/>
        /// Deleting the target session deletes the simulation too, so a caller that deletes the session need not call this.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="simulationKey">
        /// A unique key that identifies a simulation. Generated with the prefix `sim_` when the caller does not choose one.<br/>
        /// It addresses the simulation and is recorded on the two sessions the simulation drives.<br/>
        /// Example: refund_request_check
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.AutoSDKHttpResponse> DeleteAsResponseAsync(
            string simulationKey,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}