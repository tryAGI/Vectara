#nullable enable

namespace Vectara
{
    public partial interface IScenariosClient
    {
        /// <summary>
        /// Create scenario<br/>
        /// Creates a scenario for testing an agent.<br/>
        /// A scenario is a graph of user input events: verbatim `exact` or simulator-improvised `simulated`.<br/>
        /// Routing rules `goto` the next input or `stop` the session.<br/>
        /// Nothing runs yet: `createSimulation` runs the graph against a target agent, as many times as you call it.<br/>
        /// A scenario is not tied to an agent and can be run against many.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.Scenario> CreateAsync(

            global::Vectara.CreateScenarioRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create scenario<br/>
        /// Creates a scenario for testing an agent.<br/>
        /// A scenario is a graph of user input events: verbatim `exact` or simulator-improvised `simulated`.<br/>
        /// Routing rules `goto` the next input or `stop` the session.<br/>
        /// Nothing runs yet: `createSimulation` runs the graph against a target agent, as many times as you call it.<br/>
        /// A scenario is not tied to an agent and can be run against many.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.AutoSDKHttpResponse<global::Vectara.Scenario>> CreateAsResponseAsync(

            global::Vectara.CreateScenarioRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create scenario<br/>
        /// Creates a scenario for testing an agent.<br/>
        /// A scenario is a graph of user input events: verbatim `exact` or simulator-improvised `simulated`.<br/>
        /// Routing rules `goto` the next input or `stop` the session.<br/>
        /// Nothing runs yet: `createSimulation` runs the graph against a target agent, as many times as you call it.<br/>
        /// A scenario is not tied to an agent and can be run against many.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="key">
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
        /// Default Value: {}
        /// </param>
        /// <param name="sessionMetadata">
        /// Arbitrary metadata applied to the target agent's session on every simulation of the scenario, such as tier or locale. Unlike `expected`, it is visible to the agent under test. A simulation's own `target_agent.session_metadata` is merged over it key by key, and the simulation's value wins. At most 16 KiB. The key `__simulation__` is reserved.<br/>
        /// Example: {"tier":"gold","locale":"en-US"}
        /// </param>
        /// <param name="expected">
        /// The answer key that evaluations check the scenario's simulations against. A judge is shown only the top-level fields that a criterion lists in `expected_fields`, and a `userfn` criterion reads a field as `$.expected.&lt;field&gt;`. Copied onto each simulation at create. At most 16 KiB.<br/>
        /// Keys are identifiers (`^[a-z][a-z0-9_]*$`), values are strings, numbers, booleans, arrays or objects of those, nested at most 3 levels, no nulls.<br/>
        /// Example: {"tool":"file_refund","args":{"order_id":"A-4471","amount":129.99},"sequence":["lookup_order","file_refund"]}
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.Scenario> CreateAsync(
            string name,
            string firstInputName,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.ScenarioInput> inputs,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            string? key = default,
            object? metadata = default,
            object? sessionMetadata = default,
            object? expected = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}