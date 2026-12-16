
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ScenarioStopVariant2
    {
        /// <summary>
        /// Discriminator selecting the rule shape. Always `stop`.<br/>
        /// Default Value: stop
        /// </summary>
        /// <default>"stop"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "stop";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioStopVariant2" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the rule shape. Always `stop`.<br/>
        /// Default Value: stop
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ScenarioStopVariant2(
            string type)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioStopVariant2" /> class.
        /// </summary>
        public ScenarioStopVariant2()
        {
        }

    }
}