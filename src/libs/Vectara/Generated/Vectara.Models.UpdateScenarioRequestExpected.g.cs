
#nullable enable

namespace Vectara
{
    /// <summary>
    /// The answer key that evaluations check the scenario's simulations against. A judge is shown only the top-level fields that a criterion lists in `expected_fields`, and a `userfn` criterion reads a field as `$.expected.&lt;field&gt;`. Omit it to clear it; earlier simulations keep their copy. At most 16 KiB.<br/>
    /// Keys are identifiers (`^[a-z][a-z0-9_]*$`), values are strings, numbers, booleans, arrays or objects of those, nested at most 3 levels, no nulls.<br/>
    /// Example: {"tool":"upgrade_subscription","answer":"The plan is now annual."}
    /// </summary>
    public sealed partial class UpdateScenarioRequestExpected
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}