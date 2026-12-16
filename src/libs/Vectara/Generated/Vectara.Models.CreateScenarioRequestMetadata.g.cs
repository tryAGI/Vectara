
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Arbitrary metadata associated with the scenario, used to organize the catalog.<br/>
    /// Default Value: {}
    /// </summary>
    public sealed partial class CreateScenarioRequestMetadata
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}