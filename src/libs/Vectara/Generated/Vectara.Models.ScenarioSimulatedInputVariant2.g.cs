
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ScenarioSimulatedInputVariant2
    {
        /// <summary>
        /// Discriminator selecting the input shape. Always `simulated`.<br/>
        /// Default Value: simulated
        /// </summary>
        /// <default>"simulated"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "simulated";

        /// <summary>
        /// The instruction the simulator improvises from while in this input.<br/>
        /// It carries the persona for this part of the session.<br/>
        /// You set personas per input, not on the simulator, so they can shift as the session moves between inputs.<br/>
        /// A Velocity template on the same terms as a semantic condition's `statement`, rendered<br/>
        /// before the target runs, so `$output` and `$tools` are empty here.<br/>
        /// Example: You're upbeat and ready to upgrade. If asked which tier, choose annual.
        /// </summary>
        /// <example>You're upbeat and ready to upgrade. If asked which tier, choose annual.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("directive")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Directive { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioSimulatedInputVariant2" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the input shape. Always `simulated`.<br/>
        /// Default Value: simulated
        /// </param>
        /// <param name="directive">
        /// The instruction the simulator improvises from while in this input.<br/>
        /// It carries the persona for this part of the session.<br/>
        /// You set personas per input, not on the simulator, so they can shift as the session moves between inputs.<br/>
        /// A Velocity template on the same terms as a semantic condition's `statement`, rendered<br/>
        /// before the target runs, so `$output` and `$tools` are empty here.<br/>
        /// Example: You're upbeat and ready to upgrade. If asked which tier, choose annual.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ScenarioSimulatedInputVariant2(
            string type,
            string directive)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Directive = directive ?? throw new global::System.ArgumentNullException(nameof(directive));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioSimulatedInputVariant2" /> class.
        /// </summary>
        public ScenarioSimulatedInputVariant2()
        {
        }

    }
}