
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Request to update a lambda tool's code, configuration, and metadata.<br/>
    /// When you update the code, the platform re-discovers input and output schemas from function parameter type annotations.
    /// </summary>
    public sealed partial class UpdateLambdaToolRequest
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
        /// Whether the tool should be enabled or disabled.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// Updated user-friendly display name for the tool.<br/>
        /// Example: Updated Calculator Tool
        /// </summary>
        /// <example>Updated Calculator Tool</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// Updated description of what the tool does.<br/>
        /// Example: An updated tool that performs advanced calculations
        /// </summary>
        /// <example>An updated tool that performs advanced calculations</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Updated code for the lambda function. Use function parameter type annotations for automatic schema discovery.<br/>
        /// Object parameters must use `TypedDict`; validation rejects bare `dict` and `Dict[K, V]` parameters.<br/>
        /// The code is validated against the platform's Python environment before it is stored. Code that fails validation, including code that imports a<br/>
        /// package the environment does not provide, is rejected with `400`, and the stored code is left unchanged. The response's `field_errors` names the error under `body.code`.<br/>
        /// If validation is temporarily unavailable, the request fails with `503`, the tool is left unchanged, and the request can be retried later.<br/>
        /// See the `code` field on `CreateLambdaToolRequest` for full details and examples.<br/>
        /// Example: def process(value: float) -&gt; dict:<br/>
        ///     return {"result": value * 2}
        /// </summary>
        /// <example>
        /// def process(value: float) -&gt; dict:<br/>
        ///     return {"result": value * 2}
        /// </example>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        public string? Code { get; set; }

        /// <summary>
        /// Execution configuration for the function.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution_configuration")]
        public global::Vectara.ExecutionConfiguration? ExecutionConfiguration { get; set; }

        /// <summary>
        /// Replaces the tool's `tool_configurations` map. Omit to leave the existing configurations unchanged; set to `null` to clear them.<br/>
        /// See the `tool_configurations` field on `CreateLambdaToolRequest` for semantics and constraints.<br/>
        /// Example: {"fetch_status":{"type":"web_get","argument_override":{"url":"https://status.example.com/api/health"}}}
        /// </summary>
        /// <example>{"fetch_status":{"type":"web_get","argument_override":{"url":"https://status.example.com/api/health"}}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_configurations")]
        public global::System.Collections.Generic.Dictionary<string, global::Vectara.AgentToolConfiguration>? ToolConfigurations { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateLambdaToolRequest" /> class.
        /// </summary>
        /// <param name="type">
        /// This should always be `lambda`.<br/>
        /// Default Value: lambda<br/>
        /// Example: lambda
        /// </param>
        /// <param name="enabled">
        /// Whether the tool should be enabled or disabled.<br/>
        /// Example: true
        /// </param>
        /// <param name="title">
        /// Updated user-friendly display name for the tool.<br/>
        /// Example: Updated Calculator Tool
        /// </param>
        /// <param name="description">
        /// Updated description of what the tool does.<br/>
        /// Example: An updated tool that performs advanced calculations
        /// </param>
        /// <param name="code">
        /// Updated code for the lambda function. Use function parameter type annotations for automatic schema discovery.<br/>
        /// Object parameters must use `TypedDict`; validation rejects bare `dict` and `Dict[K, V]` parameters.<br/>
        /// The code is validated against the platform's Python environment before it is stored. Code that fails validation, including code that imports a<br/>
        /// package the environment does not provide, is rejected with `400`, and the stored code is left unchanged. The response's `field_errors` names the error under `body.code`.<br/>
        /// If validation is temporarily unavailable, the request fails with `503`, the tool is left unchanged, and the request can be retried later.<br/>
        /// See the `code` field on `CreateLambdaToolRequest` for full details and examples.<br/>
        /// Example: def process(value: float) -&gt; dict:<br/>
        ///     return {"result": value * 2}
        /// </param>
        /// <param name="executionConfiguration">
        /// Execution configuration for the function.
        /// </param>
        /// <param name="toolConfigurations">
        /// Replaces the tool's `tool_configurations` map. Omit to leave the existing configurations unchanged; set to `null` to clear them.<br/>
        /// See the `tool_configurations` field on `CreateLambdaToolRequest` for semantics and constraints.<br/>
        /// Example: {"fetch_status":{"type":"web_get","argument_override":{"url":"https://status.example.com/api/health"}}}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateLambdaToolRequest(
            string type,
            bool? enabled,
            string? title,
            string? description,
            string? code,
            global::Vectara.ExecutionConfiguration? executionConfiguration,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.AgentToolConfiguration>? toolConfigurations)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Enabled = enabled;
            this.Title = title;
            this.Description = description;
            this.Code = code;
            this.ExecutionConfiguration = executionConfiguration;
            this.ToolConfigurations = toolConfigurations;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateLambdaToolRequest" /> class.
        /// </summary>
        public UpdateLambdaToolRequest()
        {
        }

    }
}