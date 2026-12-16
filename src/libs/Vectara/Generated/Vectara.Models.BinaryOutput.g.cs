
#nullable enable

namespace Vectara
{
    /// <summary>
    /// A yes or no answer. The value is a JSON boolean. With `pass_if`, `passed` is true when the value equals `pass_if`. Without `pass_if`, `passed` is absent.
    /// </summary>
    public sealed partial class BinaryOutput
    {
        /// <summary>
        /// Discriminator selecting the output shape. Always `binary`.<br/>
        /// Default Value: binary
        /// </summary>
        /// <default>"binary"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "binary";

        /// <summary>
        /// The value that counts as `passed`. Omit for a measurement.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pass_if")]
        public bool? PassIf { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BinaryOutput" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the output shape. Always `binary`.<br/>
        /// Default Value: binary
        /// </param>
        /// <param name="passIf">
        /// The value that counts as `passed`. Omit for a measurement.<br/>
        /// Example: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BinaryOutput(
            string type,
            bool? passIf)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.PassIf = passIf;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BinaryOutput" /> class.
        /// </summary>
        public BinaryOutput()
        {
        }

    }
}