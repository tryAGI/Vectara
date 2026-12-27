
#nullable enable

namespace Vectara
{
    public partial class EvaluationRunsClient
    {


        private static readonly global::Vectara.EndPointSecurityRequirement s_CreateSecurityRequirement0 =
            new global::Vectara.EndPointSecurityRequirement
            {
                Authorizations = new global::Vectara.EndPointAuthorizationRequirement[]
                {                    new global::Vectara.EndPointAuthorizationRequirement
                    {
                        Type = "ApiKey",
                        SchemeId = "ApiKeyAuth",
                        Location = "Header",
                        Name = "x-api-key",
                        FriendlyName = "ApiKeyAuth",
                    },
                },
            };

        private static readonly global::Vectara.EndPointSecurityRequirement s_CreateSecurityRequirement1 =
            new global::Vectara.EndPointSecurityRequirement
            {
                Authorizations = new global::Vectara.EndPointAuthorizationRequirement[]
                {                    new global::Vectara.EndPointAuthorizationRequirement
                    {
                        Type = "OAuth2",
                        SchemeId = "OAuth2",
                        Location = "Header",
                        Name = "",
                        FriendlyName = "OAuth2",
                    },
                },
            };
        private static readonly global::Vectara.EndPointSecurityRequirement[] s_CreateSecurityRequirements =
            new global::Vectara.EndPointSecurityRequirement[]
            {                s_CreateSecurityRequirement0,
                s_CreateSecurityRequirement1,
            };
        partial void PrepareCreateArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref int? requestTimeout,
            ref int? requestTimeoutMillis,
            ref string evaluationKey,
            global::Vectara.CreateEvaluationRunRequest request);
        partial void PrepareCreateRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            int? requestTimeout,
            int? requestTimeoutMillis,
            string evaluationKey,
            global::Vectara.CreateEvaluationRunRequest request);
        partial void ProcessCreateResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessCreateResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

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
        public async global::System.Threading.Tasks.Task<global::Vectara.EvaluationRun> CreateAsync(
            string evaluationKey,

            global::Vectara.CreateEvaluationRunRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await CreateAsResponseAsync(
                evaluationKey: evaluationKey,

                request: request,
                requestTimeout: requestTimeout,
                requestTimeoutMillis: requestTimeoutMillis,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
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
        public async global::System.Threading.Tasks.Task<global::Vectara.AutoSDKHttpResponse<global::Vectara.EvaluationRun>> CreateAsResponseAsync(
            string evaluationKey,

            global::Vectara.CreateEvaluationRunRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareCreateArguments(
                httpClient: HttpClient,
                requestTimeout: ref requestTimeout,
                requestTimeoutMillis: ref requestTimeoutMillis,
                evaluationKey: ref evaluationKey,
                request: request);


            var __authorizations = global::Vectara.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_CreateSecurityRequirements,
                operationName: "CreateAsync");

            using var __timeoutCancellationTokenSource = global::Vectara.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::Vectara.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::Vectara.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::Vectara.PathBuilder(
                                path: $"/v2/evaluations/{evaluationKey}/runs",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::Vectara.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }

            if (requestTimeout != default)
            {
                __httpRequest.Headers.TryAddWithoutValidation("Request-Timeout", requestTimeout.ToString());
            }
            if (requestTimeoutMillis != default)
            {
                __httpRequest.Headers.TryAddWithoutValidation("Request-Timeout-Millis", requestTimeoutMillis.ToString());
            }

                            var __httpRequestContentBody = request.ToJson(JsonSerializerContext);
                            var __httpRequestContent = new global::System.Net.Http.StringContent(
                                content: __httpRequestContentBody,
                                encoding: global::System.Text.Encoding.UTF8,
                                mediaType: "application/json");
                            __httpRequest.Content = __httpRequestContent;
                global::Vectara.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareCreateRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    requestTimeout: requestTimeout,
                    requestTimeoutMillis: requestTimeoutMillis,
                    evaluationKey: evaluationKey,
                    request: request);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::Vectara.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::Vectara.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "Create",
                                methodName: "CreateAsync",
                                pathTemplate: "$\"/v2/evaluations/{evaluationKey}/runs\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await global::Vectara.VectaraClient.AutoSDKOAuth2Helpers.SendAsync(
                httpClient: HttpClient,
                request: __httpRequest,
                completionOption: global::Vectara.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                authorizations: __authorizations,
                oAuth2Coordinator: AutoSDKOAuth2State,
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::Vectara.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::Vectara.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Vectara.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "Create",
                                methodName: "CreateAsync",
                                pathTemplate: "$\"/v2/evaluations/{evaluationKey}/runs\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::Vectara.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::Vectara.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::Vectara.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::Vectara.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::Vectara.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Vectara.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "Create",
                                methodName: "CreateAsync",
                                pathTemplate: "$\"/v2/evaluations/{evaluationKey}/runs\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::Vectara.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessCreateResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Vectara.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Vectara.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "Create",
                                methodName: "CreateAsync",
                                pathTemplate: "$\"/v2/evaluations/{evaluationKey}/runs\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::Vectara.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Vectara.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "Create",
                                methodName: "CreateAsync",
                                pathTemplate: "$\"/v2/evaluations/{evaluationKey}/runs\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // The request is invalid, or the run is refused. `messages` holds one line per refusal, and `field_errors` names the field of the evaluation or of the request where one applies.
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::Vectara.BadRequestError? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::Vectara.BadRequestError.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::Vectara.BadRequestError.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::Vectara.ApiException<global::Vectara.BadRequestError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_400 is { Length: > 0 } ? __content_400 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_400,
                                    responseBody: __content_400,
                                    responseObject: __value_400,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Permissions do not allow starting evaluation runs.
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::Vectara.Error? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::Vectara.Error.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::Vectara.Error.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::Vectara.ApiException<global::Vectara.Error>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_403 is { Length: > 0 } ? __content_403 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_403,
                                    responseBody: __content_403,
                                    responseObject: __value_403,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Evaluation not found.
                            if ((int)__response.StatusCode == 404)
                            {
                                string? __content_404 = null;
                                global::System.Exception? __exception_404 = null;
                                global::Vectara.NotFoundError? __value_404 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::Vectara.NotFoundError.FromJson(__content_404, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::Vectara.NotFoundError.FromJson(__content_404, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_404 = __ex;
                                }


                                throw global::Vectara.ApiException<global::Vectara.NotFoundError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_404 is { Length: > 0 } ? __content_404 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_404,
                                    responseBody: __content_404,
                                    responseObject: __value_404,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // A run of this evaluation already has this key with a different request.
                            if ((int)__response.StatusCode == 409)
                            {
                                string? __content_409 = null;
                                global::System.Exception? __exception_409 = null;
                                global::Vectara.Error? __value_409 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_409 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_409 = __content_409 is not { Length: > 0 } ? null : global::Vectara.Error.FromJson(__content_409, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_409 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_409 = __content_409 is not { Length: > 0 } ? null : global::Vectara.Error.FromJson(__content_409, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_409 = __ex;
                                }


                                throw global::Vectara.ApiException<global::Vectara.Error>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_409 is { Length: > 0 } ? __content_409 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_409,
                                    responseBody: __content_409,
                                    responseObject: __value_409,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The run could not be started, and `messages` says whether it was kept. A run that was not kept is deleted, and sending the same request again with the same key answers `201` with a new run. A run that was kept stays `pending`, and sending the same request again with the same key answers `200` with it and tries to start it again. Either way, sending the same request again is safe.
                            if ((int)__response.StatusCode == 503)
                            {
                                string? __content_503 = null;
                                global::System.Exception? __exception_503 = null;
                                global::Vectara.Error? __value_503 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::Vectara.Error.FromJson(__content_503, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::Vectara.Error.FromJson(__content_503, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_503 = __ex;
                                }


                                throw global::Vectara.ApiException<global::Vectara.Error>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_503 is { Length: > 0 } ? __content_503 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_503,
                                    responseBody: __content_503,
                                    responseObject: __value_503,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessCreateResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Vectara.EvaluationRun.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Vectara.AutoSDKHttpResponse<global::Vectara.EvaluationRun>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Vectara.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::Vectara.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::Vectara.EvaluationRun.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Vectara.AutoSDKHttpResponse<global::Vectara.EvaluationRun>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Vectara.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::Vectara.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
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
        public async global::System.Threading.Tasks.Task<global::Vectara.EvaluationRun> CreateAsync(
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
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::Vectara.CreateEvaluationRunRequest
            {
                Key = key,
                AgentKey = agentKey,
                RepeatCount = repeatCount,
                Limits = limits,
                Metadata = metadata,
                SkipMissingExpected = skipMissingExpected,
            };

            return await CreateAsync(
                requestTimeout: requestTimeout,
                requestTimeoutMillis: requestTimeoutMillis,
                evaluationKey: evaluationKey,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}