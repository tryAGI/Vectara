#nullable enable

namespace Vectara
{
    public partial interface IEvaluationRunsClient
    {
        /// <summary>
        /// List evaluation run results<br/>
        /// Lists a run's result rows, one for each session the run planned, with the results of every criterion asked on it, grouped by evaluator. Rows come in plan order: by scenario in the order the run resolved them, then by repeat, or newest session first on a run over existing sessions. Every row exists from the start of the run and keeps its place, so paging stays stable while the run proceeds. The filters are AND: a row is listed when it satisfies every one given.<br/>
        /// A row carries each answer and whether it passed. The platform computes no pass rate for a criterion, an evaluator, an aspect or a run. With `evaluator`, the list holds only the rows where at least one of its criteria is asked, and each row carries that evaluator's results alone.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="limit">
        /// Default Value: 10
        /// </param>
        /// <param name="pageKey"></param>
        /// <param name="scenarioKey">
        /// A unique key that identifies a scenario. Generated from the name when the caller does not choose one.<br/>
        /// Example: upgrade_plan
        /// </param>
        /// <param name="state">
        /// Where one session of a run stands.<br/>
        /// - `queued`: not started.<br/>
        /// - `running`: being played or judged.<br/>
        /// - `judged`: the session was graded, and at least one criterion asked on it came back other than `judge_error`, or none was asked. `evaluators` holds its results.<br/>
        /// - `failed`: the session ended without being judged, or with every criterion `judge_error`. `failure` says why.<br/>
        /// - `stopped`: the run ended before the session finished.<br/>
        /// New values may be added in later versions; clients must treat an unrecognized value as opaque.
        /// </param>
        /// <param name="evaluator">
        /// The name of an evaluator, unique among the evaluators of its evaluation.<br/>
        /// Example: retrieval_grader
        /// </param>
        /// <param name="excludeDetails">
        /// Default Value: false
        /// </param>
        /// <param name="evaluationKey"></param>
        /// <param name="runKey"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.ListEvaluationRunResultsResponse> ListResultsAsync(
            string evaluationKey,
            string runKey,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            int? limit = default,
            string? pageKey = default,
            string? scenarioKey = default,
            global::Vectara.EvaluationRunResultState? state = default,
            string? evaluator = default,
            bool? excludeDetails = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List evaluation run results<br/>
        /// Lists a run's result rows, one for each session the run planned, with the results of every criterion asked on it, grouped by evaluator. Rows come in plan order: by scenario in the order the run resolved them, then by repeat, or newest session first on a run over existing sessions. Every row exists from the start of the run and keeps its place, so paging stays stable while the run proceeds. The filters are AND: a row is listed when it satisfies every one given.<br/>
        /// A row carries each answer and whether it passed. The platform computes no pass rate for a criterion, an evaluator, an aspect or a run. With `evaluator`, the list holds only the rows where at least one of its criteria is asked, and each row carries that evaluator's results alone.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="limit">
        /// Default Value: 10
        /// </param>
        /// <param name="pageKey"></param>
        /// <param name="scenarioKey">
        /// A unique key that identifies a scenario. Generated from the name when the caller does not choose one.<br/>
        /// Example: upgrade_plan
        /// </param>
        /// <param name="state">
        /// Where one session of a run stands.<br/>
        /// - `queued`: not started.<br/>
        /// - `running`: being played or judged.<br/>
        /// - `judged`: the session was graded, and at least one criterion asked on it came back other than `judge_error`, or none was asked. `evaluators` holds its results.<br/>
        /// - `failed`: the session ended without being judged, or with every criterion `judge_error`. `failure` says why.<br/>
        /// - `stopped`: the run ended before the session finished.<br/>
        /// New values may be added in later versions; clients must treat an unrecognized value as opaque.
        /// </param>
        /// <param name="evaluator">
        /// The name of an evaluator, unique among the evaluators of its evaluation.<br/>
        /// Example: retrieval_grader
        /// </param>
        /// <param name="excludeDetails">
        /// Default Value: false
        /// </param>
        /// <param name="evaluationKey"></param>
        /// <param name="runKey"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.AutoSDKHttpResponse<global::Vectara.ListEvaluationRunResultsResponse>> ListResultsAsResponseAsync(
            string evaluationKey,
            string runKey,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            int? limit = default,
            string? pageKey = default,
            string? scenarioKey = default,
            global::Vectara.EvaluationRunResultState? state = default,
            string? evaluator = default,
            bool? excludeDetails = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}