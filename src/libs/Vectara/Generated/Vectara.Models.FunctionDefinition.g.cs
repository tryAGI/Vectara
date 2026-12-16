
#nullable enable

namespace Vectara
{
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
    public sealed partial class FunctionDefinition
    {
        /// <summary>
        /// The programming language of the function.<br/>
        /// Example: python
        /// </summary>
        /// <example>python</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.FunctionDefinitionLanguageJsonConverter))]
        public global::Vectara.FunctionDefinitionLanguage Language { get; set; }

        /// <summary>
        /// The function code.<br/>
        /// **Required**: Must define a `process()` entry point function. Use type annotations on parameters for automatic schema discovery.<br/>
        /// Parameters are passed as keyword arguments matched to the function signature.<br/>
        /// Example: def process(data: list, threshold: float = 0):<br/>
        ///     filtered = [x for x in data if x &gt; threshold]<br/>
        ///     return {<br/>
        ///         'count': len(filtered),<br/>
        ///         'average': sum(filtered) / len(filtered) if filtered else 0,<br/>
        ///         'filtered_data': filtered<br/>
        ///     }
        /// </summary>
        /// <example>
        /// def process(data: list, threshold: float = 0):<br/>
        ///     filtered = [x for x in data if x &gt; threshold]<br/>
        ///     return {<br/>
        ///         'count': len(filtered),<br/>
        ///         'average': sum(filtered) / len(filtered) if filtered else 0,<br/>
        ///         'filtered_data': filtered<br/>
        ///     }
        /// </example>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Code { get; set; }

        /// <summary>
        /// The validation status of the code.<br/>
        /// Example: valid
        /// </summary>
        /// <example>valid</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("validation_status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.FunctionDefinitionValidationStatusJsonConverter))]
        public global::Vectara.FunctionDefinitionValidationStatus? ValidationStatus { get; set; }

        /// <summary>
        /// List of validation errors if the code is invalid.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("validation_errors")]
        public global::System.Collections.Generic.IList<string>? ValidationErrors { get; set; }

        /// <summary>
        /// Execution configuration for the function.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution_configuration")]
        public global::Vectara.ExecutionConfiguration? ExecutionConfiguration { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionDefinition" /> class.
        /// </summary>
        /// <param name="code">
        /// The function code.<br/>
        /// **Required**: Must define a `process()` entry point function. Use type annotations on parameters for automatic schema discovery.<br/>
        /// Parameters are passed as keyword arguments matched to the function signature.<br/>
        /// Example: def process(data: list, threshold: float = 0):<br/>
        ///     filtered = [x for x in data if x &gt; threshold]<br/>
        ///     return {<br/>
        ///         'count': len(filtered),<br/>
        ///         'average': sum(filtered) / len(filtered) if filtered else 0,<br/>
        ///         'filtered_data': filtered<br/>
        ///     }
        /// </param>
        /// <param name="language">
        /// The programming language of the function.<br/>
        /// Example: python
        /// </param>
        /// <param name="validationStatus">
        /// The validation status of the code.<br/>
        /// Example: valid
        /// </param>
        /// <param name="validationErrors">
        /// List of validation errors if the code is invalid.
        /// </param>
        /// <param name="executionConfiguration">
        /// Execution configuration for the function.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FunctionDefinition(
            string code,
            global::Vectara.FunctionDefinitionLanguage language,
            global::Vectara.FunctionDefinitionValidationStatus? validationStatus,
            global::System.Collections.Generic.IList<string>? validationErrors,
            global::Vectara.ExecutionConfiguration? executionConfiguration)
        {
            this.Language = language;
            this.Code = code ?? throw new global::System.ArgumentNullException(nameof(code));
            this.ValidationStatus = validationStatus;
            this.ValidationErrors = validationErrors;
            this.ExecutionConfiguration = executionConfiguration;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionDefinition" /> class.
        /// </summary>
        public FunctionDefinition()
        {
        }

    }
}