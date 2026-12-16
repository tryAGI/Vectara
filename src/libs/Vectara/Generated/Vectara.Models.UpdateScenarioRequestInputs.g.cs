
#nullable enable

namespace Vectara
{
    /// <summary>
    /// The input graph, keyed by input name. `first_input_name` and every `goto` rule's `input_name` must reference a key present here.
    /// </summary>
    public sealed partial class UpdateScenarioRequestInputs
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}