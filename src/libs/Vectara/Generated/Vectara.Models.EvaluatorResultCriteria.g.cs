
#nullable enable

namespace Vectara
{
    /// <summary>
    /// The result of each criterion asked on the session, keyed by criterion name. A criterion not asked there is absent; `not_asked` lists the ones skipped for their answer key.
    /// </summary>
    public sealed partial class EvaluatorResultCriteria
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}