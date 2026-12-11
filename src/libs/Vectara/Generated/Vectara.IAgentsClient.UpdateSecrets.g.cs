#nullable enable

namespace Vectara
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Update agent secrets<br/>
        /// Updates the agent's secrets. Names present in the map are added or replaced. Names absent from the map are left unchanged.<br/>
        /// A name mapped to `null` is removed.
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
        global::System.Threading.Tasks.Task<global::Vectara.AgentSecrets> UpdateSecretsAsync(
            string agentKey,

            global::Vectara.UpdateAgentSecretsRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update agent secrets<br/>
        /// Updates the agent's secrets. Names present in the map are added or replaced. Names absent from the map are left unchanged.<br/>
        /// A name mapped to `null` is removed.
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
        global::System.Threading.Tasks.Task<global::Vectara.AutoSDKHttpResponse<global::Vectara.AgentSecrets>> UpdateSecretsAsResponseAsync(
            string agentKey,

            global::Vectara.UpdateAgentSecretsRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update agent secrets<br/>
        /// Updates the agent's secrets. Names present in the map are added or replaced. Names absent from the map are left unchanged.<br/>
        /// A name mapped to `null` is removed.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="agentKey">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.AgentSecrets> UpdateSecretsAsync(
            string agentKey,
            global::System.Collections.Generic.Dictionary<string, string?> secrets,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.TypedAgentSecret>? typedSecrets = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}