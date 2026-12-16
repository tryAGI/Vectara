
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ScenarioExactInputVariant2
    {
        /// <summary>
        /// Discriminator selecting the input shape. Always `exact`.<br/>
        /// Default Value: exact
        /// </summary>
        /// <default>"exact"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "exact";

        /// <summary>
        /// The verbatim message sent to the target for this turn.<br/>
        /// Example: I'd like to upgrade to the annual plan.
        /// </summary>
        /// <example>I'd like to upgrade to the annual plan.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioExactInputVariant2" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the input shape. Always `exact`.<br/>
        /// Default Value: exact
        /// </param>
        /// <param name="text">
        /// The verbatim message sent to the target for this turn.<br/>
        /// Example: I'd like to upgrade to the annual plan.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ScenarioExactInputVariant2(
            string type,
            string text)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioExactInputVariant2" /> class.
        /// </summary>
        public ScenarioExactInputVariant2()
        {
        }

    }
}