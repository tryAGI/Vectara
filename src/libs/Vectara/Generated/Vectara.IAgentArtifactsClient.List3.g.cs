#nullable enable

namespace Vectara
{
    public partial interface IAgentArtifactsClient
    {
        /// <summary>
        /// List session artifacts<br/>
        /// Lists all artifacts stored in a specific agent session, with cursor-based pagination. Artifacts are files that the user uploads or that the agent generates within a session. The response lists the files in a session but does not include the file content.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="agentKey">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
        /// <param name="sessionKey">
        /// A unique key that identifies an agent session.<br/>
        /// Example: customer_support_chat
        /// </param>
        /// <param name="metadataFilter">
        /// Example: source = 'user_upload' AND page_count &gt;= 10
        /// </param>
        /// <param name="limit">
        /// Default Value: 10
        /// </param>
        /// <param name="pageKey"></param>
        /// <param name="sortBy">
        /// Default Value: created_at
        /// </param>
        /// <param name="orderBy">
        /// Default Value: desc
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.ListSessionArtifactsResponse> List3Async(
            string agentKey,
            string sessionKey,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            string? metadataFilter = default,
            int? limit = default,
            string? pageKey = default,
            global::Vectara.ListSessionArtifactsSortBy? sortBy = default,
            global::Vectara.ListSessionArtifactsOrderBy? orderBy = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List session artifacts<br/>
        /// Lists all artifacts stored in a specific agent session, with cursor-based pagination. Artifacts are files that the user uploads or that the agent generates within a session. The response lists the files in a session but does not include the file content.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="agentKey">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
        /// <param name="sessionKey">
        /// A unique key that identifies an agent session.<br/>
        /// Example: customer_support_chat
        /// </param>
        /// <param name="metadataFilter">
        /// Example: source = 'user_upload' AND page_count &gt;= 10
        /// </param>
        /// <param name="limit">
        /// Default Value: 10
        /// </param>
        /// <param name="pageKey"></param>
        /// <param name="sortBy">
        /// Default Value: created_at
        /// </param>
        /// <param name="orderBy">
        /// Default Value: desc
        /// </param>
        /// <param name="destination">The buffer writer the declared base64 payload is decoded into incrementally, without materializing the response model or a payload array. Array payloads concatenate in document order; a missing or null payload writes nothing. If the call fails after some payload was decoded, the destination may already contain a partial payload.</param>
        /// <returns>The number of payload bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> List3WriteToAsync(
            string agentKey,
            string sessionKey,
            global::System.Buffers.IBufferWriter<byte> destination,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            string? metadataFilter = default,
            int? limit = default,
            string? pageKey = default,
            global::Vectara.ListSessionArtifactsSortBy? sortBy = default,
            global::Vectara.ListSessionArtifactsOrderBy? orderBy = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List session artifacts<br/>
        /// Lists all artifacts stored in a specific agent session, with cursor-based pagination. Artifacts are files that the user uploads or that the agent generates within a session. The response lists the files in a session but does not include the file content.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="agentKey">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
        /// <param name="sessionKey">
        /// A unique key that identifies an agent session.<br/>
        /// Example: customer_support_chat
        /// </param>
        /// <param name="metadataFilter">
        /// Example: source = 'user_upload' AND page_count &gt;= 10
        /// </param>
        /// <param name="limit">
        /// Default Value: 10
        /// </param>
        /// <param name="pageKey"></param>
        /// <param name="sortBy">
        /// Default Value: created_at
        /// </param>
        /// <param name="orderBy">
        /// Default Value: desc
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.AutoSDKHttpResponse<global::Vectara.ListSessionArtifactsResponse>> List3AsResponseAsync(
            string agentKey,
            string sessionKey,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            string? metadataFilter = default,
            int? limit = default,
            string? pageKey = default,
            global::Vectara.ListSessionArtifactsSortBy? sortBy = default,
            global::Vectara.ListSessionArtifactsOrderBy? orderBy = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}