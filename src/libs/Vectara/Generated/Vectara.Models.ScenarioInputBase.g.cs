
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Common fields shared by every scenario input regardless of type.
    /// </summary>
    public sealed partial class ScenarioInputBase
    {
        /// <summary>
        /// Routing rules evaluated after the target responds. Optional: when omitted, or when no<br/>
        /// rule matches, the session ends with end reason `no_next_matched`. A catch-all `goto`<br/>
        /// back to the same input (a self-edge) keeps a `simulated` input improvising; the simulator can<br/>
        /// still end the session via its `stop` output.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next")]
        public global::System.Collections.Generic.IList<global::Vectara.ScenarioNext>? Next { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioInputBase" /> class.
        /// </summary>
        /// <param name="next">
        /// Routing rules evaluated after the target responds. Optional: when omitted, or when no<br/>
        /// rule matches, the session ends with end reason `no_next_matched`. A catch-all `goto`<br/>
        /// back to the same input (a self-edge) keeps a `simulated` input improvising; the simulator can<br/>
        /// still end the session via its `stop` output.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ScenarioInputBase(
            global::System.Collections.Generic.IList<global::Vectara.ScenarioNext>? next)
        {
            this.Next = next;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioInputBase" /> class.
        /// </summary>
        public ScenarioInputBase()
        {
        }

    }
}