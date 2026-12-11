
#nullable enable

namespace Vectara
{
    /// <summary>
    /// A tool may send the secret to any URL it calls.
    /// </summary>
    public sealed partial class UnrestrictedAgentSecretDestinations
    {
        /// <summary>
        /// Discriminator selecting the kind of destinations. Always `unrestricted`.<br/>
        /// Default Value: unrestricted<br/>
        /// Example: unrestricted
        /// </summary>
        /// <default>"unrestricted"</default>
        /// <example>unrestricted</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "unrestricted";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UnrestrictedAgentSecretDestinations" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the kind of destinations. Always `unrestricted`.<br/>
        /// Default Value: unrestricted<br/>
        /// Example: unrestricted
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UnrestrictedAgentSecretDestinations(
            string type)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UnrestrictedAgentSecretDestinations" /> class.
        /// </summary>
        public UnrestrictedAgentSecretDestinations()
        {
        }

    }
}