
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Request to update a session as an end user. This is a partial update, so a field left out of the request keeps its current value.
    /// </summary>
    public sealed partial class UpdateEndUserSessionRequest
    {
        /// <summary>
        /// A short description of the session's purpose. Pass an empty string to suppress auto-generation.<br/>
        /// Example: Widget installation troubleshooting
        /// </summary>
        /// <example>Widget installation troubleshooting</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateEndUserSessionRequest" /> class.
        /// </summary>
        /// <param name="description">
        /// A short description of the session's purpose. Pass an empty string to suppress auto-generation.<br/>
        /// Example: Widget installation troubleshooting
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateEndUserSessionRequest(
            string? description)
        {
            this.Description = description;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateEndUserSessionRequest" /> class.
        /// </summary>
        public UpdateEndUserSessionRequest()
        {
        }

    }
}