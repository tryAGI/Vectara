
#nullable enable

namespace Vectara
{
    /// <summary>
    /// One evaluator of an aspect: all of its criteria, or the ones `criteria` names.
    /// </summary>
    public sealed partial class AspectMember
    {
        /// <summary>
        /// The name of an evaluator, unique among the evaluators of its evaluation.<br/>
        /// Example: retrieval_grader
        /// </summary>
        /// <example>retrieval_grader</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluator")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Evaluator { get; set; }

        /// <summary>
        /// The criteria of `evaluator` the aspect reads, each name once. A save refuses a name that is not a criterion of that evaluator. Omitted means every criterion of the evaluator, including ones added later. A save refuses an empty list.<br/>
        /// Example: [called_search]
        /// </summary>
        /// <example>[called_search]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        public global::System.Collections.Generic.IList<string>? Criteria { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AspectMember" /> class.
        /// </summary>
        /// <param name="evaluator">
        /// The name of an evaluator, unique among the evaluators of its evaluation.<br/>
        /// Example: retrieval_grader
        /// </param>
        /// <param name="criteria">
        /// The criteria of `evaluator` the aspect reads, each name once. A save refuses a name that is not a criterion of that evaluator. Omitted means every criterion of the evaluator, including ones added later. A save refuses an empty list.<br/>
        /// Example: [called_search]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AspectMember(
            string evaluator,
            global::System.Collections.Generic.IList<string>? criteria)
        {
            this.Evaluator = evaluator ?? throw new global::System.ArgumentNullException(nameof(evaluator));
            this.Criteria = criteria;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AspectMember" /> class.
        /// </summary>
        public AspectMember()
        {
        }

    }
}