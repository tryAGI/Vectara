
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Text every judge session shows before the questions, e.g. the instructions the agent ran with, or a policy. The judge of every agent evaluator sees every reference, under its name.
    /// </summary>
    public sealed partial class EvaluationReference
    {
        /// <summary>
        /// The name the judge sees the text under, and the name guidance refers to it by. Unique within the evaluation, without line breaks.<br/>
        /// Example: Refund policy
        /// </summary>
        /// <example>Refund policy</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The text. The texts of one evaluation together may not exceed 32,000 characters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationReference" /> class.
        /// </summary>
        /// <param name="name">
        /// The name the judge sees the text under, and the name guidance refers to it by. Unique within the evaluation, without line breaks.<br/>
        /// Example: Refund policy
        /// </param>
        /// <param name="text">
        /// The text. The texts of one evaluation together may not exceed 32,000 characters.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationReference(
            string name,
            string text)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationReference" /> class.
        /// </summary>
        public EvaluationReference()
        {
        }

    }
}