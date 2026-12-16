#nullable enable

namespace Vectara
{
    public partial interface IEvaluationsClient
    {
        /// <summary>
        /// Delete evaluation<br/>
        /// Permanently deletes an evaluation with its runs and their result rows. The delete answers once the evaluation and its runs are marked for deletion; from then on every read of them answers 404, and its runs that have not ended are cancelled. Each run still playing or judging is deleted once it has stopped, which takes as long as its running sessions take to stop, and a run that had already ended is deleted by a cleanup that runs every five minutes; the evaluation goes with its last run, and until then its key stays taken, so creating an evaluation under it answers 409. When a run is deleted, every session it created is deleted too: each play's target and simulator sessions, each judge session, and every session those sessions created, such as a sub-agent's session, the session a conversation was handed over to, or the judge of a hook's agent condition. So is every simulation it played. The sessions disappear from every read then, and their events are purged later. The existing sessions a run judged, and the simulations that produced them, were not created by it, and stay.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="evaluationKey"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteAsync(
            string evaluationKey,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete evaluation<br/>
        /// Permanently deletes an evaluation with its runs and their result rows. The delete answers once the evaluation and its runs are marked for deletion; from then on every read of them answers 404, and its runs that have not ended are cancelled. Each run still playing or judging is deleted once it has stopped, which takes as long as its running sessions take to stop, and a run that had already ended is deleted by a cleanup that runs every five minutes; the evaluation goes with its last run, and until then its key stays taken, so creating an evaluation under it answers 409. When a run is deleted, every session it created is deleted too: each play's target and simulator sessions, each judge session, and every session those sessions created, such as a sub-agent's session, the session a conversation was handed over to, or the judge of a hook's agent condition. So is every simulation it played. The sessions disappear from every read then, and their events are purged later. The existing sessions a run judged, and the simulations that produced them, were not created by it, and stay.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="evaluationKey"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.AutoSDKHttpResponse> DeleteAsResponseAsync(
            string evaluationKey,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}