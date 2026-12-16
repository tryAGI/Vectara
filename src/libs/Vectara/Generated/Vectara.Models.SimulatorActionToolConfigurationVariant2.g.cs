
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SimulatorActionToolConfigurationVariant2
    {
        /// <summary>
        /// This should always be `simulator_action`.<br/>
        /// Default Value: simulator_action<br/>
        /// Example: simulator_action
        /// </summary>
        /// <default>"simulator_action"</default>
        /// <example>simulator_action</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "simulator_action";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SimulatorActionToolConfigurationVariant2" /> class.
        /// </summary>
        /// <param name="type">
        /// This should always be `simulator_action`.<br/>
        /// Default Value: simulator_action<br/>
        /// Example: simulator_action
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SimulatorActionToolConfigurationVariant2(
            string type)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SimulatorActionToolConfigurationVariant2" /> class.
        /// </summary>
        public SimulatorActionToolConfigurationVariant2()
        {
        }

    }
}