
#nullable enable

namespace Vectara
{
    /// <summary>
    /// A reusable, named scenario: a small graph of user input events to run against a target agent.<br/>
    /// Each input sends an `exact` (verbatim) message or has the simulator improvise a `simulated`<br/>
    /// message in character. After the target responds, the input's `next` rules decide where to go<br/>
    /// next: advance to another input or stop. Rules use `deterministic` or natural-language `semantic`<br/>
    /// conditions.<br/>
    /// A scenario describes how to drive the session; it does not define success criteria. It is not<br/>
    /// tied to a specific agent: `createSimulation` names the agents each time it runs the scenario,<br/>
    /// and each of those runs is a `Simulation` of its own.<br/>
    /// A simulation copies the scenario when the simulation is created.<br/>
    /// It plays the `inputs` of that `revision` and keeps its `expected`.<br/>
    /// It starts the target agent's session with the scenario's `session_metadata`.<br/>
    /// Later updates and deletes of the scenario do not change what an existing simulation plays.
    /// </summary>
    public sealed partial class Scenario
    {
        /// <summary>
        /// A unique key that identifies a scenario. Generated from the name when the caller does not choose one.<br/>
        /// Example: upgrade_plan
        /// </summary>
        /// <example>upgrade_plan</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        /// The human-readable name of a scenario.<br/>
        /// Example: Upgrade to annual plan
        /// </summary>
        /// <example>Upgrade to annual plan</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The scenario's revision. It is 1 when the scenario is created, and every update adds one. Each simulation records the revision it plays as `scenario_revision`. Send it as `revision` on `updateScenario` to replace the scenario only while it is still at this revision. A scenario created with the key of a deleted scenario continues from the deleted scenario's last revision, so a key and a revision always name the same version of a scenario.<br/>
        /// Included only in responses<br/>
        /// Example: 2
        /// </summary>
        /// <default>default!</default>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("revision")]
        public int Revision { get; set; } = default!;

        /// <summary>
        /// The name of an input within a scenario; the key of its entry in the scenario's `inputs` map.<br/>
        /// Example: await_upgrade
        /// </summary>
        /// <example>await_upgrade</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("first_input_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FirstInputName { get; set; }

        /// <summary>
        /// The input graph, keyed by input name. Every `first_input_name` and every `goto` rule's<br/>
        /// `input_name` must reference a key present here. The request rejects catch-all `goto`<br/>
        /// cycles that pass only through `exact` inputs as non-terminating. A cycle through a<br/>
        /// `simulated` input — such as a self-edge — is legal, because the simulator can always end the session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inputs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Vectara.ScenarioInput> Inputs { get; set; }

        /// <summary>
        /// Arbitrary metadata associated with the scenario, used to organize the catalog and to find it again with `listScenarios`' `metadata_filter`. The agent under test does not see it.<br/>
        /// Example: {"suite":"regression","area":"billing"}
        /// </summary>
        /// <example>{"suite":"regression","area":"billing"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Arbitrary metadata applied to the target agent's session on every simulation of the scenario, such as tier or locale. Unlike `expected`, it is visible to the agent under test. A simulation's own `target_agent.session_metadata` is merged over it key by key, and the simulation's value wins. Empty when the scenario carries none.<br/>
        /// Example: {"tier":"gold","locale":"en-US"}
        /// </summary>
        /// <example>{"tier":"gold","locale":"en-US"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_metadata")]
        public object? SessionMetadata { get; set; }

        /// <summary>
        /// The answer key that evaluations check the scenario's simulations against. A judge is shown only the top-level fields that a criterion lists in `expected_fields`, and a `userfn` criterion reads a field as `$.expected.&lt;field&gt;`. Copied onto each simulation at create. At most 16 KiB.<br/>
        /// Keys are identifiers (`^[a-z][a-z0-9_]*$`), values are strings, numbers, booleans, arrays or objects of those, nested at most 3 levels, no nulls.<br/>
        /// Example: {"tool":"file_claim","answer":"A claim has been filed and the refund arrives within 5 days."}
        /// </summary>
        /// <example>{"tool":"file_claim","answer":"A claim has been filed and the refund arrives within 5 days."}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expected")]
        public object? Expected { get; set; }

        /// <summary>
        /// Timestamp when the scenario was created.<br/>
        /// Example: 2026-05-26T14:00:00Z
        /// </summary>
        /// <example>2026-05-26T14:00:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Timestamp when the scenario was last modified.<br/>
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
        /// Initializes a new instance of the <see cref="Scenario" /> class.
        /// </summary>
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
        /// The input graph, keyed by input name. Every `first_input_name` and every `goto` rule's<br/>
        /// `input_name` must reference a key present here. The request rejects catch-all `goto`<br/>
        /// cycles that pass only through `exact` inputs as non-terminating. A cycle through a<br/>
        /// `simulated` input — such as a self-edge — is legal, because the simulator can always end the session.
        /// </param>
        /// <param name="createdAt">
        /// Timestamp when the scenario was created.<br/>
        /// Example: 2026-05-26T14:00:00Z
        /// </param>
        /// <param name="metadata">
        /// Arbitrary metadata associated with the scenario, used to organize the catalog and to find it again with `listScenarios`' `metadata_filter`. The agent under test does not see it.<br/>
        /// Example: {"suite":"regression","area":"billing"}
        /// </param>
        /// <param name="sessionMetadata">
        /// Arbitrary metadata applied to the target agent's session on every simulation of the scenario, such as tier or locale. Unlike `expected`, it is visible to the agent under test. A simulation's own `target_agent.session_metadata` is merged over it key by key, and the simulation's value wins. Empty when the scenario carries none.<br/>
        /// Example: {"tier":"gold","locale":"en-US"}
        /// </param>
        /// <param name="expected">
        /// The answer key that evaluations check the scenario's simulations against. A judge is shown only the top-level fields that a criterion lists in `expected_fields`, and a `userfn` criterion reads a field as `$.expected.&lt;field&gt;`. Copied onto each simulation at create. At most 16 KiB.<br/>
        /// Keys are identifiers (`^[a-z][a-z0-9_]*$`), values are strings, numbers, booleans, arrays or objects of those, nested at most 3 levels, no nulls.<br/>
        /// Example: {"tool":"file_claim","answer":"A claim has been filed and the refund arrives within 5 days."}
        /// </param>
        /// <param name="updatedAt">
        /// Timestamp when the scenario was last modified.<br/>
        /// Example: 2026-05-26T14:00:00Z
        /// </param>
        /// <param name="revision">
        /// The scenario's revision. It is 1 when the scenario is created, and every update adds one. Each simulation records the revision it plays as `scenario_revision`. Send it as `revision` on `updateScenario` to replace the scenario only while it is still at this revision. A scenario created with the key of a deleted scenario continues from the deleted scenario's last revision, so a key and a revision always name the same version of a scenario.<br/>
        /// Included only in responses<br/>
        /// Example: 2
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Scenario(
            string key,
            string name,
            string firstInputName,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.ScenarioInput> inputs,
            global::System.DateTime createdAt,
            object? metadata,
            object? sessionMetadata,
            object? expected,
            global::System.DateTime? updatedAt,
            int revision = default!)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Revision = revision;
            this.FirstInputName = firstInputName ?? throw new global::System.ArgumentNullException(nameof(firstInputName));
            this.Inputs = inputs ?? throw new global::System.ArgumentNullException(nameof(inputs));
            this.Metadata = metadata;
            this.SessionMetadata = sessionMetadata;
            this.Expected = expected;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Scenario" /> class.
        /// </summary>
        public Scenario()
        {
        }

    }
}