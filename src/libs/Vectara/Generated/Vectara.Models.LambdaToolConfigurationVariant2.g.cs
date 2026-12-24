
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class LambdaToolConfigurationVariant2
    {
        /// <summary>
        /// This should always be `lambda`.<br/>
        /// Default Value: lambda<br/>
        /// Example: lambda
        /// </summary>
        /// <default>"lambda"</default>
        /// <example>lambda</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "lambda";

        /// <summary>
        /// The `name` of a lambda tool, unique among the lambda tools of a customer account.<br/>
        /// Example: calculate_customer_score
        /// </summary>
        /// <example>calculate_customer_score</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_name")]
        public string? ToolName { get; set; }

        /// <summary>
        /// Unique identifier for a tool.<br/>
        /// Example: tol_123e4567-e89b-12d3-a456-426614174000
        /// </summary>
        /// <example>tol_123e4567-e89b-12d3-a456-426614174000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_id")]
        public string? ToolId { get; set; }

        /// <summary>
        /// Optional hardcoded arguments for tool calls. The key specifies the location in the tool arguments to override. The value specifies what to override with. The agent cannot change these parameters and does not know these values exist.<br/>
        /// The values can also be dynamic references to context values using $ref with dot notation path syntax:<br/>
        /// - Static value: "fixed_value" or 123<br/>
        /// - Dynamic reference: `{"$ref": "session.metadata.field_name"}`<br/>
        /// References resolve at runtime from context:<br/>
        /// - session.metadata.* - Access session metadata fields<br/>
        /// - session.caller.type / .id / .email - The platform-verified identity of the caller who created the session (`user`, `anonymous`, `api_key`, `app_client`, `agent`, or `service_account`. For `user` the `id` is the user's subject; for a user signed in through a trusted token issuer, it is the token's `iss` and `sub` joined as `&lt;iss&gt;|&lt;sub&gt;`; for `anonymous` it is the `vis_` visitor id minted by the widget bootstrap; for `api_key` it is the SHA-256 hex digest of the key's secret value, stable per key but not the `aky_` api key id and never returned by `/v2/api_keys`; for `app_client` it is the app client's `client_id`; for `agent` it is the client id of the service account a Vectara-run agent acts as; for `service_account` it is the client id of a Vectara platform job's account, such as an evaluation run, a pipeline, or a simulation. `email` is present only for `user` callers. A session created by an agent reports `agent`, except a new session that a conversation hand-over opens, which reports the caller the conversation was opened under, regardless of who asked for the hand-over, and reports none when a chat connector thread opened the conversation). The platform derives it from the authenticated request. A client cannot set it or shadow it through session metadata. It resolves only during session-creation enrichment (`session_enrichment.tool_calls` and the `enrichment_only` tool configurations they name). A reference to it from a tool the agent calls mid-conversation stays unresolved and that call fails. An absent value (no email on the caller, or no authenticated identity) leaves the $ref unresolved and fails the call closed. In an `input_transform` jq expression the same absent value reads as `null` instead, so guard it there.<br/>
        /// - agent.metadata.* - Access agent metadata fields<br/>
        /// - agent.secrets.* - Access agent secrets (masked in audit events)<br/>
        /// - tools.* - Access prior tool outputs (resolved after the dependent tool runs)<br/>
        /// - inputs.user.latest.text, inputs.user.latest.artifacts[i].artifact_id, .filename, .mime_type, .size_bytes, .purpose - The session's most recent user input: its text and the files uploaded or shared with it, each with the fields of its artifact reference (purpose is set on shared files that have one). text is absent when the input has none, such as files sent without a message. Resolved when the tool runs. A $ref with nothing to read (before the session's first user input, text on an input without text, during session enrichment, or for a tool called from code running in a sandbox) fails to resolve, which fails the tool call unless the $ref has a $default, as in {"$ref": "inputs.user.latest.text", "$default": ""}, whose value is used instead. In a lambda tool's own tool_configurations, inputs.* refs are rejected with 400 when the lambda tool is created, updated, or tested; to use the input there, pass it in through the lambda's own arguments.<br/>
        /// - inputs.user.latest.caller.claims.&lt;name&gt; - A claim from the token of the end user who sent the session's most recent input, with its JSON type, when the token's trusted token issuer lists it in `claims`. Each input carries the claims of the token that sent it, so a refreshed token's claims apply from the next input it sends. A name that is not a plain identifier, such as a namespaced URL, is addressed with a quoted bracket key: `inputs.user.latest.caller.claims['https://acme.com/roles']`. The same rules as inputs.user.latest.text apply: an input whose sender's token does not carry the claim, or files sent without a message, leave it unresolved unless the $ref has a $default.<br/>
        /// - currentDate - The current date/time in ISO 8601 format<br/>
        /// A bracket index may reference another context value. The resolved value becomes the lookup key. The inner path may optionally carry a leading $ root marker:<br/>
        /// - Indirect reference: `{"$ref": "agent.secrets[session.metadata.user_id]"}` looks up the per-user secret named by `session.metadata.user_id`<br/>
        /// - Equivalent forms: `agent.secrets[$session.metadata.user_id]` and `agent.secrets[$.session.metadata.user_id]`<br/>
        /// Example:<br/>
        ///   `{"query": {"$ref": ".session.metadata.query"}}`<br/>
        /// A `$ref` object may also set `$default`, the value used when the reference does not resolve:<br/>
        ///   `{"tier": {"$ref": "session.metadata.tier", "$default": "free"}}`<br/>
        /// To use a literal `"$ref"` value, write `"$$ref"`. The $$ escapes the first $.<br/>
        /// Example: {"connection_string":"postgresql://prod-db:5432/analytics","max_retries":3}
        /// </summary>
        /// <example>{"connection_string":"postgresql://prod-db:5432/analytics","max_retries":3}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("argument_override")]
        public object? ArgumentOverride { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LambdaToolConfigurationVariant2" /> class.
        /// </summary>
        /// <param name="type">
        /// This should always be `lambda`.<br/>
        /// Default Value: lambda<br/>
        /// Example: lambda
        /// </param>
        /// <param name="toolName">
        /// The `name` of a lambda tool, unique among the lambda tools of a customer account.<br/>
        /// Example: calculate_customer_score
        /// </param>
        /// <param name="toolId">
        /// Unique identifier for a tool.<br/>
        /// Example: tol_123e4567-e89b-12d3-a456-426614174000
        /// </param>
        /// <param name="argumentOverride">
        /// Optional hardcoded arguments for tool calls. The key specifies the location in the tool arguments to override. The value specifies what to override with. The agent cannot change these parameters and does not know these values exist.<br/>
        /// The values can also be dynamic references to context values using $ref with dot notation path syntax:<br/>
        /// - Static value: "fixed_value" or 123<br/>
        /// - Dynamic reference: `{"$ref": "session.metadata.field_name"}`<br/>
        /// References resolve at runtime from context:<br/>
        /// - session.metadata.* - Access session metadata fields<br/>
        /// - session.caller.type / .id / .email - The platform-verified identity of the caller who created the session (`user`, `anonymous`, `api_key`, `app_client`, `agent`, or `service_account`. For `user` the `id` is the user's subject; for a user signed in through a trusted token issuer, it is the token's `iss` and `sub` joined as `&lt;iss&gt;|&lt;sub&gt;`; for `anonymous` it is the `vis_` visitor id minted by the widget bootstrap; for `api_key` it is the SHA-256 hex digest of the key's secret value, stable per key but not the `aky_` api key id and never returned by `/v2/api_keys`; for `app_client` it is the app client's `client_id`; for `agent` it is the client id of the service account a Vectara-run agent acts as; for `service_account` it is the client id of a Vectara platform job's account, such as an evaluation run, a pipeline, or a simulation. `email` is present only for `user` callers. A session created by an agent reports `agent`, except a new session that a conversation hand-over opens, which reports the caller the conversation was opened under, regardless of who asked for the hand-over, and reports none when a chat connector thread opened the conversation). The platform derives it from the authenticated request. A client cannot set it or shadow it through session metadata. It resolves only during session-creation enrichment (`session_enrichment.tool_calls` and the `enrichment_only` tool configurations they name). A reference to it from a tool the agent calls mid-conversation stays unresolved and that call fails. An absent value (no email on the caller, or no authenticated identity) leaves the $ref unresolved and fails the call closed. In an `input_transform` jq expression the same absent value reads as `null` instead, so guard it there.<br/>
        /// - agent.metadata.* - Access agent metadata fields<br/>
        /// - agent.secrets.* - Access agent secrets (masked in audit events)<br/>
        /// - tools.* - Access prior tool outputs (resolved after the dependent tool runs)<br/>
        /// - inputs.user.latest.text, inputs.user.latest.artifacts[i].artifact_id, .filename, .mime_type, .size_bytes, .purpose - The session's most recent user input: its text and the files uploaded or shared with it, each with the fields of its artifact reference (purpose is set on shared files that have one). text is absent when the input has none, such as files sent without a message. Resolved when the tool runs. A $ref with nothing to read (before the session's first user input, text on an input without text, during session enrichment, or for a tool called from code running in a sandbox) fails to resolve, which fails the tool call unless the $ref has a $default, as in {"$ref": "inputs.user.latest.text", "$default": ""}, whose value is used instead. In a lambda tool's own tool_configurations, inputs.* refs are rejected with 400 when the lambda tool is created, updated, or tested; to use the input there, pass it in through the lambda's own arguments.<br/>
        /// - inputs.user.latest.caller.claims.&lt;name&gt; - A claim from the token of the end user who sent the session's most recent input, with its JSON type, when the token's trusted token issuer lists it in `claims`. Each input carries the claims of the token that sent it, so a refreshed token's claims apply from the next input it sends. A name that is not a plain identifier, such as a namespaced URL, is addressed with a quoted bracket key: `inputs.user.latest.caller.claims['https://acme.com/roles']`. The same rules as inputs.user.latest.text apply: an input whose sender's token does not carry the claim, or files sent without a message, leave it unresolved unless the $ref has a $default.<br/>
        /// - currentDate - The current date/time in ISO 8601 format<br/>
        /// A bracket index may reference another context value. The resolved value becomes the lookup key. The inner path may optionally carry a leading $ root marker:<br/>
        /// - Indirect reference: `{"$ref": "agent.secrets[session.metadata.user_id]"}` looks up the per-user secret named by `session.metadata.user_id`<br/>
        /// - Equivalent forms: `agent.secrets[$session.metadata.user_id]` and `agent.secrets[$.session.metadata.user_id]`<br/>
        /// Example:<br/>
        ///   `{"query": {"$ref": ".session.metadata.query"}}`<br/>
        /// A `$ref` object may also set `$default`, the value used when the reference does not resolve:<br/>
        ///   `{"tier": {"$ref": "session.metadata.tier", "$default": "free"}}`<br/>
        /// To use a literal `"$ref"` value, write `"$$ref"`. The $$ escapes the first $.<br/>
        /// Example: {"connection_string":"postgresql://prod-db:5432/analytics","max_retries":3}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LambdaToolConfigurationVariant2(
            string type,
            string? toolName,
            string? toolId,
            object? argumentOverride)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.ToolName = toolName;
            this.ToolId = toolId;
            this.ArgumentOverride = argumentOverride;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LambdaToolConfigurationVariant2" /> class.
        /// </summary>
        public LambdaToolConfigurationVariant2()
        {
        }

    }
}