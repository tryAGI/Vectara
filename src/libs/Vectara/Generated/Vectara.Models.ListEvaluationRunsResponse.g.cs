
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Response containing a list of evaluation runs with pagination metadata.
    /// </summary>
    public sealed partial class ListEvaluationRunsResponse
    {
        /// <summary>
        /// The page of runs, newest first, without `setup` and `plan`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("runs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vectara.EvaluationRun> Runs { get; set; }

        /// <summary>
        /// The standard metadata in the response of a list operation.<br/>
        /// Example: {"page_key":"eyJvZmZzZXQiOjF9"}
        /// </summary>
        /// <example>{"page_key":"eyJvZmZzZXQiOjF9"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.ListMetadata Metadata { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListEvaluationRunsResponse" /> class.
        /// </summary>
        /// <param name="runs">
        /// The page of runs, newest first, without `setup` and `plan`.
        /// </param>
        /// <param name="metadata">
        /// The standard metadata in the response of a list operation.<br/>
        /// Example: {"page_key":"eyJvZmZzZXQiOjF9"}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListEvaluationRunsResponse(
            global::System.Collections.Generic.IList<global::Vectara.EvaluationRun> runs,
            global::Vectara.ListMetadata metadata)
        {
            this.Runs = runs ?? throw new global::System.ArgumentNullException(nameof(runs));
            this.Metadata = metadata ?? throw new global::System.ArgumentNullException(nameof(metadata));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListEvaluationRunsResponse" /> class.
        /// </summary>
        public ListEvaluationRunsResponse()
        {
        }

    }
}