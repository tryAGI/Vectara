
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Request object for replacing a scenario. Every field the scenario keeps must be present; omitted fields are cleared.
    /// </summary>
    public sealed partial class UpdateScenarioRequest
    {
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
        /// Omit it to clear the scenario's existing metadata; a full replace does not preserve values absent from the request.<br/>
        /// Default Value: {}
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Arbitrary metadata applied to the target agent's session on every simulation of the scenario, such as tier or locale. Unlike `expected`, it is visible to the agent under test. A simulation's own `target_agent.session_metadata` is merged over it key by key, and the simulation's value wins. Omit it to clear it. Simulations created earlier keep the session metadata they started with. At most 16 KiB. The key `__simulation__` is reserved.<br/>
        /// Example: {"tier":"gold","locale":"en-US"}
        /// </summary>
        /// <example>{"tier":"gold","locale":"en-US"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_metadata")]
        public object? SessionMetadata { get; set; }

        /// <summary>
        /// The `revision` of the scenario that this update replaces. When the scenario is no longer at that revision, the update changes nothing and returns 409. Omit it to replace whatever revision is current. A scenario created again under the key of a deleted scenario continues from the deleted scenario's last revision, so a revision read before the delete never matches the new scenario.<br/>
        /// Example: 2
        /// </summary>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("revision")]
        public int? Revision { get; set; }

        /// <summary>
        /// The answer key that evaluations check the scenario's simulations against. A judge is shown only the top-level fields that a criterion lists in `expected_fields`, and a `userfn` criterion reads a field as `$.expected.&lt;field&gt;`. Omit it to clear it; earlier simulations keep their copy. At most 16 KiB.<br/>
        /// Keys are identifiers (`^[a-z][a-z0-9_]*$`), values are strings, numbers, booleans, arrays or objects of those, nested at most 3 levels, no nulls.<br/>
        /// Example: {"tool":"upgrade_subscription","answer":"The plan is now annual."}
        /// </summary>
        /// <example>{"tool":"upgrade_subscription","answer":"The plan is now annual."}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expected")]
        public object? Expected { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateScenarioRequest" /> class.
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateScenarioRequest(
            string name,
            string firstInputName,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.ScenarioInput> inputs,
            object? metadata,
            object? sessionMetadata,
            int? revision,
            object? expected)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.FirstInputName = firstInputName ?? throw new global::System.ArgumentNullException(nameof(firstInputName));
            this.Inputs = inputs ?? throw new global::System.ArgumentNullException(nameof(inputs));
            this.Metadata = metadata;
            this.SessionMetadata = sessionMetadata;
            this.Revision = revision;
            this.Expected = expected;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateScenarioRequest" /> class.
        /// </summary>
        public UpdateScenarioRequest()
        {
        }

    }
}