
#nullable enable

namespace Vectara
{
    /// <summary>
    /// The scenario's `expected` as it stood when the simulation was created, so a later edit of the scenario does not change what this run is graded against.<br/>
    /// Empty when the scenario carried no answer key.<br/>
    /// Included only in responses<br/>
    /// Example: {"tool":"upgrade_subscription","answer":"The plan is now annual."}
    /// </summary>
    public sealed partial class SimulationExpected
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}