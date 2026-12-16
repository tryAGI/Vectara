
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ScenarioGotoVariant2
    {
        /// <summary>
        /// Discriminator selecting the rule shape. Always `goto`.<br/>
        /// Default Value: goto
        /// </summary>
        /// <default>"goto"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "goto";

        /// <summary>
        /// The name of an input within a scenario; the key of its entry in the scenario's `inputs` map.<br/>
        /// Example: await_upgrade
        /// </summary>
        /// <example>await_upgrade</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string InputName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioGotoVariant2" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the rule shape. Always `goto`.<br/>
        /// Default Value: goto
        /// </param>
        /// <param name="inputName">
        /// The name of an input within a scenario; the key of its entry in the scenario's `inputs` map.<br/>
        /// Example: await_upgrade
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ScenarioGotoVariant2(
            string type,
            string inputName)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.InputName = inputName ?? throw new global::System.ArgumentNullException(nameof(inputName));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioGotoVariant2" /> class.
        /// </summary>
        public ScenarioGotoVariant2()
        {
        }

    }
}