
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Request object for creating a new scenario.
    /// </summary>
    public sealed partial class CreateScenarioRequest
    {
        /// <summary>
        /// A unique key that identifies a scenario. Generated from the name when the caller does not choose one.<br/>
        /// Example: upgrade_plan
        /// </summary>
        /// <example>upgrade_plan</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        public string? Key { get; set; }

        /// <summary>
        /// The human-readable name of a scenario.<br/>
        /// Example: Upgrade to annual plan
        /// </summary>
        /// <example>Upgrade to annual plan</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The name of an input within a scenario; the key of its entry in the scenario's `inputs` map.<br/>
        /// Example: await_upgrade
        /// </summary>
        /// <example>await_upgrade</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("first_input_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FirstInputName { get; set; }

        /// <summary>
        /// The input graph, keyed by input name. `first_input_name` and every `goto` rule's `input_name` must reference a key present here.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inputs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Vectara.ScenarioInput> Inputs { get; set; }

        /// <summary>
        /// Arbitrary metadata associated with the scenario, used to organize the catalog.<br/>
        /// Default Value: {}
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Arbitrary metadata applied to the target agent's session on every simulation of the scenario, such as tier or locale. Unlike `expected`, it is visible to the agent under test. A simulation's own `target_agent.session_metadata` is merged over it key by key, and the simulation's value wins. At most 16 KiB. The key `__simulation__` is reserved.<br/>
        /// Example: {"tier":"gold","locale":"en-US"}
        /// </summary>
        /// <example>{"tier":"gold","locale":"en-US"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_metadata")]
        public object? SessionMetadata { get; set; }

        /// <summary>
        /// The answer key that evaluations check the scenario's simulations against. A judge is shown only the top-level fields that a criterion lists in `expected_fields`, and a `userfn` criterion reads a field as `$.expected.&lt;field&gt;`. Copied onto each simulation at create. At most 16 KiB.<br/>
        /// Keys are identifiers (`^[a-z][a-z0-9_]*$`), values are strings, numbers, booleans, arrays or objects of those, nested at most 3 levels, no nulls.<br/>
        /// Example: {"tool":"file_refund","args":{"order_id":"A-4471","amount":129.99},"sequence":["lookup_order","file_refund"]}
        /// </summary>
        /// <example>{"tool":"file_refund","args":{"order_id":"A-4471","amount":129.99},"sequence":["lookup_order","file_refund"]}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expected")]
        public object? Expected { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateScenarioRequest" /> class.
        /// </summary>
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
        /// <param name="key">
        /// A unique key that identifies a scenario. Generated from the name when the caller does not choose one.<br/>
        /// Example: upgrade_plan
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateScenarioRequest(
            string name,
            string firstInputName,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.ScenarioInput> inputs,
            string? key,
            object? metadata,
            object? sessionMetadata,
            object? expected)
        {
            this.Key = key;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.FirstInputName = firstInputName ?? throw new global::System.ArgumentNullException(nameof(firstInputName));
            this.Inputs = inputs ?? throw new global::System.ArgumentNullException(nameof(inputs));
            this.Metadata = metadata;
            this.SessionMetadata = sessionMetadata;
            this.Expected = expected;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateScenarioRequest" /> class.
        /// </summary>
        public CreateScenarioRequest()
        {
        }

    }
}