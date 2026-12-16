
#nullable enable

namespace Vectara
{
    /// <summary>
    /// One input the simulation reached, and how it got there.
    /// </summary>
    public sealed partial class SimulationPathStep
    {
        /// <summary>
        /// The name of an input within a scenario; the key of its entry in the scenario's `inputs` map.<br/>
        /// Example: await_upgrade
        /// </summary>
        /// <example>await_upgrade</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string InputName { get; set; }

        /// <summary>
        /// How the simulation arrived at an input.<br/>
        /// - `start`: the scenario's `first_input_name`.<br/>
        /// - `deterministic`: a rule on the previous input's `next` matched without an LLM call, either a `deterministic` condition or the catch-all.<br/>
        /// - `semantic`: the simulator selected a statement offered by the previous input's `next`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("via")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.SimulationPathViaJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.SimulationPathVia Via { get; set; }

        /// <summary>
        /// Why the simulation moved to this input.<br/>
        /// A `deterministic` step records the `expression` that matched, so it reads as the rule that fired.<br/>
        /// A `semantic` step records the simulator's own account of its decision.<br/>
        /// Absent on a `start` step, which no routing rule produced, and on a step a catch-all rule produced, which has no condition to name.<br/>
        /// Example: get('$.turn') &gt; 0
        /// </summary>
        /// <example>get('$.turn') &gt; 0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SimulationPathStep" /> class.
        /// </summary>
        /// <param name="inputName">
        /// The name of an input within a scenario; the key of its entry in the scenario's `inputs` map.<br/>
        /// Example: await_upgrade
        /// </param>
        /// <param name="via">
        /// How the simulation arrived at an input.<br/>
        /// - `start`: the scenario's `first_input_name`.<br/>
        /// - `deterministic`: a rule on the previous input's `next` matched without an LLM call, either a `deterministic` condition or the catch-all.<br/>
        /// - `semantic`: the simulator selected a statement offered by the previous input's `next`.
        /// </param>
        /// <param name="reason">
        /// Why the simulation moved to this input.<br/>
        /// A `deterministic` step records the `expression` that matched, so it reads as the rule that fired.<br/>
        /// A `semantic` step records the simulator's own account of its decision.<br/>
        /// Absent on a `start` step, which no routing rule produced, and on a step a catch-all rule produced, which has no condition to name.<br/>
        /// Example: get('$.turn') &gt; 0
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SimulationPathStep(
            string inputName,
            global::Vectara.SimulationPathVia via,
            string? reason)
        {
            this.InputName = inputName ?? throw new global::System.ArgumentNullException(nameof(inputName));
            this.Via = via;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SimulationPathStep" /> class.
        /// </summary>
        public SimulationPathStep()
        {
        }

    }
}