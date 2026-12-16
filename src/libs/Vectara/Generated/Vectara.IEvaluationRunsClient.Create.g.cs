#nullable enable

namespace Vectara
{
    public partial interface IEvaluationRunsClient
    {
        /// <summary>
        /// Create evaluation run<br/>
        /// Starts a run of the saved evaluation. Before any session starts, the platform:<br/>
        /// 1. Copies the evaluation as it stands into the run's `setup`, and computes the run's `setup_fingerprint`. The evaluation's `revision` does not change.<br/>
        /// 2. Resolves the scenarios the run plays, or the sessions `session_filter` selects.<br/>
        /// 3. Plans one result row for each play of each scenario, or for each selected session, and decides where each criterion is asked.<br/>
        /// 4. Resolves the agent under test, the simulator and the judge of each agent evaluator, and records them.<br/>
        /// A criterion is asked on a session when its evaluator's `scenario_keys` and its own admit the session's scenario, its `skip_scenario_keys` do not name it, and the session's answer key has every field of its `expected_fields`, as `Evaluator` describes. The run is refused with 400 when any of these hold, and the error lists every refusal at once:<br/>
        /// - No agent under test, on the evaluation or on the request.<br/>
        /// - The agent under test, the simulator or a judge does not exist. Keys are looked up among agents only, never among agent aliases.<br/>
        /// - The simulator has no `simulator_action` tool, which a simulation requires of its simulator.<br/>
        /// - Neither `scenarios` nor `session_filter` is set, or a scenario key names no scenario.<br/>
        /// - No scenario or session is selected.<br/>
        /// - The evaluation has no criterion.<br/>
        /// - The judge of an agent evaluator that the run's plan asks on at least one session cannot record answers, on the terms its `agent_key` describes. An evaluator whose criteria are all skipped everywhere counts as asked nowhere.<br/>
        /// - A criterion is asked on a scenario, or on a session a simulation produced, whose answer key is missing one of its `expected_fields`, and `skip_missing_expected` is not true. A field is missing only when the answer key does not have it. A session no simulation produced has no answer key; the criteria that list `expected_fields` are skipped there with reason `no_answer_key`, and the run is not refused.<br/>
        /// - A `userfn` criterion's expression reads a field of the answer key through a path written out in full, such as `get('$.expected.refund')`, and its `expected_fields` does not list that field.<br/>
        /// - The run plans more than 10,000 sessions, or more than 1,000 sessions without all three `limits` set.<br/>
        /// The line for a missing field reads `accuracy_grader.right_refund needs expected.refund; missing on: refund_ok`. It names every scenario whose answer key is missing the field. On a run over existing sessions it names at most 100 sessions, then how many more there are.<br/>
        /// The run then plays each scenario `repeat_count` times against the agent under test, with the agent's real tool configuration. Its server tools run for real during a play, so their side effects happen. Every play is a simulation of its scenario. When the play starts, its simulation pins the scenario's input graph, `expected` and `session_metadata` together, and records the scenario `revision` it pinned. The session of the agent under test gets the pinned `session_metadata`. No client is connected to a play, so a client tool call the play has no output for fails the session with `unstubbed_client_tool`. An edit made while the run is in progress reaches only the plays that have not started yet. Each result row's `scenario_revision` is the revision its play's simulation pinned. A play whose scenario was deleted before it started fails with `scenario_deleted`.<br/>
        /// `listSimulations` lists the simulations a run creates like any other simulation, `getSimulation` reads each one, and deleting the evaluation deletes them once the run has stopped. A play's sessions carry the `__simulation__` tag, and its result row names its simulation in `simulation_key`, so a later run over those sessions finds their scenario and answer key.<br/>
        /// On each session, the platform evaluates the `userfn` criteria asked there. It then gives each agent evaluator with at least one criterion asked there one judge session, which answers every criterion of the evaluator asked there. The judge session is shown the `expected_fields` of those criteria, once each. One session failing never ends the run, but a run whose sessions mostly fail stops early, as `too_many_failures` describes. Each session is played once. A play that fails fails its session with the code its simulation's `failure` records, and a play the account's token quota refuses stops the run, as end reason `quota` describes.<br/>
        /// Every session a run creates is tagged with the run: each play's target and simulator sessions, each judge session, and every session those sessions create, such as a sub-agent's session, the session a conversation is handed over to, or the judge of a hook's agent condition. The run's result rows name the sessions of each row's play and its judge sessions, and deleting the evaluation deletes every tagged session once the run has stopped. `listAgentSessions` leaves tagged sessions out; `getAgentSession` reads each one by its key. The run's `metadata` is set when it starts and cannot be changed afterwards.<br/>
        /// An evaluation may have several runs in progress at once, and an account plays or judges at most 32 sessions at once across all its runs. A session here is one result row: a row's judge sessions run one after another and are not counted apart from it. Each run that is `pending`, or `running` with sessions left to end, has an equal share of the 32: 32 divided by the number of such runs, rounded down, and at least 1. A run starts a session only while it has fewer running than both its share and its `max_concurrency`, and the account has fewer than 32 running. A share a run does not use is not given to the other runs, and a run above its share because more runs started keeps its running sessions and starts no more until it is below its share.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="evaluationKey"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.EvaluationRun> CreateAsync(
            string evaluationKey,

            global::Vectara.CreateEvaluationRunRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create evaluation run<br/>
        /// Starts a run of the saved evaluation. Before any session starts, the platform:<br/>
        /// 1. Copies the evaluation as it stands into the run's `setup`, and computes the run's `setup_fingerprint`. The evaluation's `revision` does not change.<br/>
        /// 2. Resolves the scenarios the run plays, or the sessions `session_filter` selects.<br/>
        /// 3. Plans one result row for each play of each scenario, or for each selected session, and decides where each criterion is asked.<br/>
        /// 4. Resolves the agent under test, the simulator and the judge of each agent evaluator, and records them.<br/>
        /// A criterion is asked on a session when its evaluator's `scenario_keys` and its own admit the session's scenario, its `skip_scenario_keys` do not name it, and the session's answer key has every field of its `expected_fields`, as `Evaluator` describes. The run is refused with 400 when any of these hold, and the error lists every refusal at once:<br/>
        /// - No agent under test, on the evaluation or on the request.<br/>
        /// - The agent under test, the simulator or a judge does not exist. Keys are looked up among agents only, never among agent aliases.<br/>
        /// - The simulator has no `simulator_action` tool, which a simulation requires of its simulator.<br/>
        /// - Neither `scenarios` nor `session_filter` is set, or a scenario key names no scenario.<br/>
        /// - No scenario or session is selected.<br/>
        /// - The evaluation has no criterion.<br/>
        /// - The judge of an agent evaluator that the run's plan asks on at least one session cannot record answers, on the terms its `agent_key` describes. An evaluator whose criteria are all skipped everywhere counts as asked nowhere.<br/>
        /// - A criterion is asked on a scenario, or on a session a simulation produced, whose answer key is missing one of its `expected_fields`, and `skip_missing_expected` is not true. A field is missing only when the answer key does not have it. A session no simulation produced has no answer key; the criteria that list `expected_fields` are skipped there with reason `no_answer_key`, and the run is not refused.<br/>
        /// - A `userfn` criterion's expression reads a field of the answer key through a path written out in full, such as `get('$.expected.refund')`, and its `expected_fields` does not list that field.<br/>
        /// - The run plans more than 10,000 sessions, or more than 1,000 sessions without all three `limits` set.<br/>
        /// The line for a missing field reads `accuracy_grader.right_refund needs expected.refund; missing on: refund_ok`. It names every scenario whose answer key is missing the field. On a run over existing sessions it names at most 100 sessions, then how many more there are.<br/>
        /// The run then plays each scenario `repeat_count` times against the agent under test, with the agent's real tool configuration. Its server tools run for real during a play, so their side effects happen. Every play is a simulation of its scenario. When the play starts, its simulation pins the scenario's input graph, `expected` and `session_metadata` together, and records the scenario `revision` it pinned. The session of the agent under test gets the pinned `session_metadata`. No client is connected to a play, so a client tool call the play has no output for fails the session with `unstubbed_client_tool`. An edit made while the run is in progress reaches only the plays that have not started yet. Each result row's `scenario_revision` is the revision its play's simulation pinned. A play whose scenario was deleted before it started fails with `scenario_deleted`.<br/>
        /// `listSimulations` lists the simulations a run creates like any other simulation, `getSimulation` reads each one, and deleting the evaluation deletes them once the run has stopped. A play's sessions carry the `__simulation__` tag, and its result row names its simulation in `simulation_key`, so a later run over those sessions finds their scenario and answer key.<br/>
        /// On each session, the platform evaluates the `userfn` criteria asked there. It then gives each agent evaluator with at least one criterion asked there one judge session, which answers every criterion of the evaluator asked there. The judge session is shown the `expected_fields` of those criteria, once each. One session failing never ends the run, but a run whose sessions mostly fail stops early, as `too_many_failures` describes. Each session is played once. A play that fails fails its session with the code its simulation's `failure` records, and a play the account's token quota refuses stops the run, as end reason `quota` describes.<br/>
        /// Every session a run creates is tagged with the run: each play's target and simulator sessions, each judge session, and every session those sessions create, such as a sub-agent's session, the session a conversation is handed over to, or the judge of a hook's agent condition. The run's result rows name the sessions of each row's play and its judge sessions, and deleting the evaluation deletes every tagged session once the run has stopped. `listAgentSessions` leaves tagged sessions out; `getAgentSession` reads each one by its key. The run's `metadata` is set when it starts and cannot be changed afterwards.<br/>
        /// An evaluation may have several runs in progress at once, and an account plays or judges at most 32 sessions at once across all its runs. A session here is one result row: a row's judge sessions run one after another and are not counted apart from it. Each run that is `pending`, or `running` with sessions left to end, has an equal share of the 32: 32 divided by the number of such runs, rounded down, and at least 1. A run starts a session only while it has fewer running than both its share and its `max_concurrency`, and the account has fewer than 32 running. A share a run does not use is not given to the other runs, and a run above its share because more runs started keeps its running sessions and starts no more until it is below its share.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="evaluationKey"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.AutoSDKHttpResponse<global::Vectara.EvaluationRun>> CreateAsResponseAsync(
            string evaluationKey,

            global::Vectara.CreateEvaluationRunRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create evaluation run<br/>
        /// Starts a run of the saved evaluation. Before any session starts, the platform:<br/>
        /// 1. Copies the evaluation as it stands into the run's `setup`, and computes the run's `setup_fingerprint`. The evaluation's `revision` does not change.<br/>
        /// 2. Resolves the scenarios the run plays, or the sessions `session_filter` selects.<br/>
        /// 3. Plans one result row for each play of each scenario, or for each selected session, and decides where each criterion is asked.<br/>
        /// 4. Resolves the agent under test, the simulator and the judge of each agent evaluator, and records them.<br/>
        /// A criterion is asked on a session when its evaluator's `scenario_keys` and its own admit the session's scenario, its `skip_scenario_keys` do not name it, and the session's answer key has every field of its `expected_fields`, as `Evaluator` describes. The run is refused with 400 when any of these hold, and the error lists every refusal at once:<br/>
        /// - No agent under test, on the evaluation or on the request.<br/>
        /// - The agent under test, the simulator or a judge does not exist. Keys are looked up among agents only, never among agent aliases.<br/>
        /// - The simulator has no `simulator_action` tool, which a simulation requires of its simulator.<br/>
        /// - Neither `scenarios` nor `session_filter` is set, or a scenario key names no scenario.<br/>
        /// - No scenario or session is selected.<br/>
        /// - The evaluation has no criterion.<br/>
        /// - The judge of an agent evaluator that the run's plan asks on at least one session cannot record answers, on the terms its `agent_key` describes. An evaluator whose criteria are all skipped everywhere counts as asked nowhere.<br/>
        /// - A criterion is asked on a scenario, or on a session a simulation produced, whose answer key is missing one of its `expected_fields`, and `skip_missing_expected` is not true. A field is missing only when the answer key does not have it. A session no simulation produced has no answer key; the criteria that list `expected_fields` are skipped there with reason `no_answer_key`, and the run is not refused.<br/>
        /// - A `userfn` criterion's expression reads a field of the answer key through a path written out in full, such as `get('$.expected.refund')`, and its `expected_fields` does not list that field.<br/>
        /// - The run plans more than 10,000 sessions, or more than 1,000 sessions without all three `limits` set.<br/>
        /// The line for a missing field reads `accuracy_grader.right_refund needs expected.refund; missing on: refund_ok`. It names every scenario whose answer key is missing the field. On a run over existing sessions it names at most 100 sessions, then how many more there are.<br/>
        /// The run then plays each scenario `repeat_count` times against the agent under test, with the agent's real tool configuration. Its server tools run for real during a play, so their side effects happen. Every play is a simulation of its scenario. When the play starts, its simulation pins the scenario's input graph, `expected` and `session_metadata` together, and records the scenario `revision` it pinned. The session of the agent under test gets the pinned `session_metadata`. No client is connected to a play, so a client tool call the play has no output for fails the session with `unstubbed_client_tool`. An edit made while the run is in progress reaches only the plays that have not started yet. Each result row's `scenario_revision` is the revision its play's simulation pinned. A play whose scenario was deleted before it started fails with `scenario_deleted`.<br/>
        /// `listSimulations` lists the simulations a run creates like any other simulation, `getSimulation` reads each one, and deleting the evaluation deletes them once the run has stopped. A play's sessions carry the `__simulation__` tag, and its result row names its simulation in `simulation_key`, so a later run over those sessions finds their scenario and answer key.<br/>
        /// On each session, the platform evaluates the `userfn` criteria asked there. It then gives each agent evaluator with at least one criterion asked there one judge session, which answers every criterion of the evaluator asked there. The judge session is shown the `expected_fields` of those criteria, once each. One session failing never ends the run, but a run whose sessions mostly fail stops early, as `too_many_failures` describes. Each session is played once. A play that fails fails its session with the code its simulation's `failure` records, and a play the account's token quota refuses stops the run, as end reason `quota` describes.<br/>
        /// Every session a run creates is tagged with the run: each play's target and simulator sessions, each judge session, and every session those sessions create, such as a sub-agent's session, the session a conversation is handed over to, or the judge of a hook's agent condition. The run's result rows name the sessions of each row's play and its judge sessions, and deleting the evaluation deletes every tagged session once the run has stopped. `listAgentSessions` leaves tagged sessions out; `getAgentSession` reads each one by its key. The run's `metadata` is set when it starts and cannot be changed afterwards.<br/>
        /// An evaluation may have several runs in progress at once, and an account plays or judges at most 32 sessions at once across all its runs. A session here is one result row: a row's judge sessions run one after another and are not counted apart from it. Each run that is `pending`, or `running` with sessions left to end, has an equal share of the 32: 32 divided by the number of such runs, rounded down, and at least 1. A run starts a session only while it has fewer running than both its share and its `max_concurrency`, and the account has fewer than 32 running. A share a run does not use is not given to the other runs, and a run above its share because more runs started keeps its running sessions and starts no more until it is below its share.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="evaluationKey"></param>
        /// <param name="key">
        /// The key you give a run, unique within its evaluation. A key is never used for a second run of the same evaluation, even after the first run ends.<br/>
        /// Example: baseline
        /// </param>
        /// <param name="agentKey">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
        /// <param name="repeatCount">
        /// How many times this run plays each scenario, in place of the evaluation's `simulate.repeat_count`.
        /// </param>
        /// <param name="limits">
        /// Limits on one run. A limit left out takes the platform's default, and the run records the value it used. A run plays or judges at most 10,000 sessions. A run that plans more than 1,000 sessions must have all three limits set, by the evaluation or by the run.
        /// </param>
        /// <param name="metadata">
        /// Arbitrary metadata associated with the run. It is set when the run starts and cannot be changed afterwards.
        /// </param>
        /// <param name="skipMissingExpected">
        /// Whether the run skips a criterion where the answer key lacks one of its `expected_fields`, instead of being refused. For example, the criterion `cited_the_right_doc` lists `source_doc` in `expected_fields`, and the scenario `upgrade_plan` has no `source_doc` in its `expected`. A run that plays `upgrade_plan` and asks `cited_the_right_doc` there is refused with 400. With `skip_missing_expected` true, the run starts instead. It skips `cited_the_right_doc` on the plays of `upgrade_plan`, still asks the other criteria of its evaluator there, and asks it as usual on the other scenarios.<br/>
        /// - The run skips the criterion on each session whose answer key is missing one of its `expected_fields`. A field is missing only when the answer key does not have it.<br/>
        /// - The result rows of those sessions list the criterion under `not_asked` with reason `missing_expected`.<br/>
        /// - `plan.missing_expected` has one entry for each criterion and missing field. The entry names every scenario whose answer key is missing the field, or, on a run over existing sessions, up to 100 such sessions. Its `session_count` counts the sessions skipped for that field.<br/>
        /// - It is not needed for a session no simulation produced: such a session has no answer key, and the run skips the criteria that list `expected_fields` there with reason `no_answer_key` whatever this says.<br/>
        /// - Treated as false when omitted.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vectara.EvaluationRun> CreateAsync(
            string evaluationKey,
            string key,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            string? agentKey = default,
            int? repeatCount = default,
            global::Vectara.EvaluationRunLimits? limits = default,
            object? metadata = default,
            bool? skipMissingExpected = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}