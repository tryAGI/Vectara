
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Request body that replaces the agent's secrets. The submitted `secrets` and `typed_secrets` together fully replace the stored set;<br/>
    /// an omitted `typed_secrets` counts as empty. Names in neither map are removed. Secrets are stored encrypted at rest.
    /// </summary>
    public sealed partial class ReplaceAgentSecretsRequest
    {
        /// <summary>
        /// Map of plain secret name to plaintext value.<br/>
        /// Example: {"jira_api_token":"ATATT3xFf..."}
        /// </summary>
        /// <example>{"jira_api_token":"ATATT3xFf..."}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("secrets")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Secrets { get; set; }

        /// <summary>
        /// Map of secret name to typed secret. A name in both `secrets` and `typed_secrets` is rejected with `400`.<br/>
        /// Example: {"kube_cluster_credential":{"type":"oauth_client_credentials","client_id":"devops-agent","client_secret":"s3cr3t...","token_endpoint":"https://auth.example.com/oauth2/token","issuer":"https://auth.example.com","destinations":{"type":"allowed_urls","urls":["https://kube.example.com"]}}}
        /// </summary>
        /// <example>{"kube_cluster_credential":{"type":"oauth_client_credentials","client_id":"devops-agent","client_secret":"s3cr3t...","token_endpoint":"https://auth.example.com/oauth2/token","issuer":"https://auth.example.com","destinations":{"type":"allowed_urls","urls":["https://kube.example.com"]}}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("typed_secrets")]
        public global::System.Collections.Generic.Dictionary<string, global::Vectara.TypedAgentSecret>? TypedSecrets { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ReplaceAgentSecretsRequest" /> class.
        /// </summary>
        /// <param name="secrets">
        /// Map of plain secret name to plaintext value.<br/>
        /// Example: {"jira_api_token":"ATATT3xFf..."}
        /// </param>
        /// <param name="typedSecrets">
        /// Map of secret name to typed secret. A name in both `secrets` and `typed_secrets` is rejected with `400`.<br/>
        /// Example: {"kube_cluster_credential":{"type":"oauth_client_credentials","client_id":"devops-agent","client_secret":"s3cr3t...","token_endpoint":"https://auth.example.com/oauth2/token","issuer":"https://auth.example.com","destinations":{"type":"allowed_urls","urls":["https://kube.example.com"]}}}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReplaceAgentSecretsRequest(
            global::System.Collections.Generic.Dictionary<string, string> secrets,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.TypedAgentSecret>? typedSecrets)
        {
            this.Secrets = secrets ?? throw new global::System.ArgumentNullException(nameof(secrets));
            this.TypedSecrets = typedSecrets;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReplaceAgentSecretsRequest" /> class.
        /// </summary>
        public ReplaceAgentSecretsRequest()
        {
        }

    }
}