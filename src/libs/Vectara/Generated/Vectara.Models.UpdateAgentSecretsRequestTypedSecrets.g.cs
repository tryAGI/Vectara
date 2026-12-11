
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Map of secret name to typed secret. A typed secret replaces the stored secret of that name as a whole. Values cannot be<br/>
    /// `null`; to remove a typed secret, map its name to `null` in `secrets`. A name in both `secrets` and `typed_secrets` is<br/>
    /// rejected with `400`.<br/>
    /// Example: {"kube_cluster_credential":{"type":"oauth_client_credentials","client_id":"devops-agent","client_secret":"s3cr3t...","token_endpoint":"https://auth.example.com/oauth2/token","issuer":"https://auth.example.com","destinations":{"type":"allowed_urls","urls":["https://kube.example.com"]}}}
    /// </summary>
    public sealed partial class UpdateAgentSecretsRequestTypedSecrets
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}