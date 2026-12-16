
#nullable enable

namespace Vectara
{
    /// <summary>
    /// One named label of a `labels` vocabulary.
    /// </summary>
    public sealed partial class Label
    {
        /// <summary>
        /// The label value the judge may select. Any non-empty string up to 64 characters.<br/>
        /// Example: billing_lookup
        /// </summary>
        /// <example>billing_lookup</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The written definition the judge applies when choosing this label.<br/>
        /// Example: The user is asking about an invoice, charge, or payment.
        /// </summary>
        /// <example>The user is asking about an invoice, charge, or payment.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("definition")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Definition { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Label" /> class.
        /// </summary>
        /// <param name="name">
        /// The label value the judge may select. Any non-empty string up to 64 characters.<br/>
        /// Example: billing_lookup
        /// </param>
        /// <param name="definition">
        /// The written definition the judge applies when choosing this label.<br/>
        /// Example: The user is asking about an invoice, charge, or payment.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Label(
            string name,
            string definition)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Definition = definition ?? throw new global::System.ArgumentNullException(nameof(definition));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Label" /> class.
        /// </summary>
        public Label()
        {
        }

    }
}