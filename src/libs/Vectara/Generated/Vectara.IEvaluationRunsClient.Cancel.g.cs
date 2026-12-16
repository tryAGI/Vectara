#nullable enable

namespace Vectara
{
    public partial interface IEvaluationRunsClient
    {
        /// <summary>
        /// Cancel evaluation run<br/>
        /// Cancels a run. A run that has not started (`pending`) ends `cancelled` at once, with every row `stopped`. A `running` run goes to `stopping` and then to `cancelled`: it stops starting sessions, then asks each running session to stop, which stops its play or judge and the sessions those started. It cannot stop a session it did not create, such as an earlier session that one of its agents resumed. A run stays `stopping` until every running session has stopped, which takes as long as the slowest of them takes to stop its play or judge; a session the platform lost track of fails with `infrastructure` at the run's next check, about every 30 seconds. Result rows already written are kept, and the rows of sessions that did not finish become `stopped`. Cancelling a run that is already `stopping` or `cancelled` changes nothing and answers 202 with the run as it stands. A run stopping after an earlier cancel still ends `cancelled`. A run stopping for the cause its `end_reason` names keeps it, and still ends as that cause says, `partial` or `error`.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="evaluationKey"></param>
        /// <param name="runKey"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.EvaluationRun> CancelAsync(
            string evaluationKey,
            string runKey,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Cancel evaluation run<br/>
        /// Cancels a run. A run that has not started (`pending`) ends `cancelled` at once, with every row `stopped`. A `running` run goes to `stopping` and then to `cancelled`: it stops starting sessions, then asks each running session to stop, which stops its play or judge and the sessions those started. It cannot stop a session it did not create, such as an earlier session that one of its agents resumed. A run stays `stopping` until every running session has stopped, which takes as long as the slowest of them takes to stop its play or judge; a session the platform lost track of fails with `infrastructure` at the run's next check, about every 30 seconds. Result rows already written are kept, and the rows of sessions that did not finish become `stopped`. Cancelling a run that is already `stopping` or `cancelled` changes nothing and answers 202 with the run as it stands. A run stopping after an earlier cancel still ends `cancelled`. A run stopping for the cause its `end_reason` names keeps it, and still ends as that cause says, `partial` or `error`.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="evaluationKey"></param>
        /// <param name="runKey"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.AutoSDKHttpResponse<global::Vectara.EvaluationRun>> CancelAsResponseAsync(
            string evaluationKey,
            string runKey,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}