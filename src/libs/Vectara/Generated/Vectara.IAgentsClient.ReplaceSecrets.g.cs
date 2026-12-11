#nullable enable

namespace Vectara
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Replace agent secrets<br/>
        /// Replaces the agent's secrets. The submitted map fully replaces the previous set. Names not in the request are removed.<br/>
        /// Secrets are stored encrypted at rest.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="agentKey">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.AgentSecrets> ReplaceSecretsAsync(
            string agentKey,

            global::Vectara.ReplaceAgentSecretsRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace agent secrets<br/>
        /// Replaces the agent's secrets. The submitted map fully replaces the previous set. Names not in the request are removed.<br/>
        /// Secrets are stored encrypted at rest.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="agentKey">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.AutoSDKHttpResponse<global::Vectara.AgentSecrets>> ReplaceSecretsAsResponseAsync(
            string agentKey,

            global::Vectara.ReplaceAgentSecretsRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace agent secrets<br/>
        /// Replaces the agent's secrets. The submitted map fully replaces the previous set. Names not in the request are removed.<br/>
        /// Secrets are stored encrypted at rest.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="agentKey">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
        /// <param name="secrets">
        /// Map of plain secret name to plaintext value.<br/>
        /// Example: {"jira_api_token":"ATATT3xFf..."}
        /// </param>
        /// <param name="typedSecrets">
        /// Map of secret name to typed secret. A name in both `secrets` and `typed_secrets` is rejected with `400`.<br/>
        /// Example: {"kube_cluster_credential":{"type":"oauth_client_credentials","client_id":"devops-agent","client_secret":"s3cr3t...","token_endpoint":"https://auth.example.com/oauth2/token","issuer":"https://auth.example.com","destinations":{"type":"allowed_urls","urls":["https://kube.example.com"]}}}
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.AgentSecrets> ReplaceSecretsAsync(
            string agentKey,
            global::System.Collections.Generic.Dictionary<string, string> secrets,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.TypedAgentSecret>? typedSecrets = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}