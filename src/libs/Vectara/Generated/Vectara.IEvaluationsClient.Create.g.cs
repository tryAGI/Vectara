#nullable enable

namespace Vectara
{
    public partial interface IEvaluationsClient
    {
        /// <summary>
        /// Create evaluation<br/>
        /// Creates an evaluation. Without `key`, the platform generates an `evl_`-prefixed one from `name`. A `key` already in use is refused with 409. Creating it runs nothing; `createEvaluationRun` starts a run.<br/>
        /// A create checks the document, and the agent under test:<br/>
        /// - `agent_key`, when set, names an agent. It is looked up among agents only, never among agent aliases.<br/>
        /// - Every field's shape and limits.<br/>
        /// - Evaluator names are unique among the evaluators, criterion names are unique across the whole evaluation, and aspect names are unique among the aspects.<br/>
        /// - At most 20 evaluators are of type `agent`, and the criteria of all evaluators together number at most 500.<br/>
        /// - Every `userfn` criterion's expression parses, and every `output` follows its rules.<br/>
        /// - Each agent evaluator's questions, guidance, label names, label definitions and anchors together fit in 65,536 characters.<br/>
        /// - A criterion sets at most one of `scenario_keys` and `skip_scenario_keys`. When its evaluator has `scenario_keys`, every key the criterion lists is one of them.<br/>
        /// - Every aspect member names an evaluator of the evaluation, at most once per aspect, and every criterion it lists is a criterion of that evaluator.<br/>
        /// - At most one of `scenarios` and `session_filter` is set.<br/>
        /// - A `session_filter` narrows the selection: a `keys` clause names at least one session, a `metadata` clause has an expression, and a `date` clause has at least one bound.<br/>
        /// A request body over 8 MiB is refused with 413. Apart from `agent_key`, a create does not check that the agents or scenarios it names exist; starting a run does. So the evaluation may be unfinished, with no agent, no scenarios, or no evaluators. An agent that a saved evaluation names as `agent_key` cannot be deleted until no evaluation names it.<br/>
        /// The new evaluation has `revision` 1, and every `updateEvaluation` adds one.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.Evaluation> CreateAsync(

            global::Vectara.CreateEvaluationRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create evaluation<br/>
        /// Creates an evaluation. Without `key`, the platform generates an `evl_`-prefixed one from `name`. A `key` already in use is refused with 409. Creating it runs nothing; `createEvaluationRun` starts a run.<br/>
        /// A create checks the document, and the agent under test:<br/>
        /// - `agent_key`, when set, names an agent. It is looked up among agents only, never among agent aliases.<br/>
        /// - Every field's shape and limits.<br/>
        /// - Evaluator names are unique among the evaluators, criterion names are unique across the whole evaluation, and aspect names are unique among the aspects.<br/>
        /// - At most 20 evaluators are of type `agent`, and the criteria of all evaluators together number at most 500.<br/>
        /// - Every `userfn` criterion's expression parses, and every `output` follows its rules.<br/>
        /// - Each agent evaluator's questions, guidance, label names, label definitions and anchors together fit in 65,536 characters.<br/>
        /// - A criterion sets at most one of `scenario_keys` and `skip_scenario_keys`. When its evaluator has `scenario_keys`, every key the criterion lists is one of them.<br/>
        /// - Every aspect member names an evaluator of the evaluation, at most once per aspect, and every criterion it lists is a criterion of that evaluator.<br/>
        /// - At most one of `scenarios` and `session_filter` is set.<br/>
        /// - A `session_filter` narrows the selection: a `keys` clause names at least one session, a `metadata` clause has an expression, and a `date` clause has at least one bound.<br/>
        /// A request body over 8 MiB is refused with 413. Apart from `agent_key`, a create does not check that the agents or scenarios it names exist; starting a run does. So the evaluation may be unfinished, with no agent, no scenarios, or no evaluators. An agent that a saved evaluation names as `agent_key` cannot be deleted until no evaluation names it.<br/>
        /// The new evaluation has `revision` 1, and every `updateEvaluation` adds one.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.AutoSDKHttpResponse<global::Vectara.Evaluation>> CreateAsResponseAsync(

            global::Vectara.CreateEvaluationRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create evaluation<br/>
        /// Creates an evaluation. Without `key`, the platform generates an `evl_`-prefixed one from `name`. A `key` already in use is refused with 409. Creating it runs nothing; `createEvaluationRun` starts a run.<br/>
        /// A create checks the document, and the agent under test:<br/>
        /// - `agent_key`, when set, names an agent. It is looked up among agents only, never among agent aliases.<br/>
        /// - Every field's shape and limits.<br/>
        /// - Evaluator names are unique among the evaluators, criterion names are unique across the whole evaluation, and aspect names are unique among the aspects.<br/>
        /// - At most 20 evaluators are of type `agent`, and the criteria of all evaluators together number at most 500.<br/>
        /// - Every `userfn` criterion's expression parses, and every `output` follows its rules.<br/>
        /// - Each agent evaluator's questions, guidance, label names, label definitions and anchors together fit in 65,536 characters.<br/>
        /// - A criterion sets at most one of `scenario_keys` and `skip_scenario_keys`. When its evaluator has `scenario_keys`, every key the criterion lists is one of them.<br/>
        /// - Every aspect member names an evaluator of the evaluation, at most once per aspect, and every criterion it lists is a criterion of that evaluator.<br/>
        /// - At most one of `scenarios` and `session_filter` is set.<br/>
        /// - A `session_filter` narrows the selection: a `keys` clause names at least one session, a `metadata` clause has an expression, and a `date` clause has at least one bound.<br/>
        /// A request body over 8 MiB is refused with 413. Apart from `agent_key`, a create does not check that the agents or scenarios it names exist; starting a run does. So the evaluation may be unfinished, with no agent, no scenarios, or no evaluators. An agent that a saved evaluation names as `agent_key` cannot be deleted until no evaluation names it.<br/>
        /// The new evaluation has `revision` 1, and every `updateEvaluation` adds one.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.Evaluation> CreateAsync(
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}