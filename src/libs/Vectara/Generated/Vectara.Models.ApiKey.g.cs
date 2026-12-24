
#nullable enable

namespace Vectara
{
    /// <summary>
    /// An API key used to authenticate and authorize requests to the Vectara platform.
    /// </summary>
    public sealed partial class ApiKey
    {
        /// <summary>
        /// The ID of the API key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The human-readable name of the API key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The key used in API requests. Only the response that creates the key includes it, so store it securely when you create the key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secret_key")]
        public string? SecretKey { get; set; }

        /// <summary>
        /// The key type prefix followed by `***`, such as `vk1q_***`. It cannot authenticate requests and does not identify the key; use `id` for that.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("masked_secret_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MaskedSecretKey { get; set; }

        /// <summary>
        /// Indicates whether the API key is enabled.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// Customer-level roles for this API key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_roles")]
        public global::System.Collections.Generic.IList<global::Vectara.ApiRole>? ApiRoles { get; set; }

        /// <summary>
        /// The role of the API key. A `personal` key has the same permissions as its owner. The `serving` and `serving_and_indexing` values are deprecated for creation: use `api_roles` instead.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_key_role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.ApiKeyRoleJsonConverter))]
        public global::Vectara.ApiKeyRole? ApiKeyRole { get; set; }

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
        /// The actions a principal can take on the Vectara platform.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_policy")]
        public global::Vectara.ApiPolicy? ApiPolicy { get; set; }

        /// <summary>
        /// When the key stops working. Absent only for a key created before keys expired, until it is given a deadline.<br/>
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
        /// Initializes a new instance of the <see cref="ApiKey" /> class.
        /// </summary>
        /// <param name="id">
        /// The ID of the API key.
        /// </param>
        /// <param name="name">
        /// The human-readable name of the API key.
        /// </param>
        /// <param name="maskedSecretKey">
        /// The key type prefix followed by `***`, such as `vk1q_***`. It cannot authenticate requests and does not identify the key; use `id` for that.
        /// </param>
        /// <param name="secretKey">
        /// The key used in API requests. Only the response that creates the key includes it, so store it securely when you create the key.
        /// </param>
        /// <param name="enabled">
        /// Indicates whether the API key is enabled.
        /// </param>
        /// <param name="apiRoles">
        /// Customer-level roles for this API key.
        /// </param>
        /// <param name="apiKeyRole">
        /// The role of the API key. A `personal` key has the same permissions as its owner. The `serving` and `serving_and_indexing` values are deprecated for creation: use `api_roles` instead.
        /// </param>
        /// <param name="corpusRoles">
        /// Corpus-specific role assignments for this API key.
        /// </param>
        /// <param name="agentRoles">
        /// Agent-specific role assignments for this API key.
        /// </param>
        /// <param name="apiPolicy">
        /// The actions a principal can take on the Vectara platform.
        /// </param>
        /// <param name="expiresAt">
        /// When the key stops working. Absent only for a key created before keys expired, until it is given a deadline.<br/>
        /// Example: 2027-03-16T00:00:00Z
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApiKey(
            string id,
            string name,
            string maskedSecretKey,
            string? secretKey,
            bool? enabled,
            global::System.Collections.Generic.IList<global::Vectara.ApiRole>? apiRoles,
            global::Vectara.ApiKeyRole? apiKeyRole,
            global::System.Collections.Generic.IList<global::Vectara.CorpusRole>? corpusRoles,
            global::System.Collections.Generic.IList<global::Vectara.AgentRole>? agentRoles,
            global::Vectara.ApiPolicy? apiPolicy,
            global::System.DateTime? expiresAt)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.SecretKey = secretKey;
            this.MaskedSecretKey = maskedSecretKey ?? throw new global::System.ArgumentNullException(nameof(maskedSecretKey));
            this.Enabled = enabled;
            this.ApiRoles = apiRoles;
            this.ApiKeyRole = apiKeyRole;
            this.CorpusRoles = corpusRoles;
            this.AgentRoles = agentRoles;
            this.ApiPolicy = apiPolicy;
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKey" /> class.
        /// </summary>
        public ApiKey()
        {
        }

    }
}