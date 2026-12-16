
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class LambdaToolVariant2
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
        /// The programming language of the lambda function.<br/>
        /// Default Value: python<br/>
        /// Example: python
        /// </summary>
        /// <default>global::Vectara.LambdaToolVariant2Language.Python</default>
        /// <example>python</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.LambdaToolVariant2LanguageJsonConverter))]
        public global::Vectara.LambdaToolVariant2Language Language { get; set; } = global::Vectara.LambdaToolVariant2Language.Python;

        /// <summary>
        /// Definition of a function to be executed as a tool in a sandboxed environment.<br/>
        /// **Python Environment:**<br/>
        /// - Python version: 3.12 or later, chosen by the platform<br/>
        /// - Execution: isolated, with no network access; starting threads or processes is not supported and may fail<br/>
        /// - **Preinstalled packages**: the standard library plus `numpy`, `pandas`, `openpyxl`, `xlrd`, `xlsxwriter`, `python-docx`, `python-pptx`, `lxml`, and `pillow`. Import `python-docx` as `docx`, `python-pptx` as `pptx`, and `pillow` as `PIL`.<br/>
        /// - Memory: fixed by the execution environment and not configurable per function<br/>
        /// - Validation: code is validated when the tool is created and whenever its code is updated; stored code that is not updated keeps running, unchanged, in the environment it was stored for, including code stored with `function_definition.validation_status` `pending`<br/>
        /// - Execution timeout: 30 seconds (configurable up to 21600 seconds)<br/>
        /// - File system access: a writable temporary workspace, discarded after each execution<br/>
        /// - No custom package installation supported<br/>
        /// **Type Annotations:**<br/>
        /// - Use type annotations for automatic input/output schema discovery<br/>
        /// - Supported typing constructs: `List`, `Dict`, `Optional`, `Union`, `Literal`<br/>
        /// - Import from `typing` module when using complex types<br/>
        /// **Docstring Parameter Descriptions:**<br/>
        /// - Use docstrings to provide descriptions for parameters (Google, NumPy, ReST, and Epydoc styles are supported)<br/>
        /// - The platform extracts parameter descriptions and includes them in the input schema<br/>
        /// - This gives agents better context about how to use each parameter
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("function_definition")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.FunctionDefinition FunctionDefinition { get; set; }

        /// <summary>
        /// Execution configuration for the function.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution_configuration")]
        public global::Vectara.ExecutionConfiguration? ExecutionConfiguration { get; set; }

        /// <summary>
        /// Named tool configurations private to this lambda tool, each callable from the tool's code as `tool.&lt;name&gt;(...)`. They do not appear on<br/>
        /// the hosting agent's tool surface, and their calls produce no session events. `$ref`s in `argument_override` resolve against the hosting<br/>
        /// agent and session at execution time.<br/>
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
        /// Initializes a new instance of the <see cref="LambdaToolVariant2" /> class.
        /// </summary>
        /// <param name="type">
        /// This should always be `lambda`.<br/>
        /// Default Value: lambda<br/>
        /// Example: lambda
        /// </param>
        /// <param name="functionDefinition">
        /// Definition of a function to be executed as a tool in a sandboxed environment.<br/>
        /// **Python Environment:**<br/>
        /// - Python version: 3.12 or later, chosen by the platform<br/>
        /// - Execution: isolated, with no network access; starting threads or processes is not supported and may fail<br/>
        /// - **Preinstalled packages**: the standard library plus `numpy`, `pandas`, `openpyxl`, `xlrd`, `xlsxwriter`, `python-docx`, `python-pptx`, `lxml`, and `pillow`. Import `python-docx` as `docx`, `python-pptx` as `pptx`, and `pillow` as `PIL`.<br/>
        /// - Memory: fixed by the execution environment and not configurable per function<br/>
        /// - Validation: code is validated when the tool is created and whenever its code is updated; stored code that is not updated keeps running, unchanged, in the environment it was stored for, including code stored with `function_definition.validation_status` `pending`<br/>
        /// - Execution timeout: 30 seconds (configurable up to 21600 seconds)<br/>
        /// - File system access: a writable temporary workspace, discarded after each execution<br/>
        /// - No custom package installation supported<br/>
        /// **Type Annotations:**<br/>
        /// - Use type annotations for automatic input/output schema discovery<br/>
        /// - Supported typing constructs: `List`, `Dict`, `Optional`, `Union`, `Literal`<br/>
        /// - Import from `typing` module when using complex types<br/>
        /// **Docstring Parameter Descriptions:**<br/>
        /// - Use docstrings to provide descriptions for parameters (Google, NumPy, ReST, and Epydoc styles are supported)<br/>
        /// - The platform extracts parameter descriptions and includes them in the input schema<br/>
        /// - This gives agents better context about how to use each parameter
        /// </param>
        /// <param name="executionConfiguration">
        /// Execution configuration for the function.
        /// </param>
        /// <param name="toolConfigurations">
        /// Named tool configurations private to this lambda tool, each callable from the tool's code as `tool.&lt;name&gt;(...)`. They do not appear on<br/>
        /// the hosting agent's tool surface, and their calls produce no session events. `$ref`s in `argument_override` resolve against the hosting<br/>
        /// agent and session at execution time.<br/>
        /// Example: {"fetch_status":{"type":"web_get","argument_override":{"url":"https://status.example.com/api/health"}}}
        /// </param>
        /// <param name="language">
        /// The programming language of the lambda function.<br/>
        /// Default Value: python<br/>
        /// Example: python
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LambdaToolVariant2(
            string type,
            global::Vectara.FunctionDefinition functionDefinition,
            global::Vectara.ExecutionConfiguration? executionConfiguration,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.AgentToolConfiguration>? toolConfigurations,
            global::Vectara.LambdaToolVariant2Language language = global::Vectara.LambdaToolVariant2Language.Python)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Language = language;
            this.FunctionDefinition = functionDefinition ?? throw new global::System.ArgumentNullException(nameof(functionDefinition));
            this.ExecutionConfiguration = executionConfiguration;
            this.ToolConfigurations = toolConfigurations;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LambdaToolVariant2" /> class.
        /// </summary>
        public LambdaToolVariant2()
        {
        }

    }
}