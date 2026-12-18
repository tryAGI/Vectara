
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Base properties shared by all tool configuration types.<br/>
    /// The identity properties (`key`, `name`, `description`, `enabled`, `metadata`) apply to reusable configurations managed via the `/v2/tool_configurations` endpoints; they are ignored when the configuration is defined inline in an agent's `tool_configurations` map, where the map key is the tool's name.
    /// </summary>
    public sealed partial class ToolConfigurationBase
    {
        /// <summary>
        /// A unique key that identifies a reusable tool configuration within a customer account.<br/>
        /// The customer provides this key. If omitted when creating a configuration, the platform generates one from the name.<br/>
        /// Example: customer_support_search
        /// </summary>
        /// <example>customer_support_search</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        public string? Key { get; set; }

        /// <summary>
        /// The human-readable name of a tool configuration.<br/>
        /// Example: Customer Support Search Config
        /// </summary>
        /// <example>Customer Support Search Config</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// A detailed description of what this tool configuration is for and how it should be used.<br/>
        /// Ignored for configurations defined inline on an agent.<br/>
        /// Example: Configuration for searching customer support documentation with optimized parameters
        /// </summary>
        /// <example>Configuration for searching customer support documentation with optimized parameters</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Velocity template for generating dynamic tool descriptions. When set, the template renders at runtime to produce the tool description.<br/>
        /// Available Velocity variables:<br/>
        /// - `$agent.name` - Agent name<br/>
        /// - `$agent.metadata` - Agent metadata map<br/>
        /// - `$session.key` - Session key<br/>
        /// - `$session.metadata` - Session metadata map<br/>
        /// - `$currentDate` - Current date/time in ISO 8601 format (e.g., "2025-10-24T15:30:45Z")<br/>
        /// Example: "Search tool configured for agent $agent.name on $currentDate"
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description_template")]
        public string? DescriptionTemplate { get; set; }

        /// <summary>
        /// Whether the tool configuration is currently enabled and available for use.<br/>
        /// Ignored for configurations defined inline on an agent, which are always enabled.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// Optional metadata associated with this tool configuration. Ignored for configurations defined inline on an agent.<br/>
        /// Example: {"tags":["production","v2"],"owner":"team-platform"}
        /// </summary>
        /// <example>{"tags":["production","v2"],"owner":"team-platform"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Timestamp when the tool configuration was created.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Timestamp when the tool configuration was last updated.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        public global::System.DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// An optional jq expression applied to the tool's JSON output before the agent receives it.<br/>
        /// Use this to project, filter, or summarize tool output to keep responses concise and on-topic.<br/>
        /// The expression operates on the tool's response JSON and the result replaces the original output.<br/>
        /// If the expression fails to compile or evaluate at runtime, the tool call returns an error to the agent so the agent can react.<br/>
        /// Examples:<br/>
        ///   - `.results | map({title, url})` — keep only title/url for each result<br/>
        ///   - `.items[0:5]` — first 5 items<br/>
        ///   - `del(.debug)` — drop a noisy field<br/>
        /// Example: .results | map({title, url})
        /// </summary>
        /// <example>.results | map({title, url})</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_transform")]
        public string? OutputTransform { get; set; }

        /// <summary>
        /// An optional jq expression applied to the tool's input after argument overrides merge with the agent's arguments and before the tool runs.<br/>
        /// Use this to inject server-side context (session metadata, agent secrets) into the tool input, or to reshape the agent's arguments.<br/>
        /// The expression receives the standard runtime context: the same `agent`, `session`, `tools`, and `currentDate` values exposed to `argument_override` `$ref`s. It also receives an `args` field that contains the merged tool input.<br/>
        /// The output of the expression replaces `args` as the tool input.<br/>
        /// The pre-transform `args` is what appears in audit events (with secrets masked); the post-transform value goes only to the tool.<br/>
        /// If the expression fails to compile or evaluate, the tool call returns an error to the agent.<br/>
        /// Examples:<br/>
        ///   - `.args + { auth: ("Bearer " + .agent.secrets.token) }` — inject a bearer header<br/>
        ///   - `.args | .corpus_key = .session.metadata.corpus_key` — pull a corpus key from session metadata<br/>
        ///   - `.args | .query = (.args.query + " " + .session.metadata.query_suffix)` — augment the agent's query<br/>
        /// Example: .args + { auth: ("Bearer " + .agent.secrets.token) }
        /// </summary>
        /// <example>.args + { auth: ("Bearer " + .agent.secrets.token) }</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_transform")]
        public string? InputTransform { get; set; }

        /// <summary>
        /// Maximum wall-clock time, in seconds, before the platform aborts a call to this tool. For `sandbox_exec`, this also bounds the command running in the session sandbox, and the session pod is kept alive at least until this budget (plus a safety margin) has elapsed, so an in-flight command is never cut short by session expiry. For `lambda` tools, this also bounds the function's execution, taking precedence over the tool's `execution_configuration`. For `sandbox_exec_20261217`, a program runs for at most 300 seconds, whatever this value. When unset, no timeout applies and the tool's own limits, if any, govern how long a call may run.<br/>
        /// Example: 180
        /// </summary>
        /// <example>180</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_execution_time_seconds")]
        public int? MaxExecutionTimeSeconds { get; set; }

        /// <summary>
        /// Overrides the agent's `tool_output_offloading` for outputs of this tool. Fields left unset inherit their value from the agent's configuration. When unset, the agent's configuration applies unchanged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_output_offloading")]
        public global::Vectara.ToolOutputOffloadingConfiguration? ToolOutputOffloading { get; set; }

        /// <summary>
        /// When true, this tool configuration applies only during session-creation enrichment. The agent's model never sees it. Enrichment tool calls in session_enrichment.tool_calls reference these configurations by name.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enrichment_only")]
        public bool? EnrichmentOnly { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ToolConfigurationBase" /> class.
        /// </summary>
        /// <param name="key">
        /// A unique key that identifies a reusable tool configuration within a customer account.<br/>
        /// The customer provides this key. If omitted when creating a configuration, the platform generates one from the name.<br/>
        /// Example: customer_support_search
        /// </param>
        /// <param name="name">
        /// The human-readable name of a tool configuration.<br/>
        /// Example: Customer Support Search Config
        /// </param>
        /// <param name="description">
        /// A detailed description of what this tool configuration is for and how it should be used.<br/>
        /// Ignored for configurations defined inline on an agent.<br/>
        /// Example: Configuration for searching customer support documentation with optimized parameters
        /// </param>
        /// <param name="descriptionTemplate">
        /// Velocity template for generating dynamic tool descriptions. When set, the template renders at runtime to produce the tool description.<br/>
        /// Available Velocity variables:<br/>
        /// - `$agent.name` - Agent name<br/>
        /// - `$agent.metadata` - Agent metadata map<br/>
        /// - `$session.key` - Session key<br/>
        /// - `$session.metadata` - Session metadata map<br/>
        /// - `$currentDate` - Current date/time in ISO 8601 format (e.g., "2025-10-24T15:30:45Z")<br/>
        /// Example: "Search tool configured for agent $agent.name on $currentDate"
        /// </param>
        /// <param name="enabled">
        /// Whether the tool configuration is currently enabled and available for use.<br/>
        /// Ignored for configurations defined inline on an agent, which are always enabled.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="metadata">
        /// Optional metadata associated with this tool configuration. Ignored for configurations defined inline on an agent.<br/>
        /// Example: {"tags":["production","v2"],"owner":"team-platform"}
        /// </param>
        /// <param name="createdAt">
        /// Timestamp when the tool configuration was created.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="updatedAt">
        /// Timestamp when the tool configuration was last updated.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="outputTransform">
        /// An optional jq expression applied to the tool's JSON output before the agent receives it.<br/>
        /// Use this to project, filter, or summarize tool output to keep responses concise and on-topic.<br/>
        /// The expression operates on the tool's response JSON and the result replaces the original output.<br/>
        /// If the expression fails to compile or evaluate at runtime, the tool call returns an error to the agent so the agent can react.<br/>
        /// Examples:<br/>
        ///   - `.results | map({title, url})` — keep only title/url for each result<br/>
        ///   - `.items[0:5]` — first 5 items<br/>
        ///   - `del(.debug)` — drop a noisy field<br/>
        /// Example: .results | map({title, url})
        /// </param>
        /// <param name="inputTransform">
        /// An optional jq expression applied to the tool's input after argument overrides merge with the agent's arguments and before the tool runs.<br/>
        /// Use this to inject server-side context (session metadata, agent secrets) into the tool input, or to reshape the agent's arguments.<br/>
        /// The expression receives the standard runtime context: the same `agent`, `session`, `tools`, and `currentDate` values exposed to `argument_override` `$ref`s. It also receives an `args` field that contains the merged tool input.<br/>
        /// The output of the expression replaces `args` as the tool input.<br/>
        /// The pre-transform `args` is what appears in audit events (with secrets masked); the post-transform value goes only to the tool.<br/>
        /// If the expression fails to compile or evaluate, the tool call returns an error to the agent.<br/>
        /// Examples:<br/>
        ///   - `.args + { auth: ("Bearer " + .agent.secrets.token) }` — inject a bearer header<br/>
        ///   - `.args | .corpus_key = .session.metadata.corpus_key` — pull a corpus key from session metadata<br/>
        ///   - `.args | .query = (.args.query + " " + .session.metadata.query_suffix)` — augment the agent's query<br/>
        /// Example: .args + { auth: ("Bearer " + .agent.secrets.token) }
        /// </param>
        /// <param name="maxExecutionTimeSeconds">
        /// Maximum wall-clock time, in seconds, before the platform aborts a call to this tool. For `sandbox_exec`, this also bounds the command running in the session sandbox, and the session pod is kept alive at least until this budget (plus a safety margin) has elapsed, so an in-flight command is never cut short by session expiry. For `lambda` tools, this also bounds the function's execution, taking precedence over the tool's `execution_configuration`. For `sandbox_exec_20261217`, a program runs for at most 300 seconds, whatever this value. When unset, no timeout applies and the tool's own limits, if any, govern how long a call may run.<br/>
        /// Example: 180
        /// </param>
        /// <param name="toolOutputOffloading">
        /// Overrides the agent's `tool_output_offloading` for outputs of this tool. Fields left unset inherit their value from the agent's configuration. When unset, the agent's configuration applies unchanged.
        /// </param>
        /// <param name="enrichmentOnly">
        /// When true, this tool configuration applies only during session-creation enrichment. The agent's model never sees it. Enrichment tool calls in session_enrichment.tool_calls reference these configurations by name.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ToolConfigurationBase(
            string? key,
            string? name,
            string? description,
            string? descriptionTemplate,
            bool? enabled,
            object? metadata,
            global::System.DateTime? createdAt,
            global::System.DateTime? updatedAt,
            string? outputTransform,
            string? inputTransform,
            int? maxExecutionTimeSeconds,
            global::Vectara.ToolOutputOffloadingConfiguration? toolOutputOffloading,
            bool? enrichmentOnly)
        {
            this.Key = key;
            this.Name = name;
            this.Description = description;
            this.DescriptionTemplate = descriptionTemplate;
            this.Enabled = enabled;
            this.Metadata = metadata;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.OutputTransform = outputTransform;
            this.InputTransform = inputTransform;
            this.MaxExecutionTimeSeconds = maxExecutionTimeSeconds;
            this.ToolOutputOffloading = toolOutputOffloading;
            this.EnrichmentOnly = enrichmentOnly;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ToolConfigurationBase" /> class.
        /// </summary>
        public ToolConfigurationBase()
        {
        }

    }
}