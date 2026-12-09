
#nullable enable

namespace Vectara
{
    /// <summary>
    /// An OAuth application client configuration used for authentication.
    /// </summary>
    public sealed partial class AppClient
    {
        /// <summary>
        /// The Vectara App Client ID. This ID is not used during an OAuth flow. Use this ID within the Vectara API.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The human-readable name of the App Client.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Description of the App Client.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The client ID used with the OAuth flow.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ClientId { get; set; }

        /// <summary>
        /// The client secret used in API requests. Only the response that creates the App Client includes it, so store it securely when you create the client.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_secret")]
        public string? ClientSecret { get; set; }

        /// <summary>
        /// The API roles attached to the App Client.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_roles")]
        public global::System.Collections.Generic.IList<global::Vectara.ApiRole>? ApiRoles { get; set; }

        /// <summary>
        /// Corpus-specific role assignments for this App Client.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("corpus_roles")]
        public global::System.Collections.Generic.IList<global::Vectara.CorpusRole>? CorpusRoles { get; set; }

        /// <summary>
        /// Agent-specific role assignments for this App Client.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_roles")]
        public global::System.Collections.Generic.IList<global::Vectara.AgentRole>? AgentRoles { get; set; }

        /// <summary>
        /// The actions a principal can take on the Vectara platform.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_policy")]
        public global::Vectara.ApiPolicy? ApiPolicy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AppClient" /> class.
        /// </summary>
        /// <param name="id">
        /// The Vectara App Client ID. This ID is not used during an OAuth flow. Use this ID within the Vectara API.
        /// </param>
        /// <param name="name">
        /// The human-readable name of the App Client.
        /// </param>
        /// <param name="clientId">
        /// The client ID used with the OAuth flow.
        /// </param>
        /// <param name="description">
        /// Description of the App Client.
        /// </param>
        /// <param name="clientSecret">
        /// The client secret used in API requests. Only the response that creates the App Client includes it, so store it securely when you create the client.
        /// </param>
        /// <param name="apiRoles">
        /// The API roles attached to the App Client.
        /// </param>
        /// <param name="corpusRoles">
        /// Corpus-specific role assignments for this App Client.
        /// </param>
        /// <param name="agentRoles">
        /// Agent-specific role assignments for this App Client.
        /// </param>
        /// <param name="apiPolicy">
        /// The actions a principal can take on the Vectara platform.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AppClient(
            string id,
            string name,
            string clientId,
            string? description,
            string? clientSecret,
            global::System.Collections.Generic.IList<global::Vectara.ApiRole>? apiRoles,
            global::System.Collections.Generic.IList<global::Vectara.CorpusRole>? corpusRoles,
            global::System.Collections.Generic.IList<global::Vectara.AgentRole>? agentRoles,
            global::Vectara.ApiPolicy? apiPolicy)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.ClientId = clientId ?? throw new global::System.ArgumentNullException(nameof(clientId));
            this.ClientSecret = clientSecret;
            this.ApiRoles = apiRoles;
            this.CorpusRoles = corpusRoles;
            this.AgentRoles = agentRoles;
            this.ApiPolicy = apiPolicy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AppClient" /> class.
        /// </summary>
        public AppClient()
        {
        }

    }
}