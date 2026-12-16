
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class EvaluationVariant2
    {
        /// <summary>
        /// A key that identifies an evaluation, unique within your account. When the caller does not choose one, the platform generates one from the name with the `evl_` prefix.<br/>
        /// Example: evl_billing_support_3f9a
        /// </summary>
        /// <example>evl_billing_support_3f9a</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        /// The number of the evaluation's latest save. It is 1 when the evaluation is created and goes up by one on every update. Starting a run does not change it. Send it back on `updateEvaluation` to save only over this revision.<br/>
        /// Included only in responses<br/>
        /// Example: 3
        /// </summary>
        /// <default>default!</default>
        /// <example>3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("revision")]
        public int Revision { get; set; } = default!;

        /// <summary>
        /// Timestamp when the evaluation was created.<br/>
        /// Example: 2026-11-10T16:20:00Z
        /// </summary>
        /// <example>2026-11-10T16:20:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Timestamp of the evaluation's latest save.<br/>
        /// Example: 2026-11-11T08:55:00Z
        /// </summary>
        /// <example>2026-11-11T08:55:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationVariant2" /> class.
        /// </summary>
        /// <param name="key">
        /// A key that identifies an evaluation, unique within your account. When the caller does not choose one, the platform generates one from the name with the `evl_` prefix.<br/>
        /// Example: evl_billing_support_3f9a
        /// </param>
        /// <param name="createdAt">
        /// Timestamp when the evaluation was created.<br/>
        /// Example: 2026-11-10T16:20:00Z
        /// </param>
        /// <param name="updatedAt">
        /// Timestamp of the evaluation's latest save.<br/>
        /// Example: 2026-11-11T08:55:00Z
        /// </param>
        /// <param name="revision">
        /// The number of the evaluation's latest save. It is 1 when the evaluation is created and goes up by one on every update. Starting a run does not change it. Send it back on `updateEvaluation` to save only over this revision.<br/>
        /// Included only in responses<br/>
        /// Example: 3
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationVariant2(
            string key,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            int revision = default!)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Revision = revision;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationVariant2" /> class.
        /// </summary>
        public EvaluationVariant2()
        {
        }

    }
}