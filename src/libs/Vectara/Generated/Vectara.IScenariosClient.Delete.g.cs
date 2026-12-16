#nullable enable

namespace Vectara
{
    public partial interface IScenariosClient
    {
        /// <summary>
        /// Delete scenario<br/>
        /// Deletes a scenario. Only the record goes.<br/>
        /// A scenario created later under the same key continues from this scenario's last `revision`.<br/>
        /// A simulation copies the scenario when the simulation is created, so a delete does not stop simulations that already exist: each plays its copy to its ending.<br/>
        /// Simulations of this scenario stay, each naming a `scenario_key` that no longer resolves.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="scenarioKey">
        /// A unique key that identifies a scenario. Generated from the name when the caller does not choose one.<br/>
        /// Example: upgrade_plan
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteAsync(
            string scenarioKey,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete scenario<br/>
        /// Deletes a scenario. Only the record goes.<br/>
        /// A scenario created later under the same key continues from this scenario's last `revision`.<br/>
        /// A simulation copies the scenario when the simulation is created, so a delete does not stop simulations that already exist: each plays its copy to its ending.<br/>
        /// Simulations of this scenario stay, each naming a `scenario_key` that no longer resolves.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="scenarioKey">
        /// A unique key that identifies a scenario. Generated from the name when the caller does not choose one.<br/>
        /// Example: upgrade_plan
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.AutoSDKHttpResponse> DeleteAsResponseAsync(
            string scenarioKey,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}