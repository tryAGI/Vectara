
#nullable enable

namespace Vectara
{
    /// <summary>
    /// The schema that defines the expected input structure for the tool. A property marked `x-vectara-credential: true` holds a<br/>
    /// credential. Besides a plain value, it accepts a typed agent secret, referenced from the tool configuration's `argument_override`<br/>
    /// with `{"$ref": "agent.secrets.&lt;name&gt;"}`, which the tool sends only to the secret's `destinations`. A typed secret referenced from<br/>
    /// any other property fails the tool call.
    /// </summary>
    public sealed partial class ToolBaseInputSchema
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}