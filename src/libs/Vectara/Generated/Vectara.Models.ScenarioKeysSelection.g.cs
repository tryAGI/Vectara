
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Names exact scenarios to play, in play order. A run refuses a key that names no scenario. Resolved when a run starts.
    /// </summary>
    public sealed partial class ScenarioKeysSelection
    {
        /// <summary>
        /// Discriminator selecting the clause shape. Always `keys`.<br/>
        /// Default Value: keys
        /// </summary>
        /// <default>"keys"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "keys";

        /// <summary>
        /// The scenarios to play, in play order, each key once. A save accepts an empty list, and a run refuses it. At most 2,000 keys; select a larger set with a `metadata` clause.<br/>
        /// Example: [refund_late, refund_ok, angry_customer]
        /// </summary>
        /// <example>[refund_late, refund_ok, angry_customer]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scenario_keys")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> ScenarioKeys { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioKeysSelection" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the clause shape. Always `keys`.<br/>
        /// Default Value: keys
        /// </param>
        /// <param name="scenarioKeys">
        /// The scenarios to play, in play order, each key once. A save accepts an empty list, and a run refuses it. At most 2,000 keys; select a larger set with a `metadata` clause.<br/>
        /// Example: [refund_late, refund_ok, angry_customer]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ScenarioKeysSelection(
            string type,
            global::System.Collections.Generic.IList<string> scenarioKeys)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.ScenarioKeys = scenarioKeys ?? throw new global::System.ArgumentNullException(nameof(scenarioKeys));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioKeysSelection" /> class.
        /// </summary>
        public ScenarioKeysSelection()
        {
        }

    }
}