
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Arbitrary metadata associated with the scenario, used to organize the catalog.<br/>
    /// Omit it to clear the scenario's existing metadata; a full replace does not preserve values absent from the request.<br/>
    /// Default Value: {}
    /// </summary>
    public sealed partial class UpdateScenarioRequestMetadata
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}