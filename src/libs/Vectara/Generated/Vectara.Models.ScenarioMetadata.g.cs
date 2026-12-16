
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Arbitrary metadata associated with the scenario, used to organize the catalog and to find it again with `listScenarios`' `metadata_filter`. The agent under test does not see it.<br/>
    /// Example: {"suite":"regression","area":"billing"}
    /// </summary>
    public sealed partial class ScenarioMetadata
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}