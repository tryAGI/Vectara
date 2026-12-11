
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Request body that updates the agent's secrets. Names present in `secrets` or `typed_secrets` are added or replaced, and a name<br/>
    /// may switch between a plain and a typed secret. Names absent from both maps are left unchanged. To remove a secret of either<br/>
    /// kind, map its name to `null` in `secrets`. Secrets are stored encrypted at rest.
    /// </summary>
    public sealed partial class UpdateAgentSecretsRequest
    {
        /// <summary>
        /// Map of secret name to plaintext value, or `null` to remove the stored secret of that name, plain or typed. Names not in the<br/>
        /// map are left unchanged.<br/>
        /// Example: {"jira_api_token":"ATATT3xFf...","old_token_to_remove":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}
        /// </summary>
        /// <example>{"jira_api_token":"ATATT3xFf...","old_token_to_remove":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("secrets")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string?> Secrets { get; set; }

        /// <summary>
        /// Map of secret name to typed secret. A typed secret replaces the stored secret of that name as a whole. Values cannot be<br/>
        /// `null`; to remove a typed secret, map its name to `null` in `secrets`. A name in both `secrets` and `typed_secrets` is<br/>
        /// rejected with `400`.<br/>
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
        /// Initializes a new instance of the <see cref="UpdateAgentSecretsRequest" /> class.
        /// </summary>
        /// <param name="secrets">
        /// Map of secret name to plaintext value, or `null` to remove the stored secret of that name, plain or typed. Names not in the<br/>
        /// map are left unchanged.<br/>
        /// Example: {"jira_api_token":"ATATT3xFf...","old_token_to_remove":"openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464"}
        /// </param>
        /// <param name="typedSecrets">
        /// Map of secret name to typed secret. A typed secret replaces the stored secret of that name as a whole. Values cannot be<br/>
        /// `null`; to remove a typed secret, map its name to `null` in `secrets`. A name in both `secrets` and `typed_secrets` is<br/>
        /// rejected with `400`.<br/>
        /// Example: {"kube_cluster_credential":{"type":"oauth_client_credentials","client_id":"devops-agent","client_secret":"s3cr3t...","token_endpoint":"https://auth.example.com/oauth2/token","issuer":"https://auth.example.com","destinations":{"type":"allowed_urls","urls":["https://kube.example.com"]}}}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateAgentSecretsRequest(
            global::System.Collections.Generic.Dictionary<string, string?> secrets,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.TypedAgentSecret>? typedSecrets)
        {
            this.Secrets = secrets ?? throw new global::System.ArgumentNullException(nameof(secrets));
            this.TypedSecrets = typedSecrets;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAgentSecretsRequest" /> class.
        /// </summary>
        public UpdateAgentSecretsRequest()
        {
        }

    }
}