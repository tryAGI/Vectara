
#nullable enable

namespace Vectara
{
    public partial class CorporaClient
    {


        private static readonly global::Vectara.EndPointSecurityRequirement s_QuerySecurityRequirement0 =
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

        private static readonly global::Vectara.EndPointSecurityRequirement s_QuerySecurityRequirement1 =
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
        private static readonly global::Vectara.EndPointSecurityRequirement[] s_QuerySecurityRequirements =
            new global::Vectara.EndPointSecurityRequirement[]
            {                s_QuerySecurityRequirement0,
                s_QuerySecurityRequirement1,
            };
        partial void PrepareQueryArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref int? requestTimeout,
            ref int? requestTimeoutMillis,
            ref string corpusKey,
            global::Vectara.QueryCorpusRequest request);
        partial void PrepareQueryRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            int? requestTimeout,
            int? requestTimeoutMillis,
            string corpusKey,
            global::Vectara.QueryCorpusRequest request);
        partial void ProcessQueryResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessQueryResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Query a corpus with advanced options<br/>
        /// Queries a specific corpus with full control over retrieval and generation. Returns relevant results, generated summaries, and highlighted snippets. Supports Retrieval Augmented Generation (RAG).<br/>
        /// This endpoint expands on the simple GET version with full customization of:<br/>
        /// - **Search parameters**: Control pagination (`offset`, `limit`), apply metadata filters, and specify lexical interpolation to balance neural and keyword-based retrieval.<br/>
        /// - **Hybrid search**: Adjust the `lexical_interpolation` value between `0.0` (purely neural) and `1.0` (purely lexical). Typical best results are between `0.01` and `0.1`.<br/>
        /// - **Reranking**: Apply advanced rerankers such as Multilingual, MMR, Chain, or User Defined Function rerankers to improve result relevance.<br/>
        /// - **Generation (RAG)**: Include a `generation` object to enable grounded summarization with your own data, citations, and factual consistency scoring.<br/>
        /// - **Streaming**: Optionally stream results or generated summaries in real time with `stream_response`.<br/>
        /// Each query must include the `corpus_key` path parameter that identifies the target corpus. The response contains one or more subdocuments representing the most relevant passages, along with any generated summaries or citations.<br/>
        /// **Typical use cases**<br/>
        /// - Perform a semantically rich search over a large, domain-specific corpus.<br/>
        /// - Return relevant text passages and apply reranking for better result diversity.<br/>
        /// - Generate contextually grounded answers or summaries using Retrieval Augmented Generation.<br/>
        /// ## Basic query<br/>
        /// This basic query example has a minimal configuration:<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "query": "What are black holes?",<br/>
        ///   "search": {<br/>
        ///     "corpora": [{<br/>
        ///       "corpus_key": "my-corpus" <br/>
        ///     }]<br/>
        ///   },<br/>
        ///   "generation": {<br/>
        ///     "generation_preset_name": "mockingbird-2.0",<br/>
        ///     "max_used_search_results": 20 <br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// ## Request body parameters<br/>
        /// The request body is a JSON object that contains the `query`, `search`, and optional `generation` objects.<br/>
        /// `query` (string, required) - The search query text.<br/>
        /// `search` (object, required) - An object that controls the retrieval and reranking process.<br/>
        /// `search.corpora` - An array that specifies which corpus to search. For this endpoint, the array contains a single object.<br/>
        /// * `corpus_key` (string, required): The unique ID of the corpus to search.<br/>
        /// * `metadata_filter` (string, optional): A SQL-like filter to narrow results. For syntax and examples, see the Filters guide.<br/>
        /// * `lexical_interpolation` (float, optional): A value between 0.0 (pure neural search) and 1.0 (pure keyword search) to enable hybrid search. A recommended starting point is 0.025.<br/>
        /// * `custom_dimensions` (object, optional): An object to boost or bury results based on custom dimensions. See the Custom Dimensions guide for details.<br/>
        /// `search.limit` (integer, optional) - The maximum number of results to retrieve before reranking. **Default**: 10<br/>
        /// `search.offset` (integer, optional) - The number of results to skip for pagination. **Default**: 0<br/>
        /// `search.context_configuration` (object, optional) - Configuration for surrounding context to include with each search result.<br/>
        /// * `sentences_before` (integer): The number of sentences to include before the matching text.<br/>
        /// * `sentences_after` (integer): The number of sentences to include after the matching text.<br/>
        /// * `characters_before` (integer): The number of characters to include before the matching text.<br/>
        /// * `characters_after` (integer): The number of characters to include after the matching text.<br/>
        /// * `start_tag` (string): HTML-style tag to wrap the beginning of the retrieved context (e.g., `&lt;b&gt;`).<br/>
        /// * `end_tag` (string): HTML-style tag to wrap the end of the retrieved context (e.g., `&lt;/b&gt;`).<br/>
        /// :::note<br/>
        /// You can only use sentences before/after OR characters before/after, but not both.<br/>
        /// :::<br/>
        /// Example:<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "context_configuration": {<br/>
        ///     "sentences_before": 2,<br/>
        ///     "sentences_after": 2,<br/>
        ///     "start_tag": "&lt;mark&gt;",<br/>
        ///     "end_tag": "&lt;/mark&gt;"<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// `search.reranker` (object, optional) - Configures a reranker to improve result quality by reordering search results to place the most relevant content first. For more details, see [Reranking overview](/docs/search-and-retrieval/reranking).<br/>
        /// * `type` (string): The reranker type. Options include customer_reranker (default multilingual reranker), mmr (for result diversity), or none.<br/>
        /// * `reranker_name` (string): The specific reranker model to use (e.g., Rerank_Multilingual_v1).<br/>
        /// * `limit` (integer): The maximum number of results to return after reranking.<br/>
        /// * `cutoff` (float): The minimum relevance score (between 0.0 and 1.0) for a result to be included. A typical range is 0.3-0.7.<br/>
        /// * `include_context` (boolean): If true, the reranker uses surrounding context text for more accurate reranking.<br/>
        /// **Example:**<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "reranker": {<br/>
        ///     "type": "customer_reranker",<br/>
        ///     "reranker_name": "Rerank_Multilingual_v1",<br/>
        ///     "limit": 50<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// `generation` (object, optional) - An object that controls how the platform generates natural language responses. If you exclude this object, summarization is disabled.<br/>
        /// `generation.generation_preset_name` (string, optional) - The name of the pre-configured prompt and LLM bundle.<br/>
        /// **Recommended Presets:**<br/>
        /// * `mockingbird-2.0`: Vectara's LLM for RAG.<br/>
        /// * `vectara-summary-ext-24-05-med-omni`: (gpt-4o, optimized for citations)<br/>
        /// * `vectara-summary-ext-24-05-large`: (gpt-4.0-turbo, optimized for citations)<br/>
        /// * `vectara-summary-ext-24-05-sml`: (gpt-3.5-turbo, optimized for citations)<br/>
        /// **For Tabular data:**<br/>
        /// `vectara-summary-table-query-ext-dec-2024-gpt-4o`<br/>
        /// `generation.prompt_template` (string, optional) - A custom prompt template in JSON format that defines the system and user messages for the LLM. Use this to customize the behavior of the model beyond the preset. The template can include Velocity templates with variables such as `$vectaraQueryResults` to reference retrieved search results. For more information, see [Custom prompts](/docs/prompts/vectara-prompt-engine).<br/>
        /// `generation.max_used_search_results` (integer, optional) - The maximum number of top search results to send to the LLM for summarization. A higher value can create a more comprehensive summary but can increase response time. **Default**: 5.<br/>
        /// :::caution<br/>
        /// A value that is too high can prevent the model from generating a response.<br/>
        /// :::<br/>
        /// `generation.response_language` (string, optional) - The language code for the response (e.g. `eng`, `spa`, `deu`). Set this to `auto` to have the platform detect the language. For best results, specify your preferred language.<br/>
        /// `generation.citations` (object, optional) - Configuration for including citations in the generated summary.<br/>
        /// * `style` (string): Citation style. Options are `markdown`, `html`, or `none`.<br/>
        /// * `url_pattern` (string): A URL template for citation links. The platform replaces `{doc.id}` with the document ID.<br/>
        /// * `text_pattern` (string): A text template for citation display. The platform replaces `{doc.title}` with the document title.<br/>
        /// **Example:**<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "citations": {<br/>
        ///     "style": "markdown",<br/>
        ///     "url_pattern": "https://docs.example.com/documents/{doc.id}",<br/>
        ///     "text_pattern": "{doc.title}"<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// `generation.model_parameters` (object, optional) - Custom parameters for the underlying LLM that override the defaults of `generation_preset_name`.<br/>
        /// * `temperature` (float): Controls randomness in the output. Higher values (e.g., 0.8) produce more creative results. Lower values (e.g., 0.2) produce more focused and deterministic outputs.<br/>
        /// * `max_tokens` (integer): The maximum number of tokens to generate in the response.<br/>
        /// * `frequency_penalty` (float): Decreases the use of repeated words. Range: `0.0` to `1.0`.<br/>
        /// * `presence_penalty` (float): Increases the chance that the model introduces new topics. Range: `0.0` to `1.0`.<br/>
        /// **Example:**<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "model_parameters": {<br/>
        ///     "temperature": 0.7,<br/>
        ///     "max_tokens": 500,<br/>
        ///     "frequency_penalty": 0.5,<br/>
        ///     "presence_penalty": 0.3<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// `generation.enable_factual_consistency_score` (boolean): If true, the response includes a factual consistency score. The score indicates how well the generated summary aligns with the retrieved documents.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="corpusKey">
        /// A user-provided key for a corpus.<br/>
        /// Example: my-corpus
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Vectara.QueryFullResponse> QueryAsync(
            string corpusKey,

            global::Vectara.QueryCorpusRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await QueryAsResponseAsync(
                corpusKey: corpusKey,

                request: request,
                requestTimeout: requestTimeout,
                requestTimeoutMillis: requestTimeoutMillis,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Query a corpus with advanced options<br/>
        /// Queries a specific corpus with full control over retrieval and generation. Returns relevant results, generated summaries, and highlighted snippets. Supports Retrieval Augmented Generation (RAG).<br/>
        /// This endpoint expands on the simple GET version with full customization of:<br/>
        /// - **Search parameters**: Control pagination (`offset`, `limit`), apply metadata filters, and specify lexical interpolation to balance neural and keyword-based retrieval.<br/>
        /// - **Hybrid search**: Adjust the `lexical_interpolation` value between `0.0` (purely neural) and `1.0` (purely lexical). Typical best results are between `0.01` and `0.1`.<br/>
        /// - **Reranking**: Apply advanced rerankers such as Multilingual, MMR, Chain, or User Defined Function rerankers to improve result relevance.<br/>
        /// - **Generation (RAG)**: Include a `generation` object to enable grounded summarization with your own data, citations, and factual consistency scoring.<br/>
        /// - **Streaming**: Optionally stream results or generated summaries in real time with `stream_response`.<br/>
        /// Each query must include the `corpus_key` path parameter that identifies the target corpus. The response contains one or more subdocuments representing the most relevant passages, along with any generated summaries or citations.<br/>
        /// **Typical use cases**<br/>
        /// - Perform a semantically rich search over a large, domain-specific corpus.<br/>
        /// - Return relevant text passages and apply reranking for better result diversity.<br/>
        /// - Generate contextually grounded answers or summaries using Retrieval Augmented Generation.<br/>
        /// ## Basic query<br/>
        /// This basic query example has a minimal configuration:<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "query": "What are black holes?",<br/>
        ///   "search": {<br/>
        ///     "corpora": [{<br/>
        ///       "corpus_key": "my-corpus" <br/>
        ///     }]<br/>
        ///   },<br/>
        ///   "generation": {<br/>
        ///     "generation_preset_name": "mockingbird-2.0",<br/>
        ///     "max_used_search_results": 20 <br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// ## Request body parameters<br/>
        /// The request body is a JSON object that contains the `query`, `search`, and optional `generation` objects.<br/>
        /// `query` (string, required) - The search query text.<br/>
        /// `search` (object, required) - An object that controls the retrieval and reranking process.<br/>
        /// `search.corpora` - An array that specifies which corpus to search. For this endpoint, the array contains a single object.<br/>
        /// * `corpus_key` (string, required): The unique ID of the corpus to search.<br/>
        /// * `metadata_filter` (string, optional): A SQL-like filter to narrow results. For syntax and examples, see the Filters guide.<br/>
        /// * `lexical_interpolation` (float, optional): A value between 0.0 (pure neural search) and 1.0 (pure keyword search) to enable hybrid search. A recommended starting point is 0.025.<br/>
        /// * `custom_dimensions` (object, optional): An object to boost or bury results based on custom dimensions. See the Custom Dimensions guide for details.<br/>
        /// `search.limit` (integer, optional) - The maximum number of results to retrieve before reranking. **Default**: 10<br/>
        /// `search.offset` (integer, optional) - The number of results to skip for pagination. **Default**: 0<br/>
        /// `search.context_configuration` (object, optional) - Configuration for surrounding context to include with each search result.<br/>
        /// * `sentences_before` (integer): The number of sentences to include before the matching text.<br/>
        /// * `sentences_after` (integer): The number of sentences to include after the matching text.<br/>
        /// * `characters_before` (integer): The number of characters to include before the matching text.<br/>
        /// * `characters_after` (integer): The number of characters to include after the matching text.<br/>
        /// * `start_tag` (string): HTML-style tag to wrap the beginning of the retrieved context (e.g., `&lt;b&gt;`).<br/>
        /// * `end_tag` (string): HTML-style tag to wrap the end of the retrieved context (e.g., `&lt;/b&gt;`).<br/>
        /// :::note<br/>
        /// You can only use sentences before/after OR characters before/after, but not both.<br/>
        /// :::<br/>
        /// Example:<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "context_configuration": {<br/>
        ///     "sentences_before": 2,<br/>
        ///     "sentences_after": 2,<br/>
        ///     "start_tag": "&lt;mark&gt;",<br/>
        ///     "end_tag": "&lt;/mark&gt;"<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// `search.reranker` (object, optional) - Configures a reranker to improve result quality by reordering search results to place the most relevant content first. For more details, see [Reranking overview](/docs/search-and-retrieval/reranking).<br/>
        /// * `type` (string): The reranker type. Options include customer_reranker (default multilingual reranker), mmr (for result diversity), or none.<br/>
        /// * `reranker_name` (string): The specific reranker model to use (e.g., Rerank_Multilingual_v1).<br/>
        /// * `limit` (integer): The maximum number of results to return after reranking.<br/>
        /// * `cutoff` (float): The minimum relevance score (between 0.0 and 1.0) for a result to be included. A typical range is 0.3-0.7.<br/>
        /// * `include_context` (boolean): If true, the reranker uses surrounding context text for more accurate reranking.<br/>
        /// **Example:**<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "reranker": {<br/>
        ///     "type": "customer_reranker",<br/>
        ///     "reranker_name": "Rerank_Multilingual_v1",<br/>
        ///     "limit": 50<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// `generation` (object, optional) - An object that controls how the platform generates natural language responses. If you exclude this object, summarization is disabled.<br/>
        /// `generation.generation_preset_name` (string, optional) - The name of the pre-configured prompt and LLM bundle.<br/>
        /// **Recommended Presets:**<br/>
        /// * `mockingbird-2.0`: Vectara's LLM for RAG.<br/>
        /// * `vectara-summary-ext-24-05-med-omni`: (gpt-4o, optimized for citations)<br/>
        /// * `vectara-summary-ext-24-05-large`: (gpt-4.0-turbo, optimized for citations)<br/>
        /// * `vectara-summary-ext-24-05-sml`: (gpt-3.5-turbo, optimized for citations)<br/>
        /// **For Tabular data:**<br/>
        /// `vectara-summary-table-query-ext-dec-2024-gpt-4o`<br/>
        /// `generation.prompt_template` (string, optional) - A custom prompt template in JSON format that defines the system and user messages for the LLM. Use this to customize the behavior of the model beyond the preset. The template can include Velocity templates with variables such as `$vectaraQueryResults` to reference retrieved search results. For more information, see [Custom prompts](/docs/prompts/vectara-prompt-engine).<br/>
        /// `generation.max_used_search_results` (integer, optional) - The maximum number of top search results to send to the LLM for summarization. A higher value can create a more comprehensive summary but can increase response time. **Default**: 5.<br/>
        /// :::caution<br/>
        /// A value that is too high can prevent the model from generating a response.<br/>
        /// :::<br/>
        /// `generation.response_language` (string, optional) - The language code for the response (e.g. `eng`, `spa`, `deu`). Set this to `auto` to have the platform detect the language. For best results, specify your preferred language.<br/>
        /// `generation.citations` (object, optional) - Configuration for including citations in the generated summary.<br/>
        /// * `style` (string): Citation style. Options are `markdown`, `html`, or `none`.<br/>
        /// * `url_pattern` (string): A URL template for citation links. The platform replaces `{doc.id}` with the document ID.<br/>
        /// * `text_pattern` (string): A text template for citation display. The platform replaces `{doc.title}` with the document title.<br/>
        /// **Example:**<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "citations": {<br/>
        ///     "style": "markdown",<br/>
        ///     "url_pattern": "https://docs.example.com/documents/{doc.id}",<br/>
        ///     "text_pattern": "{doc.title}"<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// `generation.model_parameters` (object, optional) - Custom parameters for the underlying LLM that override the defaults of `generation_preset_name`.<br/>
        /// * `temperature` (float): Controls randomness in the output. Higher values (e.g., 0.8) produce more creative results. Lower values (e.g., 0.2) produce more focused and deterministic outputs.<br/>
        /// * `max_tokens` (integer): The maximum number of tokens to generate in the response.<br/>
        /// * `frequency_penalty` (float): Decreases the use of repeated words. Range: `0.0` to `1.0`.<br/>
        /// * `presence_penalty` (float): Increases the chance that the model introduces new topics. Range: `0.0` to `1.0`.<br/>
        /// **Example:**<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "model_parameters": {<br/>
        ///     "temperature": 0.7,<br/>
        ///     "max_tokens": 500,<br/>
        ///     "frequency_penalty": 0.5,<br/>
        ///     "presence_penalty": 0.3<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// `generation.enable_factual_consistency_score` (boolean): If true, the response includes a factual consistency score. The score indicates how well the generated summary aligns with the retrieved documents.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="corpusKey">
        /// A user-provided key for a corpus.<br/>
        /// Example: my-corpus
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vectara.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Vectara.AutoSDKHttpResponse<global::Vectara.QueryFullResponse>> QueryAsResponseAsync(
            string corpusKey,

            global::Vectara.QueryCorpusRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareQueryArguments(
                httpClient: HttpClient,
                requestTimeout: ref requestTimeout,
                requestTimeoutMillis: ref requestTimeoutMillis,
                corpusKey: ref corpusKey,
                request: request);


            var __authorizations = global::Vectara.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_QuerySecurityRequirements,
                operationName: "QueryAsync");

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
                                path: $"/v2/corpora/{corpusKey}/query",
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

                __httpRequest.Headers.TryAddWithoutValidation(
                    "Accept",
                    "application/json");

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
                PrepareQueryRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    requestTimeout: requestTimeout,
                    requestTimeoutMillis: requestTimeoutMillis,
                    corpusKey: corpusKey,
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
                                operationId: "Query",
                                methodName: "QueryAsync",
                                pathTemplate: "$\"/v2/corpora/{corpusKey}/query\"",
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
                                operationId: "Query",
                                methodName: "QueryAsync",
                                pathTemplate: "$\"/v2/corpora/{corpusKey}/query\"",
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
                                operationId: "Query",
                                methodName: "QueryAsync",
                                pathTemplate: "$\"/v2/corpora/{corpusKey}/query\"",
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
                ProcessQueryResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Vectara.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Vectara.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "Query",
                                methodName: "QueryAsync",
                                pathTemplate: "$\"/v2/corpora/{corpusKey}/query\"",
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
                                operationId: "Query",
                                methodName: "QueryAsync",
                                pathTemplate: "$\"/v2/corpora/{corpusKey}/query\"",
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
                            // Query request was malformed.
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
                            // Permissions do not allow querying the corpus.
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
                            // Corpus not found.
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
                            // An LLM quota configured on the LLM used for generation is exhausted. Returned when the request is not streamed, or when a streamed request is refused before anything was emitted; a streamed request that has already begun emitting receives the refusal as an `error` event in the stream. The message in the body names the quota and the seconds until its window resets. No `Retry-After` header is sent.
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                global::Vectara.Error? __value_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::Vectara.Error.FromJson(__content_429, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::Vectara.Error.FromJson(__content_429, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::Vectara.ApiException<global::Vectara.Error>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_429 is { Length: > 0 } ? __content_429 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_429,
                                    responseBody: __content_429,
                                    responseObject: __value_429,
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
                                ProcessQueryResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Vectara.QueryFullResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Vectara.AutoSDKHttpResponse<global::Vectara.QueryFullResponse>(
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

                                    var __value = await global::Vectara.QueryFullResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Vectara.AutoSDKHttpResponse<global::Vectara.QueryFullResponse>(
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
        /// Query a corpus with advanced options<br/>
        /// Queries a specific corpus with full control over retrieval and generation. Returns relevant results, generated summaries, and highlighted snippets. Supports Retrieval Augmented Generation (RAG).<br/>
        /// This endpoint expands on the simple GET version with full customization of:<br/>
        /// - **Search parameters**: Control pagination (`offset`, `limit`), apply metadata filters, and specify lexical interpolation to balance neural and keyword-based retrieval.<br/>
        /// - **Hybrid search**: Adjust the `lexical_interpolation` value between `0.0` (purely neural) and `1.0` (purely lexical). Typical best results are between `0.01` and `0.1`.<br/>
        /// - **Reranking**: Apply advanced rerankers such as Multilingual, MMR, Chain, or User Defined Function rerankers to improve result relevance.<br/>
        /// - **Generation (RAG)**: Include a `generation` object to enable grounded summarization with your own data, citations, and factual consistency scoring.<br/>
        /// - **Streaming**: Optionally stream results or generated summaries in real time with `stream_response`.<br/>
        /// Each query must include the `corpus_key` path parameter that identifies the target corpus. The response contains one or more subdocuments representing the most relevant passages, along with any generated summaries or citations.<br/>
        /// **Typical use cases**<br/>
        /// - Perform a semantically rich search over a large, domain-specific corpus.<br/>
        /// - Return relevant text passages and apply reranking for better result diversity.<br/>
        /// - Generate contextually grounded answers or summaries using Retrieval Augmented Generation.<br/>
        /// ## Basic query<br/>
        /// This basic query example has a minimal configuration:<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "query": "What are black holes?",<br/>
        ///   "search": {<br/>
        ///     "corpora": [{<br/>
        ///       "corpus_key": "my-corpus" <br/>
        ///     }]<br/>
        ///   },<br/>
        ///   "generation": {<br/>
        ///     "generation_preset_name": "mockingbird-2.0",<br/>
        ///     "max_used_search_results": 20 <br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// ## Request body parameters<br/>
        /// The request body is a JSON object that contains the `query`, `search`, and optional `generation` objects.<br/>
        /// `query` (string, required) - The search query text.<br/>
        /// `search` (object, required) - An object that controls the retrieval and reranking process.<br/>
        /// `search.corpora` - An array that specifies which corpus to search. For this endpoint, the array contains a single object.<br/>
        /// * `corpus_key` (string, required): The unique ID of the corpus to search.<br/>
        /// * `metadata_filter` (string, optional): A SQL-like filter to narrow results. For syntax and examples, see the Filters guide.<br/>
        /// * `lexical_interpolation` (float, optional): A value between 0.0 (pure neural search) and 1.0 (pure keyword search) to enable hybrid search. A recommended starting point is 0.025.<br/>
        /// * `custom_dimensions` (object, optional): An object to boost or bury results based on custom dimensions. See the Custom Dimensions guide for details.<br/>
        /// `search.limit` (integer, optional) - The maximum number of results to retrieve before reranking. **Default**: 10<br/>
        /// `search.offset` (integer, optional) - The number of results to skip for pagination. **Default**: 0<br/>
        /// `search.context_configuration` (object, optional) - Configuration for surrounding context to include with each search result.<br/>
        /// * `sentences_before` (integer): The number of sentences to include before the matching text.<br/>
        /// * `sentences_after` (integer): The number of sentences to include after the matching text.<br/>
        /// * `characters_before` (integer): The number of characters to include before the matching text.<br/>
        /// * `characters_after` (integer): The number of characters to include after the matching text.<br/>
        /// * `start_tag` (string): HTML-style tag to wrap the beginning of the retrieved context (e.g., `&lt;b&gt;`).<br/>
        /// * `end_tag` (string): HTML-style tag to wrap the end of the retrieved context (e.g., `&lt;/b&gt;`).<br/>
        /// :::note<br/>
        /// You can only use sentences before/after OR characters before/after, but not both.<br/>
        /// :::<br/>
        /// Example:<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "context_configuration": {<br/>
        ///     "sentences_before": 2,<br/>
        ///     "sentences_after": 2,<br/>
        ///     "start_tag": "&lt;mark&gt;",<br/>
        ///     "end_tag": "&lt;/mark&gt;"<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// `search.reranker` (object, optional) - Configures a reranker to improve result quality by reordering search results to place the most relevant content first. For more details, see [Reranking overview](/docs/search-and-retrieval/reranking).<br/>
        /// * `type` (string): The reranker type. Options include customer_reranker (default multilingual reranker), mmr (for result diversity), or none.<br/>
        /// * `reranker_name` (string): The specific reranker model to use (e.g., Rerank_Multilingual_v1).<br/>
        /// * `limit` (integer): The maximum number of results to return after reranking.<br/>
        /// * `cutoff` (float): The minimum relevance score (between 0.0 and 1.0) for a result to be included. A typical range is 0.3-0.7.<br/>
        /// * `include_context` (boolean): If true, the reranker uses surrounding context text for more accurate reranking.<br/>
        /// **Example:**<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "reranker": {<br/>
        ///     "type": "customer_reranker",<br/>
        ///     "reranker_name": "Rerank_Multilingual_v1",<br/>
        ///     "limit": 50<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// `generation` (object, optional) - An object that controls how the platform generates natural language responses. If you exclude this object, summarization is disabled.<br/>
        /// `generation.generation_preset_name` (string, optional) - The name of the pre-configured prompt and LLM bundle.<br/>
        /// **Recommended Presets:**<br/>
        /// * `mockingbird-2.0`: Vectara's LLM for RAG.<br/>
        /// * `vectara-summary-ext-24-05-med-omni`: (gpt-4o, optimized for citations)<br/>
        /// * `vectara-summary-ext-24-05-large`: (gpt-4.0-turbo, optimized for citations)<br/>
        /// * `vectara-summary-ext-24-05-sml`: (gpt-3.5-turbo, optimized for citations)<br/>
        /// **For Tabular data:**<br/>
        /// `vectara-summary-table-query-ext-dec-2024-gpt-4o`<br/>
        /// `generation.prompt_template` (string, optional) - A custom prompt template in JSON format that defines the system and user messages for the LLM. Use this to customize the behavior of the model beyond the preset. The template can include Velocity templates with variables such as `$vectaraQueryResults` to reference retrieved search results. For more information, see [Custom prompts](/docs/prompts/vectara-prompt-engine).<br/>
        /// `generation.max_used_search_results` (integer, optional) - The maximum number of top search results to send to the LLM for summarization. A higher value can create a more comprehensive summary but can increase response time. **Default**: 5.<br/>
        /// :::caution<br/>
        /// A value that is too high can prevent the model from generating a response.<br/>
        /// :::<br/>
        /// `generation.response_language` (string, optional) - The language code for the response (e.g. `eng`, `spa`, `deu`). Set this to `auto` to have the platform detect the language. For best results, specify your preferred language.<br/>
        /// `generation.citations` (object, optional) - Configuration for including citations in the generated summary.<br/>
        /// * `style` (string): Citation style. Options are `markdown`, `html`, or `none`.<br/>
        /// * `url_pattern` (string): A URL template for citation links. The platform replaces `{doc.id}` with the document ID.<br/>
        /// * `text_pattern` (string): A text template for citation display. The platform replaces `{doc.title}` with the document title.<br/>
        /// **Example:**<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "citations": {<br/>
        ///     "style": "markdown",<br/>
        ///     "url_pattern": "https://docs.example.com/documents/{doc.id}",<br/>
        ///     "text_pattern": "{doc.title}"<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// `generation.model_parameters` (object, optional) - Custom parameters for the underlying LLM that override the defaults of `generation_preset_name`.<br/>
        /// * `temperature` (float): Controls randomness in the output. Higher values (e.g., 0.8) produce more creative results. Lower values (e.g., 0.2) produce more focused and deterministic outputs.<br/>
        /// * `max_tokens` (integer): The maximum number of tokens to generate in the response.<br/>
        /// * `frequency_penalty` (float): Decreases the use of repeated words. Range: `0.0` to `1.0`.<br/>
        /// * `presence_penalty` (float): Increases the chance that the model introduces new topics. Range: `0.0` to `1.0`.<br/>
        /// **Example:**<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "model_parameters": {<br/>
        ///     "temperature": 0.7,<br/>
        ///     "max_tokens": 500,<br/>
        ///     "frequency_penalty": 0.5,<br/>
        ///     "presence_penalty": 0.3<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// `generation.enable_factual_consistency_score` (boolean): If true, the response includes a factual consistency score. The score indicates how well the generated summary aligns with the retrieved documents.
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="corpusKey">
        /// A user-provided key for a corpus.<br/>
        /// Example: my-corpus
        /// </param>
        /// <param name="query">
        /// The search query string, which is the question the user is asking.
        /// </param>
        /// <param name="search">
        /// The parameters to search one corpus.
        /// </param>
        /// <param name="generation">
        /// The parameters to control generation.
        /// </param>
        /// <param name="streamResponse">
        /// Indicates whether to stream the response.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="saveHistory">
        /// Indicates whether to save the query to query history.
        /// </param>
        /// <param name="intelligentQueryRewriting">
        /// [Tech Preview] Indicates whether to enable intelligent query rewriting. When enabled, the platform attempts to extract metadata filters and rewrite the query to improve search results. See [intelligent query rewriting](https://docs.vectara.com/docs/search-and-retrieval/intelligent-query-rewriting) for more details.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::Vectara.QueryFullResponse> QueryAsync(
            string corpusKey,
            string query,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::Vectara.AllOf<global::Vectara.SearchCorpus, global::Vectara.SearchParameters>? search = default,
            global::Vectara.GenerationParameters? generation = default,
            bool? streamResponse = default,
            bool? saveHistory = default,
            bool? intelligentQueryRewriting = default,
            global::Vectara.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::Vectara.QueryCorpusRequest
            {
                Query = query,
                Search = search,
                Generation = generation,
                StreamResponse = streamResponse,
                SaveHistory = saveHistory,
                IntelligentQueryRewriting = intelligentQueryRewriting,
            };

            return await QueryAsync(
                requestTimeout: requestTimeout,
                requestTimeoutMillis: requestTimeoutMillis,
                corpusKey: corpusKey,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}