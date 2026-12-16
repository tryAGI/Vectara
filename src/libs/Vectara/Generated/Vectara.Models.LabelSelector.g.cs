
#nullable enable

namespace Vectara
{
    /// <summary>
    /// A rule over the labels an answer selected. At least one selector is required. Each selector names labels from the output's vocabulary. Every selector given must hold. `any_of` holds when at least one of its labels is selected. `all_of` holds when every one of its labels is selected. `none_of` holds when none of its labels is selected.
    /// </summary>
    public sealed partial class LabelSelector
    {
        /// <summary>
        /// Passes when the answer selects at least one of these labels.<br/>
        /// Example: [billing_lookup, refund_request]
        /// </summary>
        /// <example>[billing_lookup, refund_request]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("any_of")]
        public global::System.Collections.Generic.IList<string>? AnyOf { get; set; }

        /// <summary>
        /// Passes when the answer selects every one of these labels.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("all_of")]
        public global::System.Collections.Generic.IList<string>? AllOf { get; set; }

        /// <summary>
        /// Passes when the answer selects none of these labels.<br/>
        /// Example: [abusive]
        /// </summary>
        /// <example>[abusive]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("none_of")]
        public global::System.Collections.Generic.IList<string>? NoneOf { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LabelSelector" /> class.
        /// </summary>
        /// <param name="anyOf">
        /// Passes when the answer selects at least one of these labels.<br/>
        /// Example: [billing_lookup, refund_request]
        /// </param>
        /// <param name="allOf">
        /// Passes when the answer selects every one of these labels.
        /// </param>
        /// <param name="noneOf">
        /// Passes when the answer selects none of these labels.<br/>
        /// Example: [abusive]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LabelSelector(
            global::System.Collections.Generic.IList<string>? anyOf,
            global::System.Collections.Generic.IList<string>? allOf,
            global::System.Collections.Generic.IList<string>? noneOf)
        {
            this.AnyOf = anyOf;
            this.AllOf = allOf;
            this.NoneOf = noneOf;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LabelSelector" /> class.
        /// </summary>
        public LabelSelector()
        {
        }

    }
}