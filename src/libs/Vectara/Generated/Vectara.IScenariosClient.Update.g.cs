#nullable enable

namespace Vectara
{
    public partial interface IScenariosClient
    {
        /// <summary>
        /// Update scenario<br/>
        /// Replaces a scenario in full and adds one to its `revision`.<br/>
        /// Send the `revision` you read to replace only that revision. When the scenario was updated since, the update changes nothing and returns 409.<br/>
        /// A simulation plays the scenario as it stood when the simulation was created, so an update does not reach simulations that already exist.<br/>
        /// Earlier simulations keep a `path` naming the inputs as they were then.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="scenarioKey">
        /// A unique key that identifies a scenario. Generated from the name when the caller does not choose one.<br/>
        /// Example: upgrade_plan
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.Scenario> UpdateAsync(
            string scenarioKey,

            global::Vectara.UpdateScenarioRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update scenario<br/>
        /// Replaces a scenario in full and adds one to its `revision`.<br/>
        /// Send the `revision` you read to replace only that revision. When the scenario was updated since, the update changes nothing and returns 409.<br/>
        /// A simulation plays the scenario as it stood when the simulation was created, so an update does not reach simulations that already exist.<br/>
        /// Earlier simulations keep a `path` naming the inputs as they were then.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="scenarioKey">
        /// A unique key that identifies a scenario. Generated from the name when the caller does not choose one.<br/>
        /// Example: upgrade_plan
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.AutoSDKHttpResponse<global::Vectara.Scenario>> UpdateAsResponseAsync(
            string scenarioKey,

            global::Vectara.UpdateScenarioRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update scenario<br/>
        /// Replaces a scenario in full and adds one to its `revision`.<br/>
        /// Send the `revision` you read to replace only that revision. When the scenario was updated since, the update changes nothing and returns 409.<br/>
        /// A simulation plays the scenario as it stood when the simulation was created, so an update does not reach simulations that already exist.<br/>
        /// Earlier simulations keep a `path` naming the inputs as they were then.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="scenarioKey">
        /// A unique key that identifies a scenario. Generated from the name when the caller does not choose one.<br/>
        /// Example: upgrade_plan
        /// </param>
        /// <param name="name">
        /// The human-readable name of a scenario.<br/>
        /// Example: Upgrade to annual plan
        /// </param>
        /// <param name="firstInputName">
        /// The name of an input within a scenario; the key of its entry in the scenario's `inputs` map.<br/>
        /// Example: await_upgrade
        /// </param>
        /// <param name="inputs">
        /// The input graph, keyed by input name. `first_input_name` and every `goto` rule's `input_name` must reference a key present here.
        /// </param>
        /// <param name="metadata">
        /// Arbitrary metadata associated with the scenario, used to organize the catalog.<br/>
        /// Omit it to clear the scenario's existing metadata; a full replace does not preserve values absent from the request.<br/>
        /// Default Value: {}
        /// </param>
        /// <param name="sessionMetadata">
        /// Arbitrary metadata applied to the target agent's session on every simulation of the scenario, such as tier or locale. Unlike `expected`, it is visible to the agent under test. A simulation's own `target_agent.session_metadata` is merged over it key by key, and the simulation's value wins. Omit it to clear it. Simulations created earlier keep the session metadata they started with. At most 16 KiB. The key `__simulation__` is reserved.<br/>
        /// Example: {"tier":"gold","locale":"en-US"}
        /// </param>
        /// <param name="revision">
        /// The `revision` of the scenario that this update replaces. When the scenario is no longer at that revision, the update changes nothing and returns 409. Omit it to replace whatever revision is current. A scenario created again under the key of a deleted scenario continues from the deleted scenario's last revision, so a revision read before the delete never matches the new scenario.<br/>
        /// Example: 2
        /// </param>
        /// <param name="expected">
        /// The answer key that evaluations check the scenario's simulations against. A judge is shown only the top-level fields that a criterion lists in `expected_fields`, and a `userfn` criterion reads a field as `$.expected.&lt;field&gt;`. Omit it to clear it; earlier simulations keep their copy. At most 16 KiB.<br/>
        /// Keys are identifiers (`^[a-z][a-z0-9_]*$`), values are strings, numbers, booleans, arrays or objects of those, nested at most 3 levels, no nulls.<br/>
        /// Example: {"tool":"upgrade_subscription","answer":"The plan is now annual."}
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.Scenario> UpdateAsync(
            string scenarioKey,
            string name,
            string firstInputName,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.ScenarioInput> inputs,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            object? metadata = default,
            object? sessionMetadata = default,
            int? revision = default,
            object? expected = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}