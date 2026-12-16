
#nullable enable

namespace Vectara
{
    /// <summary>
    /// The input graph, keyed by input name. Every `first_input_name` and every `goto` rule's<br/>
    /// `input_name` must reference a key present here. The request rejects catch-all `goto`<br/>
    /// cycles that pass only through `exact` inputs as non-terminating. A cycle through a<br/>
    /// `simulated` input — such as a self-edge — is legal, because the simulator can always end the session.
    /// </summary>
    public sealed partial class ScenarioInputs
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}