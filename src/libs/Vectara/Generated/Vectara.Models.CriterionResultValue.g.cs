
#nullable enable

namespace Vectara
{
    /// <summary>
    /// The answer, present only when `status` is `ok`. For an `agent` criterion, typed by its `output`: a boolean for `binary`, a number for `number`, and an array of label names for `labels`, also when one label is selected. For a `userfn` criterion, the expression's boolean value.
    /// </summary>
    public sealed partial class CriterionResultValue
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}