
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class EndUserErrorEventVariant2
    {
        /// <summary>
        /// Default Value: error
        /// </summary>
        /// <default>"error"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "error";

        /// <summary>
        /// Why the turn failed: `context_limit_exceeded` when the conversation no longer fits the model's context window,<br/>
        /// `step_transition_limit_exceeded` when the agent moved between steps more often than its configuration allows, and<br/>
        /// `failed` for any other failure. New values may be added; treat an unknown value as `failed`.<br/>
        /// Example: context_limit_exceeded
        /// </summary>
        /// <example>context_limit_exceeded</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Code { get; set; }

        /// <summary>
        /// A description of the failure that can be shown to the end user as is.<br/>
        /// Example: The agent request failed.
        /// </summary>
        /// <example>The agent request failed.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EndUserErrorEventVariant2" /> class.
        /// </summary>
        /// <param name="type">
        /// Default Value: error
        /// </param>
        /// <param name="code">
        /// Why the turn failed: `context_limit_exceeded` when the conversation no longer fits the model's context window,<br/>
        /// `step_transition_limit_exceeded` when the agent moved between steps more often than its configuration allows, and<br/>
        /// `failed` for any other failure. New values may be added; treat an unknown value as `failed`.<br/>
        /// Example: context_limit_exceeded
        /// </param>
        /// <param name="message">
        /// A description of the failure that can be shown to the end user as is.<br/>
        /// Example: The agent request failed.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EndUserErrorEventVariant2(
            string type,
            string code,
            string message)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Code = code ?? throw new global::System.ArgumentNullException(nameof(code));
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EndUserErrorEventVariant2" /> class.
        /// </summary>
        public EndUserErrorEventVariant2()
        {
        }

    }
}