#nullable enable

namespace Vectara
{
    public partial interface IEvaluationRunsClient
    {
        /// <summary>
        /// List evaluation runs<br/>
        /// Lists the runs of an evaluation, newest first, without `setup` and `plan`. The filters are AND: a run is listed when it satisfies every one given.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="limit">
        /// Default Value: 10
        /// </param>
        /// <param name="pageKey"></param>
        /// <param name="status">
        /// Where a run is in its lifecycle.<br/>
        /// - `pending`: planned, and no session has started. A run waiting for the account's capacity stays `pending` until a slot frees.<br/>
        /// - `running`: playing or judging sessions.<br/>
        /// - `stopping`: stopping its running sessions, after a cancel or for the cause `end_reason` names, until none is running. It ends `cancelled` after a cancel, and otherwise as that cause says.<br/>
        /// - `completed`: every planned session is `judged` or `failed`.<br/>
        /// - `partial`: the run stopped before every session ended. `end_reason` says why.<br/>
        /// - `cancelled`: the run was cancelled.<br/>
        /// - `error`: the run itself failed. `end_reason` says why.<br/>
        /// A run that is `completed`, `partial`, `cancelled` or `error` has ended. New values may be added in later versions; clients must treat an unrecognized value as opaque.
        /// </param>
        /// <param name="agentKey">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
        /// <param name="metadataFilter"></param>
        /// <param name="evaluationKey"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.ListEvaluationRunsResponse> ListAsync(
            string evaluationKey,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            int? limit = default,
            string? pageKey = default,
            global::Vectara.EvaluationRunStatus? status = default,
            string? agentKey = default,
            string? metadataFilter = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List evaluation runs<br/>
        /// Lists the runs of an evaluation, newest first, without `setup` and `plan`. The filters are AND: a run is listed when it satisfies every one given.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="limit">
        /// Default Value: 10
        /// </param>
        /// <param name="pageKey"></param>
        /// <param name="status">
        /// Where a run is in its lifecycle.<br/>
        /// - `pending`: planned, and no session has started. A run waiting for the account's capacity stays `pending` until a slot frees.<br/>
        /// - `running`: playing or judging sessions.<br/>
        /// - `stopping`: stopping its running sessions, after a cancel or for the cause `end_reason` names, until none is running. It ends `cancelled` after a cancel, and otherwise as that cause says.<br/>
        /// - `completed`: every planned session is `judged` or `failed`.<br/>
        /// - `partial`: the run stopped before every session ended. `end_reason` says why.<br/>
        /// - `cancelled`: the run was cancelled.<br/>
        /// - `error`: the run itself failed. `end_reason` says why.<br/>
        /// A run that is `completed`, `partial`, `cancelled` or `error` has ended. New values may be added in later versions; clients must treat an unrecognized value as opaque.
        /// </param>
        /// <param name="agentKey">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
        /// <param name="metadataFilter"></param>
        /// <param name="evaluationKey"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.AutoSDKHttpResponse<global::Vectara.ListEvaluationRunsResponse>> ListAsResponseAsync(
            string evaluationKey,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            int? limit = default,
            string? pageKey = default,
            global::Vectara.EvaluationRunStatus? status = default,
            string? agentKey = default,
            string? metadataFilter = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}