
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class StaticAgentSecretVariant2
    {
        /// <summary>
        /// Discriminator selecting the kind of typed secret. Always `static`.<br/>
        /// Default Value: static<br/>
        /// Example: static
        /// </summary>
        /// <default>"static"</default>
        /// <example>static</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "static";

        /// <summary>
        /// The secret value. Masked as `****` on read.<br/>
        /// Example: ATATT3xFf...
        /// </summary>
        /// <example>ATATT3xFf...</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StaticAgentSecretVariant2" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the kind of typed secret. Always `static`.<br/>
        /// Default Value: static<br/>
        /// Example: static
        /// </param>
        /// <param name="value">
        /// The secret value. Masked as `****` on read.<br/>
        /// Example: ATATT3xFf...
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StaticAgentSecretVariant2(
            string type,
            string value)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StaticAgentSecretVariant2" /> class.
        /// </summary>
        public StaticAgentSecretVariant2()
        {
        }

    }
}