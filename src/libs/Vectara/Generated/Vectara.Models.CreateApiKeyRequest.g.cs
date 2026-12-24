
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// Request to create a new API key for authenticating with the platform.
    /// </summary>
    public sealed partial class CreateApiKeyRequest
    {
        /// <summary>
        /// The human-readable name of the API key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Customer-level roles for this API key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_roles")]
        public global::System.Collections.Generic.IList<global::Vectara.ApiRole>? ApiRoles { get; set; }

        /// <summary>
        /// Set to `personal` to create a personal API key. The `serving` and `serving_and_indexing` values are deprecated: use `api_roles` instead.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_key_role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.ApiKeyRoleJsonConverter))]
        public global::Vectara.ApiKeyRole? ApiKeyRole { get; set; }

        /// <summary>
        /// Deprecated: Use corpus_roles instead. Corpora this API key has roles on.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("corpus_keys")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public global::System.Collections.Generic.IList<string>? CorpusKeys { get; set; }

        /// <summary>
        /// Corpus-specific role assignments for this API key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("corpus_roles")]
        public global::System.Collections.Generic.IList<global::Vectara.CorpusRole>? CorpusRoles { get; set; }

        /// <summary>
        /// Agent-specific role assignments for this API key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_roles")]
        public global::System.Collections.Generic.IList<global::Vectara.AgentRole>? AgentRoles { get; set; }

        /// <summary>
        /// When the key stops working. Defaults to the deployment's default lifetime for the key's role after creation;<br/>
        /// an expiry past the deployment's maximum lifetime is refused.<br/>
        /// Example: 2027-03-16T00:00:00Z
        /// </summary>
        /// <example>2027-03-16T00:00:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateApiKeyRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// The human-readable name of the API key.
        /// </param>
        /// <param name="apiRoles">
        /// Customer-level roles for this API key.
        /// </param>
        /// <param name="apiKeyRole">
        /// Set to `personal` to create a personal API key. The `serving` and `serving_and_indexing` values are deprecated: use `api_roles` instead.
        /// </param>
        /// <param name="corpusRoles">
        /// Corpus-specific role assignments for this API key.
        /// </param>
        /// <param name="agentRoles">
        /// Agent-specific role assignments for this API key.
        /// </param>
        /// <param name="expiresAt">
        /// When the key stops working. Defaults to the deployment's default lifetime for the key's role after creation;<br/>
        /// an expiry past the deployment's maximum lifetime is refused.<br/>
        /// Example: 2027-03-16T00:00:00Z
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateApiKeyRequest(
            string name,
            global::System.Collections.Generic.IList<global::Vectara.ApiRole>? apiRoles,
            global::Vectara.ApiKeyRole? apiKeyRole,
            global::System.Collections.Generic.IList<global::Vectara.CorpusRole>? corpusRoles,
            global::System.Collections.Generic.IList<global::Vectara.AgentRole>? agentRoles,
            global::System.DateTime? expiresAt)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.ApiRoles = apiRoles;
            this.ApiKeyRole = apiKeyRole;
            this.CorpusRoles = corpusRoles;
            this.AgentRoles = agentRoles;
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateApiKeyRequest" /> class.
        /// </summary>
        public CreateApiKeyRequest()
        {
        }

    }
}