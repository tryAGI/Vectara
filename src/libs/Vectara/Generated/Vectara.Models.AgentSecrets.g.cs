
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Agent-scoped secrets for the agent. On read, plain secret values, a `static` secret's `value` and an `oauth_client_credentials`<br/>
    /// secret's `client_secret` are masked (`****`). Plaintext is never returned. Reference a secret from a tool's `argument_override`<br/>
    /// via `{"$ref": "agent.secrets.&lt;name&gt;"}`. A plain secret resolves to its value in any field, and the tool may send it to any URL<br/>
    /// it calls. A typed secret resolves only in a built-in tool's credential field (the Kubernetes tools' `cluster_credential`,<br/>
    /// `web_get`'s `auth.token` and `auth.value`, and the GitHub, Slack, Box, Confluence and Jira token fields): a `static` secret to its<br/>
    /// value, and an `oauth_client_credentials` secret to an access token obtained with its credential, which the tool never receives.<br/>
    /// The tool sends it only to the secret's `destinations`. Any other reference to a typed secret fails the tool call.
    /// </summary>
    public sealed partial class AgentSecrets
    {
        /// <summary>
        /// Map of plain secret name to masked value. A plain secret is a string with no declared kind and no destinations, so a tool may send it to any URL it calls.<br/>
        /// Example: {"jira_api_token":"****","slack_webhook":"****"}
        /// </summary>
        /// <example>{"jira_api_token":"****","slack_webhook":"****"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("secrets")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Secrets { get; set; }

        /// <summary>
        /// Map of secret name to typed secret. `value` and `client_secret` are masked, and the remaining fields are returned as stored.<br/>
        /// Example: {"kube_cluster_credential":{"type":"oauth_client_credentials","client_id":"devops-agent","client_secret":"****","token_endpoint":"https://auth.example.com/oauth2/token","issuer":"https://auth.example.com","destinations":{"type":"allowed_urls","urls":["https://kube.example.com"]}}}
        /// </summary>
        /// <example>{"kube_cluster_credential":{"type":"oauth_client_credentials","client_id":"devops-agent","client_secret":"****","token_endpoint":"https://auth.example.com/oauth2/token","issuer":"https://auth.example.com","destinations":{"type":"allowed_urls","urls":["https://kube.example.com"]}}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("typed_secrets")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Vectara.TypedAgentSecret> TypedSecrets { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSecrets" /> class.
        /// </summary>
        /// <param name="secrets">
        /// Map of plain secret name to masked value. A plain secret is a string with no declared kind and no destinations, so a tool may send it to any URL it calls.<br/>
        /// Example: {"jira_api_token":"****","slack_webhook":"****"}
        /// </param>
        /// <param name="typedSecrets">
        /// Map of secret name to typed secret. `value` and `client_secret` are masked, and the remaining fields are returned as stored.<br/>
        /// Example: {"kube_cluster_credential":{"type":"oauth_client_credentials","client_id":"devops-agent","client_secret":"****","token_endpoint":"https://auth.example.com/oauth2/token","issuer":"https://auth.example.com","destinations":{"type":"allowed_urls","urls":["https://kube.example.com"]}}}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentSecrets(
            global::System.Collections.Generic.Dictionary<string, string> secrets,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.TypedAgentSecret> typedSecrets)
        {
            this.Secrets = secrets ?? throw new global::System.ArgumentNullException(nameof(secrets));
            this.TypedSecrets = typedSecrets ?? throw new global::System.ArgumentNullException(nameof(typedSecrets));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSecrets" /> class.
        /// </summary>
        public AgentSecrets()
        {
        }

    }
}