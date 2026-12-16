
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateEvaluationRequestVariant2
    {
        /// <summary>
        /// The revision this update replaces. When given, the update is refused with 409 unless it equals the stored revision. Omitted, the update goes ahead whatever is stored.<br/>
        /// Example: 3
        /// </summary>
        /// <example>3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("revision")]
        public int? Revision { get; set; }

        /// <summary>
        /// A key that identifies an evaluation, unique within your account. When the caller does not choose one, the platform generates one from the name with the `evl_` prefix.<br/>
        /// Example: evl_billing_support_3f9a
        /// </summary>
        /// <example>evl_billing_support_3f9a</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        public string? Key { get; set; }

        /// <summary>
        /// Timestamp when the evaluation was created. Set by the platform; any value provided in the request body is ignored.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Timestamp of the evaluation's latest save. Set by the platform; any value provided in the request body is ignored.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        public global::System.DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateEvaluationRequestVariant2" /> class.
        /// </summary>
        /// <param name="revision">
        /// The revision this update replaces. When given, the update is refused with 409 unless it equals the stored revision. Omitted, the update goes ahead whatever is stored.<br/>
        /// Example: 3
        /// </param>
        /// <param name="key">
        /// A key that identifies an evaluation, unique within your account. When the caller does not choose one, the platform generates one from the name with the `evl_` prefix.<br/>
        /// Example: evl_billing_support_3f9a
        /// </param>
        /// <param name="createdAt">
        /// Timestamp when the evaluation was created. Set by the platform; any value provided in the request body is ignored.
        /// </param>
        /// <param name="updatedAt">
        /// Timestamp of the evaluation's latest save. Set by the platform; any value provided in the request body is ignored.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateEvaluationRequestVariant2(
            int? revision,
            string? key,
            global::System.DateTime? createdAt,
            global::System.DateTime? updatedAt)
        {
            this.Revision = revision;
            this.Key = key;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateEvaluationRequestVariant2" /> class.
        /// </summary>
        public UpdateEvaluationRequestVariant2()
        {
        }

    }
}