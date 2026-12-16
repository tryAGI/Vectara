
#nullable enable

namespace Vectara
{
    /// <summary>
    /// The failed sessions, counted by failure code. A code with no failed session is absent.<br/>
    /// Example: {"timeout":1}
    /// </summary>
    public sealed partial class EvaluationRunFailures
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}