
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateEvaluationRequestVariant2
    {
        /// <summary>
        /// A key that identifies an evaluation, unique within your account. When the caller does not choose one, the platform generates one from the name with the `evl_` prefix.<br/>
        /// Example: evl_billing_support_3f9a
        /// </summary>
        /// <example>evl_billing_support_3f9a</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        public string? Key { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateEvaluationRequestVariant2" /> class.
        /// </summary>
        /// <param name="key">
        /// A key that identifies an evaluation, unique within your account. When the caller does not choose one, the platform generates one from the name with the `evl_` prefix.<br/>
        /// Example: evl_billing_support_3f9a
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateEvaluationRequestVariant2(
            string? key)
        {
            this.Key = key;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateEvaluationRequestVariant2" /> class.
        /// </summary>
        public CreateEvaluationRequestVariant2()
        {
        }

    }
}