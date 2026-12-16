
#nullable enable

namespace Vectara
{
    /// <summary>
    /// A classification. The value is an array of label names, also when one label is selected. Each label appears once. The array holds between `min_selected` and `max_selected` labels; exactly one when both are omitted. With `labels`, the vocabulary is closed: every selected label must be a declared one, and it is used as written. Without `labels`, the vocabulary is open: the judge coins labels, and each is normalized to `^[a-z][a-z0-9_]*$` and at most 64 characters. With `pass_when`, `passed` is derived from the selected labels. Without `pass_when`, `passed` is absent.
    /// </summary>
    public sealed partial class LabelsOutput
    {
        /// <summary>
        /// Discriminator selecting the output shape. Always `labels`.<br/>
        /// Default Value: labels
        /// </summary>
        /// <default>"labels"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "labels";

        /// <summary>
        /// The closed vocabulary, each label with its definition. Omit, or send an empty list, for an open vocabulary.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("labels")]
        public global::System.Collections.Generic.IList<global::Vectara.Label>? Labels { get; set; }

        /// <summary>
        /// The fewest labels one answer must carry. Treated as 1 when omitted. 0 allows an empty answer.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("min_selected")]
        public int? MinSelected { get; set; }

        /// <summary>
        /// The most labels one answer may carry. Treated as 1 when omitted. Must be at least `min_selected`, and at most the vocabulary size when `labels` is given.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_selected")]
        public int? MaxSelected { get; set; }

        /// <summary>
        /// A rule over the labels an answer selected. At least one selector is required. Each selector names labels from the output's vocabulary. Every selector given must hold. `any_of` holds when at least one of its labels is selected. `all_of` holds when every one of its labels is selected. `none_of` holds when none of its labels is selected.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pass_when")]
        public global::Vectara.LabelSelector? PassWhen { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LabelsOutput" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the output shape. Always `labels`.<br/>
        /// Default Value: labels
        /// </param>
        /// <param name="labels">
        /// The closed vocabulary, each label with its definition. Omit, or send an empty list, for an open vocabulary.
        /// </param>
        /// <param name="minSelected">
        /// The fewest labels one answer must carry. Treated as 1 when omitted. 0 allows an empty answer.
        /// </param>
        /// <param name="maxSelected">
        /// The most labels one answer may carry. Treated as 1 when omitted. Must be at least `min_selected`, and at most the vocabulary size when `labels` is given.
        /// </param>
        /// <param name="passWhen">
        /// A rule over the labels an answer selected. At least one selector is required. Each selector names labels from the output's vocabulary. Every selector given must hold. `any_of` holds when at least one of its labels is selected. `all_of` holds when every one of its labels is selected. `none_of` holds when none of its labels is selected.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LabelsOutput(
            string type,
            global::System.Collections.Generic.IList<global::Vectara.Label>? labels,
            int? minSelected,
            int? maxSelected,
            global::Vectara.LabelSelector? passWhen)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Labels = labels;
            this.MinSelected = minSelected;
            this.MaxSelected = maxSelected;
            this.PassWhen = passWhen;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LabelsOutput" /> class.
        /// </summary>
        public LabelsOutput()
        {
        }

    }
}