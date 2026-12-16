
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Arbitrary metadata associated with the run. It is set when the run starts and cannot be changed afterwards.
    /// </summary>
    public sealed partial class CreateEvaluationRunRequestMetadata
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}