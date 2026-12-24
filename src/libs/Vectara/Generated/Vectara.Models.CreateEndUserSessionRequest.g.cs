
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Request to create a session or conversation as an end user. The session or conversation belongs to the authenticated caller and is accessed through the alias it was created on.<br/>
    /// `connector_id` names the widget connector whose settings apply: `session_tti_minutes` sets how long a session can stay idle, and `revealed_output_types` sets which additional event types the end user can see.<br/>
    /// The connector must be enabled and created on the addressed alias. Otherwise the request returns `400`, or `404` for an anonymous visitor.<br/>
    /// Anonymous visitors can use the connector only when its `public_access` is `true`. Otherwise the request returns `403`.<br/>
    /// A visitor ID is valid for all of the customer's widget connectors that admit anonymous visitors.
    /// </summary>
    public sealed partial class CreateEndUserSessionRequest
    {
        /// <summary>
        /// The globally unique identifier of a connector.<br/>
        /// Example: con_support_9f3a1c2b4d5e6f708192a3b4c5d6e7f8
        /// </summary>
        /// <example>con_support_9f3a1c2b4d5e6f708192a3b4c5d6e7f8</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("connector_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ConnectorId { get; set; }

        /// <summary>
        /// Human-readable name for the session. Platform-generated if omitted.<br/>
        /// Example: Customer Support Session
        /// </summary>
        /// <example>Customer Support Session</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// A short description of the session's purpose. If omitted, the platform generates one from an input message that has text, unless the agent's `session_description.enabled` is false.<br/>
        /// Example: Helping customer troubleshoot widget installation issues
        /// </summary>
        /// <example>Helping customer troubleshoot widget installation issues</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateEndUserSessionRequest" /> class.
        /// </summary>
        /// <param name="connectorId">
        /// The globally unique identifier of a connector.<br/>
        /// Example: con_support_9f3a1c2b4d5e6f708192a3b4c5d6e7f8
        /// </param>
        /// <param name="name">
        /// Human-readable name for the session. Platform-generated if omitted.<br/>
        /// Example: Customer Support Session
        /// </param>
        /// <param name="description">
        /// A short description of the session's purpose. If omitted, the platform generates one from an input message that has text, unless the agent's `session_description.enabled` is false.<br/>
        /// Example: Helping customer troubleshoot widget installation issues
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateEndUserSessionRequest(
            string connectorId,
            string? name,
            string? description)
        {
            this.ConnectorId = connectorId ?? throw new global::System.ArgumentNullException(nameof(connectorId));
            this.Name = name;
            this.Description = description;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateEndUserSessionRequest" /> class.
        /// </summary>
        public CreateEndUserSessionRequest()
        {
        }

    }
}