
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Vectara is a platform for building and operating enterprise agents. The REST API gives you server-side control with enterprise-grade RBAC, multi-tenancy, and full observability. Build agents that combine Vectara's multimodal retrieval with tool use, structured instructions, and managed sessions — all through simple REST endpoints.<br/>
    /// All endpoints live at `https://api.vectara.io/v2/&lt;resource&gt;` using lowercase paths with underscores for multi-word segments (e.g. `/corpora/:corpus_key/documents`, `/tool_servers`).<br/>
    /// ## API conventions<br/>
    /// We follow standard REST conventions: `GET` to read, `POST` to create, `PATCH` to partially update, `PUT` to replace, and `DELETE` to remove. Most resources use `PATCH` for updates; a few use `PUT` for full replacement. Actions that don't map to CRUD verbs use a separate `POST /&lt;resource&gt;/&lt;action&gt;` path (e.g. `POST /corpora/:corpus_key/reset`).<br/>
    /// **Backward compatibility** — New fields may be added to any response at any time. Fields are deprecated rather than removed, and clients should ignore unknown fields. Agent-related endpoints may see more frequent additions than the rest of the API.<br/>
    /// ## Authentication methods<br/>
    /// Authenticate every API request with one of these methods:<br/>
    /// **API Key** — Pass your key in the `x-api-key` header. Create API keys with precise roles for least-privilege access. Or use personal API keys that inherit the same roles as your user account.<br/>
    /// **OAuth 2.0** — Use the client credentials flow to obtain a JWT token from `https://auth.vectara.io/oauth2/token`. Pass the token in the `Authorization: Bearer &lt;token&gt;` header. Tokens expire after 30 minutes.<br/>
    /// ## Role-based access control<br/>
    /// Each endpoint requires specific roles. The role badges on each endpoint page show which roles grant access. The platform uses three role types:<br/>
    /// **API Roles** (account-wide, assigned to users): Roles like `owner`, `administrator`, `billing_administrator`, `corpus_administrator`, `corpus_developer`, `corpus_viewer`, `agent_administrator`, `agent_developer`, `agent_viewer`, `agent_user`, `pipeline_administrator`, `pipeline_viewer`, `viewer`, and `metrics_viewer`. These grant access across all resources of that type.<br/>
    /// **Corpus Roles** (per-corpus, assigned on specific corpora): `owner`, `administrator`, `editor`, `viewer`. These grant access to a specific corpus only.<br/>
    /// **Agent Roles** (per-agent, assigned on specific agents): `agent_administrator`, `agent_developer`, `agent_viewer`, `agent_user`. These grant access to a specific agent only.<br/>
    /// A user's effective permissions are the union of their API roles, corpus roles, and agent roles. Higher roles in each hierarchy inherit lower role permissions. See [Role-based access control](/docs/security/authorization/role-based-access-control) for the full role hierarchy and assignment instructions.<br/>
    /// If no httpClient is provided, a new one will be created.<br/>
    /// If no baseUri is provided, the default baseUri from OpenAPI spec will be used.
    /// </summary>
    public sealed partial class VectaraClient : global::Vectara.IVectaraClient, global::System.IDisposable
    {
        /// <summary>
        ///
        /// </summary>
        public const string DefaultBaseUrl = "https://api.vectara.io/";

        private bool _disposeHttpClient = true;

        /// <inheritdoc/>
        public global::System.Net.Http.HttpClient HttpClient { get; }

        /// <inheritdoc/>
        public System.Uri? BaseUri => HttpClient.BaseAddress;

        /// <inheritdoc/>
        public global::System.Collections.Generic.List<global::Vectara.EndPointAuthorization> Authorizations { get; }

        /// <inheritdoc/>
        public bool ReadResponseAsString { get; set; }
#if DEBUG
            = true;
#endif

        /// <inheritdoc/>
        public global::Vectara.AutoSDKClientOptions Options { get; }


        internal global::Vectara.VectaraClient.AutoSDKOAuth2Coordinator AutoSDKOAuth2State { get; set; } = new global::Vectara.VectaraClient.AutoSDKOAuth2Coordinator();

        internal global::System.Lazy<global::System.Text.Json.Serialization.JsonSerializerContext>? JsonSerializerContextProvider { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.Serialization.JsonSerializerContext JsonSerializerContext
        {
            get => JsonSerializerContextProvider?.Value ?? global::Vectara.SourceGenerationContext.Default;
            set => JsonSerializerContextProvider = new(() => value);
        }


        /// <summary>
        ///
        /// </summary>
        public A2aClient A2a => new A2aClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public AgentAliasesClient AgentAliases => new AgentAliasesClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public AgentAliasesArtifactsClient AgentAliasesArtifacts => new AgentAliasesArtifactsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public AgentAliasesEventsClient AgentAliasesEvents => new AgentAliasesEventsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public AgentAliasesSessionsClient AgentAliasesSessions => new AgentAliasesSessionsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public AgentAnalyticsClient AgentAnalytics => new AgentAnalyticsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public AgentArtifactsClient AgentArtifacts => new AgentArtifactsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public AgentEventsClient AgentEvents => new AgentEventsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public AgentSchedulesClient AgentSchedules => new AgentSchedulesClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public AgentSessionsClient AgentSessions => new AgentSessionsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public AgentsClient Agents => new AgentsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public ApiKeysClient ApiKeys => new ApiKeysClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public AppClientsClient AppClients => new AppClientsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        /// Authenticate with the API using OAuth 2.0 or API keys.
        /// </summary>
        public AuthenticationClient Authentication => new AuthenticationClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public CorporaClient Corpora => new CorporaClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public CustomerMetricsClient CustomerMetrics => new CustomerMetricsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public DocumentsClient Documents => new DocumentsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public EncodersClient Encoders => new EncodersClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public EndUserEventsClient EndUserEvents => new EndUserEventsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public EndUserSessionsClient EndUserSessions => new EndUserSessionsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public EvaluationRunsClient EvaluationRuns => new EvaluationRunsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public EvaluationsClient Evaluations => new EvaluationsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public FactualConsistencyClient FactualConsistency => new FactualConsistencyClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public GenerationPresetsClient GenerationPresets => new GenerationPresetsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public GlossariesClient Glossaries => new GlossariesClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public HallucinationCorrectorsClient HallucinationCorrectors => new HallucinationCorrectorsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public InstructionsClient Instructions => new InstructionsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public JobsClient Jobs => new JobsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public LlmClient Llm => new LlmClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public LlmsClient Llms => new LlmsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public MetadataClient Metadata => new MetadataClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public PipelineDeadLetterEntriesClient PipelineDeadLetterEntries => new PipelineDeadLetterEntriesClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public PipelineRunsClient PipelineRuns => new PipelineRunsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public PipelinesClient Pipelines => new PipelinesClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public QueriesClient Queries => new QueriesClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public QueryHistoryClient QueryHistory => new QueryHistoryClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public RerankersClient Rerankers => new RerankersClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public ScenariosClient Scenarios => new ScenariosClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public SimulationsClient Simulations => new SimulationsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public TableExtractorsClient TableExtractors => new TableExtractorsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public ToolServersClient ToolServers => new ToolServersClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public ToolsClient Tools => new ToolsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public TrustedTokenIssuersClient TrustedTokenIssuers => new TrustedTokenIssuersClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public UploadClient Upload => new UploadClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public UsagesClient Usages => new UsagesClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public UsersClient Users => new UsersClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        ///
        /// </summary>
        public VisitorsClient Visitors => new VisitorsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
            AutoSDKOAuth2State = AutoSDKOAuth2State,
        };

        /// <summary>
        /// Creates a new instance of the VectaraClient.
        /// If no httpClient is provided, a new one will be created.
        /// If no baseUri is provided, the default baseUri from OpenAPI spec will be used.
        /// </summary>
        /// <param name="httpClient">The HttpClient instance. If not provided, a new one will be created.</param>
        /// <param name="baseUri">The base URL for the API. If not provided, the default baseUri from OpenAPI spec will be used.</param>
        /// <param name="authorizations">The authorizations to use for the requests.</param>
        /// <param name="disposeHttpClient">Dispose the HttpClient when the instance is disposed. True by default.</param>
        public VectaraClient(
            global::System.Net.Http.HttpClient? httpClient = null,
            global::System.Uri? baseUri = null,
            global::System.Collections.Generic.List<global::Vectara.EndPointAuthorization>? authorizations = null,
            bool disposeHttpClient = true) : this(
                httpClient,
                baseUri,
                authorizations,
                options: null,
                disposeHttpClient: disposeHttpClient)
        {
        }

        /// <summary>
        /// Creates a new instance of the VectaraClient with explicit options but no base URL override.
        /// Skips passing <c>baseUri</c> so the default base URL from the OpenAPI spec applies.
        /// </summary>
        /// <param name="httpClient">The HttpClient instance. If not provided, a new one will be created.</param>
        /// <param name="authorizations">The authorizations to use for the requests.</param>
        /// <param name="options">Client-wide request defaults such as headers, query parameters, retries, and timeout.</param>
        /// <param name="disposeHttpClient">Dispose the HttpClient when the instance is disposed. True by default.</param>
        public VectaraClient(
            global::System.Net.Http.HttpClient? httpClient,
            global::System.Collections.Generic.List<global::Vectara.EndPointAuthorization>? authorizations,
            global::Vectara.AutoSDKClientOptions? options,
            bool disposeHttpClient = true) : this(
                httpClient,
                baseUri: null,
                authorizations,
                options,
                disposeHttpClient: disposeHttpClient)
        {
        }

        /// <summary>
        /// Creates a new instance of the VectaraClient.
        /// If no httpClient is provided, a new one will be created.
        /// If no baseUri is provided, the default baseUri from OpenAPI spec will be used.
        /// </summary>
        /// <param name="httpClient">The HttpClient instance. If not provided, a new one will be created.</param>
        /// <param name="baseUri">The base URL for the API. If not provided, the default baseUri from OpenAPI spec will be used.</param>
        /// <param name="authorizations">The authorizations to use for the requests.</param>
        /// <param name="options">Client-wide request defaults such as headers, query parameters, retries, and timeout.</param>
        /// <param name="disposeHttpClient">Dispose the HttpClient when the instance is disposed. True by default.</param>
        public VectaraClient(
            global::System.Net.Http.HttpClient? httpClient,
            global::System.Uri? baseUri,
            global::System.Collections.Generic.List<global::Vectara.EndPointAuthorization>? authorizations,
            global::Vectara.AutoSDKClientOptions? options,
            bool disposeHttpClient = true)
        {

            HttpClient = httpClient ?? new global::System.Net.Http.HttpClient();
            HttpClient.BaseAddress ??= baseUri ?? new global::System.Uri(DefaultBaseUrl);
            Authorizations = authorizations ?? new global::System.Collections.Generic.List<global::Vectara.EndPointAuthorization>();
            Options = options ?? new global::Vectara.AutoSDKClientOptions();
            _disposeHttpClient = disposeHttpClient;

            Initialized(HttpClient);
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            if (_disposeHttpClient)
            {
                HttpClient.Dispose();
            }
        }

        partial void Initialized(
            global::System.Net.Http.HttpClient client);
        partial void PrepareArguments(
            global::System.Net.Http.HttpClient client);
        partial void PrepareRequest(
            global::System.Net.Http.HttpClient client,
            global::System.Net.Http.HttpRequestMessage request);
        partial void ProcessResponse(
            global::System.Net.Http.HttpClient client,
            global::System.Net.Http.HttpResponseMessage response);
        partial void ProcessResponseContent(
            global::System.Net.Http.HttpClient client,
            global::System.Net.Http.HttpResponseMessage response,
            ref string content);
    }
}