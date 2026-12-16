
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Request to create a new lambda tool. Lambda tools are user-defined functions that run in a secure, sandboxed Python environment.<br/>
    /// Input and output schemas are automatically discovered from function parameter type annotations in your code.<br/>
    /// When `tool_configurations` is set, each configured tool is callable from the lambda tool's code as a<br/>
    /// function on the built-in `tool` module. `$ref` values in those configurations resolve against the hosting agent<br/>
    /// and session at execution time.
    /// </summary>
    public sealed partial class CreateLambdaToolRequest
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
        /// The unique name of the tool (used as the function identifier).<br/>
        /// Example: calculate_customer_score
        /// </summary>
        /// <example>calculate_customer_score</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Human-readable title of the tool displayed in the UI.<br/>
        /// Example: Customer Score Calculator
        /// </summary>
        /// <example>Customer Score Calculator</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// A detailed description of what the function does, when to use it, and what it returns.<br/>
        /// Example: Calculate a customer score based on order history and revenue. Returns a score between 0-100.
        /// </summary>
        /// <example>Calculate a customer score based on order history and revenue. Returns a score between 0-100.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

        /// <summary>
        /// The programming language.<br/>
        /// Default Value: python<br/>
        /// Example: python
        /// </summary>
        /// <example>python</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.CreateLambdaToolRequestLanguageJsonConverter))]
        public global::Vectara.CreateLambdaToolRequestLanguage? Language { get; set; }

        /// <summary>
        /// The Python code for the function.<br/>
        /// **Required**: Must define a `process()` entry point function. Use type annotations on parameters for automatic schema discovery.<br/>
        /// **Validation**: The code is validated against the platform's Python environment before the tool is created. Code that fails validation,<br/>
        /// including code that imports a package the environment does not provide, is rejected with `400`. The response's `field_errors` names the error under `body.code`.<br/>
        /// If validation is temporarily unavailable, the tool is still created, with `function_definition.validation_status` `pending`: the code runs as stored, and an error in it<br/>
        /// surfaces when the tool runs.<br/>
        /// **Parameters**: Passed as keyword arguments matched to the function signature.<br/>
        /// **Return types**: Can return any JSON-serializable type (strings, numbers, booleans, lists, or objects).<br/>
        /// **Parameter Descriptions**: Use docstrings to provide descriptions for parameters (Google, NumPy, ReST, and Epydoc styles are supported). The platform extracts these descriptions and includes them in the input schema. This gives agents better context about how to use each parameter.<br/>
        /// **Example with Google-style docstring:**<br/>
        /// ```python<br/>
        /// def process(order_count: int, total_revenue: float, days_active: int = 1) -&gt; dict:<br/>
        ///     """Calculate customer engagement score.<br/>
        ///     Args:<br/>
        ///         order_count: The number of orders placed by the customer.<br/>
        ///         total_revenue: Total revenue in USD from the customer.<br/>
        ///         days_active: Number of days the customer was active (default: 1).<br/>
        ///     Returns:<br/>
        ///         A dict with the calculated score.<br/>
        ///     """<br/>
        ///     score = (order_count * 10 + total_revenue * 0.1) / days_active<br/>
        ///     return {'score': round(score, 2)}<br/>
        /// ```<br/>
        /// This produces an input schema with descriptions:<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "type": "object",<br/>
        ///   "properties": {<br/>
        ///     "order_count": {<br/>
        ///       "type": "integer",<br/>
        ///       "description": "The number of orders placed by the customer."<br/>
        ///     },<br/>
        ///     "total_revenue": {<br/>
        ///       "type": "number",<br/>
        ///       "description": "Total revenue in USD from the customer."<br/>
        ///     },<br/>
        ///     "days_active": {<br/>
        ///       "type": "integer",<br/>
        ///       "description": "Number of days the customer was active (default: 1)."<br/>
        ///     }<br/>
        ///   },<br/>
        ///   "required": ["order_count", "total_revenue"]<br/>
        /// }<br/>
        /// ```<br/>
        /// **Example: Returning a number**<br/>
        /// ```python<br/>
        /// def process(x: int, y: int) -&gt; int:<br/>
        ///     return x + y<br/>
        /// ```<br/>
        /// **Example: Returning a string**<br/>
        /// ```python<br/>
        /// def process(name: str) -&gt; str:<br/>
        ///     return f"Hello, {name}!"<br/>
        /// ```<br/>
        /// **Example: Returning a boolean**<br/>
        /// ```python<br/>
        /// def process(value: int, threshold: int) -&gt; bool:<br/>
        ///     return value &gt; threshold<br/>
        /// ```<br/>
        /// **Example: Returning a list**<br/>
        /// ```python<br/>
        /// from typing import List<br/>
        /// def process(items: List[str]) -&gt; List[str]:<br/>
        ///     return sorted(items)<br/>
        /// ```<br/>
        /// **Example: Returning an object (dict)**<br/>
        /// ```python<br/>
        /// def process(order_count: int, total_revenue: float, days_active: int = 1) -&gt; dict:<br/>
        ///     score = (order_count * 10 + total_revenue * 0.1) / days_active<br/>
        ///     return {'score': round(score, 2), 'rating': 'high' if score &gt; 100 else 'low'}<br/>
        /// ```<br/>
        /// For complex types, use the `typing` module:<br/>
        /// ```python<br/>
        /// from typing import List<br/>
        /// def process(items: List[str], count: int) -&gt; dict:<br/>
        ///     return {'total': len(items) * count}<br/>
        /// ```<br/>
        /// **Object parameters must use TypedDict**: Validation rejects bare `dict` and `Dict[K, V]` parameters. All object-typed parameters must use `TypedDict` to define explicit fields. This ensures the agent receives a clear schema for each parameter.<br/>
        /// ```python<br/>
        /// from typing import TypedDict, Optional<br/>
        /// class Adjustment(TypedDict, total=False):<br/>
        ///     monthly_premium: float<br/>
        ///     target_income_age: int<br/>
        ///     illustrated_rate: float<br/>
        /// def process(client_id: str, adjustment: Adjustment) -&gt; dict:<br/>
        ///     return {"client_id": client_id, "adjustment": adjustment}<br/>
        /// ```<br/>
        /// TypedDict supports inheritance, `Optional` fields, nested TypedDicts, and `total=False` to make all fields optional.<br/>
        /// **Constraining parameters to specific values with Literal**: Use `Literal` to restrict a parameter to a fixed set of allowed values. This generates an `enum` constraint in the JSON schema, helping the agent choose valid options.<br/>
        /// ```python<br/>
        /// from typing import Literal<br/>
        /// def process(status: Literal["active", "inactive", "pending"], priority: Literal[1, 2, 3]) -&gt; dict:<br/>
        ///     return {"status": status, "priority": priority}<br/>
        /// ```<br/>
        /// When `tool_configurations` is set, the code can call those tools through the built-in `tool` module; see the `tool_configurations` field.<br/>
        /// Example: def process(order_count: int, total_revenue: float, days_active: int = 1) -&gt; dict:<br/>
        ///     score = (order_count * 10 + total_revenue * 0.1) / days_active<br/>
        ///     return {'score': round(score, 2)}
        /// </summary>
        /// <example>
        /// def process(order_count: int, total_revenue: float, days_active: int = 1) -&gt; dict:<br/>
        ///     score = (order_count * 10 + total_revenue * 0.1) / days_active<br/>
        ///     return {'score': round(score, 2)}
        /// </example>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Code { get; set; }

        /// <summary>
        /// Execution configuration for the function.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution_configuration")]
        public global::Vectara.ExecutionConfiguration? ExecutionConfiguration { get; set; }

        /// <summary>
        /// Named configurations of other tools this lambda may invoke from its Python code through the built-in `tool` module. Each entry is exposed as<br/>
        /// `tool.&lt;name&gt;(param=value)`; `tool.list()` returns their names and schemas, and failures raise `tool.ToolError`.<br/>
        /// `$ref` values inside `argument_override` resolve against the hosting agent and session at execution time — `agent.metadata.*`, `agent.secrets.*`, and<br/>
        /// `session.metadata.*` only. These configurations are private to the tool: they never appear on the hosting agent's callable tools, and their calls produce<br/>
        /// no session events.<br/>
        /// A configured tool may itself be a lambda with its own `tool_configurations`; there is no fixed nesting depth. A session wires at most 1,024 lambda scopes; lambdas past that cap run without their `tool` and `artifacts` bridges. One run allows at most 50 concurrent and 10,000 total in-code tool invocations across every composed lambda; a lambda that reappears on its own composition path is wired with no composed tools, so its `tool.*` calls fail rather than recurse.<br/>
        /// Each configuration name is how the code calls it (`tool.&lt;name&gt;`), so it must be a valid identifier: a letter followed by letters, digits, or<br/>
        /// underscores.<br/>
        /// See `POST /v2/tools/test` for exercising these calls without persisting the tool.<br/>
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
        /// Initializes a new instance of the <see cref="CreateLambdaToolRequest" /> class.
        /// </summary>
        /// <param name="type">
        /// This should always be `lambda`.<br/>
        /// Default Value: lambda<br/>
        /// Example: lambda
        /// </param>
        /// <param name="name">
        /// The unique name of the tool (used as the function identifier).<br/>
        /// Example: calculate_customer_score
        /// </param>
        /// <param name="description">
        /// A detailed description of what the function does, when to use it, and what it returns.<br/>
        /// Example: Calculate a customer score based on order history and revenue. Returns a score between 0-100.
        /// </param>
        /// <param name="code">
        /// The Python code for the function.<br/>
        /// **Required**: Must define a `process()` entry point function. Use type annotations on parameters for automatic schema discovery.<br/>
        /// **Validation**: The code is validated against the platform's Python environment before the tool is created. Code that fails validation,<br/>
        /// including code that imports a package the environment does not provide, is rejected with `400`. The response's `field_errors` names the error under `body.code`.<br/>
        /// If validation is temporarily unavailable, the tool is still created, with `function_definition.validation_status` `pending`: the code runs as stored, and an error in it<br/>
        /// surfaces when the tool runs.<br/>
        /// **Parameters**: Passed as keyword arguments matched to the function signature.<br/>
        /// **Return types**: Can return any JSON-serializable type (strings, numbers, booleans, lists, or objects).<br/>
        /// **Parameter Descriptions**: Use docstrings to provide descriptions for parameters (Google, NumPy, ReST, and Epydoc styles are supported). The platform extracts these descriptions and includes them in the input schema. This gives agents better context about how to use each parameter.<br/>
        /// **Example with Google-style docstring:**<br/>
        /// ```python<br/>
        /// def process(order_count: int, total_revenue: float, days_active: int = 1) -&gt; dict:<br/>
        ///     """Calculate customer engagement score.<br/>
        ///     Args:<br/>
        ///         order_count: The number of orders placed by the customer.<br/>
        ///         total_revenue: Total revenue in USD from the customer.<br/>
        ///         days_active: Number of days the customer was active (default: 1).<br/>
        ///     Returns:<br/>
        ///         A dict with the calculated score.<br/>
        ///     """<br/>
        ///     score = (order_count * 10 + total_revenue * 0.1) / days_active<br/>
        ///     return {'score': round(score, 2)}<br/>
        /// ```<br/>
        /// This produces an input schema with descriptions:<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "type": "object",<br/>
        ///   "properties": {<br/>
        ///     "order_count": {<br/>
        ///       "type": "integer",<br/>
        ///       "description": "The number of orders placed by the customer."<br/>
        ///     },<br/>
        ///     "total_revenue": {<br/>
        ///       "type": "number",<br/>
        ///       "description": "Total revenue in USD from the customer."<br/>
        ///     },<br/>
        ///     "days_active": {<br/>
        ///       "type": "integer",<br/>
        ///       "description": "Number of days the customer was active (default: 1)."<br/>
        ///     }<br/>
        ///   },<br/>
        ///   "required": ["order_count", "total_revenue"]<br/>
        /// }<br/>
        /// ```<br/>
        /// **Example: Returning a number**<br/>
        /// ```python<br/>
        /// def process(x: int, y: int) -&gt; int:<br/>
        ///     return x + y<br/>
        /// ```<br/>
        /// **Example: Returning a string**<br/>
        /// ```python<br/>
        /// def process(name: str) -&gt; str:<br/>
        ///     return f"Hello, {name}!"<br/>
        /// ```<br/>
        /// **Example: Returning a boolean**<br/>
        /// ```python<br/>
        /// def process(value: int, threshold: int) -&gt; bool:<br/>
        ///     return value &gt; threshold<br/>
        /// ```<br/>
        /// **Example: Returning a list**<br/>
        /// ```python<br/>
        /// from typing import List<br/>
        /// def process(items: List[str]) -&gt; List[str]:<br/>
        ///     return sorted(items)<br/>
        /// ```<br/>
        /// **Example: Returning an object (dict)**<br/>
        /// ```python<br/>
        /// def process(order_count: int, total_revenue: float, days_active: int = 1) -&gt; dict:<br/>
        ///     score = (order_count * 10 + total_revenue * 0.1) / days_active<br/>
        ///     return {'score': round(score, 2), 'rating': 'high' if score &gt; 100 else 'low'}<br/>
        /// ```<br/>
        /// For complex types, use the `typing` module:<br/>
        /// ```python<br/>
        /// from typing import List<br/>
        /// def process(items: List[str], count: int) -&gt; dict:<br/>
        ///     return {'total': len(items) * count}<br/>
        /// ```<br/>
        /// **Object parameters must use TypedDict**: Validation rejects bare `dict` and `Dict[K, V]` parameters. All object-typed parameters must use `TypedDict` to define explicit fields. This ensures the agent receives a clear schema for each parameter.<br/>
        /// ```python<br/>
        /// from typing import TypedDict, Optional<br/>
        /// class Adjustment(TypedDict, total=False):<br/>
        ///     monthly_premium: float<br/>
        ///     target_income_age: int<br/>
        ///     illustrated_rate: float<br/>
        /// def process(client_id: str, adjustment: Adjustment) -&gt; dict:<br/>
        ///     return {"client_id": client_id, "adjustment": adjustment}<br/>
        /// ```<br/>
        /// TypedDict supports inheritance, `Optional` fields, nested TypedDicts, and `total=False` to make all fields optional.<br/>
        /// **Constraining parameters to specific values with Literal**: Use `Literal` to restrict a parameter to a fixed set of allowed values. This generates an `enum` constraint in the JSON schema, helping the agent choose valid options.<br/>
        /// ```python<br/>
        /// from typing import Literal<br/>
        /// def process(status: Literal["active", "inactive", "pending"], priority: Literal[1, 2, 3]) -&gt; dict:<br/>
        ///     return {"status": status, "priority": priority}<br/>
        /// ```<br/>
        /// When `tool_configurations` is set, the code can call those tools through the built-in `tool` module; see the `tool_configurations` field.<br/>
        /// Example: def process(order_count: int, total_revenue: float, days_active: int = 1) -&gt; dict:<br/>
        ///     score = (order_count * 10 + total_revenue * 0.1) / days_active<br/>
        ///     return {'score': round(score, 2)}
        /// </param>
        /// <param name="title">
        /// Human-readable title of the tool displayed in the UI.<br/>
        /// Example: Customer Score Calculator
        /// </param>
        /// <param name="language">
        /// The programming language.<br/>
        /// Default Value: python<br/>
        /// Example: python
        /// </param>
        /// <param name="executionConfiguration">
        /// Execution configuration for the function.
        /// </param>
        /// <param name="toolConfigurations">
        /// Named configurations of other tools this lambda may invoke from its Python code through the built-in `tool` module. Each entry is exposed as<br/>
        /// `tool.&lt;name&gt;(param=value)`; `tool.list()` returns their names and schemas, and failures raise `tool.ToolError`.<br/>
        /// `$ref` values inside `argument_override` resolve against the hosting agent and session at execution time — `agent.metadata.*`, `agent.secrets.*`, and<br/>
        /// `session.metadata.*` only. These configurations are private to the tool: they never appear on the hosting agent's callable tools, and their calls produce<br/>
        /// no session events.<br/>
        /// A configured tool may itself be a lambda with its own `tool_configurations`; there is no fixed nesting depth. A session wires at most 1,024 lambda scopes; lambdas past that cap run without their `tool` and `artifacts` bridges. One run allows at most 50 concurrent and 10,000 total in-code tool invocations across every composed lambda; a lambda that reappears on its own composition path is wired with no composed tools, so its `tool.*` calls fail rather than recurse.<br/>
        /// Each configuration name is how the code calls it (`tool.&lt;name&gt;`), so it must be a valid identifier: a letter followed by letters, digits, or<br/>
        /// underscores.<br/>
        /// See `POST /v2/tools/test` for exercising these calls without persisting the tool.<br/>
        /// Example: {"fetch_status":{"type":"web_get","argument_override":{"url":"https://status.example.com/api/health"}}}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateLambdaToolRequest(
            string type,
            string name,
            string description,
            string code,
            string? title,
            global::Vectara.CreateLambdaToolRequestLanguage? language,
            global::Vectara.ExecutionConfiguration? executionConfiguration,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.AgentToolConfiguration>? toolConfigurations)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Title = title;
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.Language = language;
            this.Code = code ?? throw new global::System.ArgumentNullException(nameof(code));
            this.ExecutionConfiguration = executionConfiguration;
            this.ToolConfigurations = toolConfigurations;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateLambdaToolRequest" /> class.
        /// </summary>
        public CreateLambdaToolRequest()
        {
        }

    }
}