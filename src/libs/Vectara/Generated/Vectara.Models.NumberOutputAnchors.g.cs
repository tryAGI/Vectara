
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Prose describing what a level means, keyed by the level written as a decimal integer. Requires `integer` true and both bounds. Any subset of levels may be anchored. A key must lie inside `min` to `max`, with no sign and no leading zeros. Only the anchored levels are described to the judge.<br/>
    /// Example: {"1":"hostile or dismissive","3":"neutral but curt","5":"consistently courteous"}
    /// </summary>
    public sealed partial class NumberOutputAnchors
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}