
#nullable enable

namespace Vectara
{
    /// <summary>
    /// A deterministic condition, evaluated without an LLM call.
    /// </summary>
    public sealed partial class ScenarioDeterministicCondition
    {
        /// <summary>
        /// Discriminator selecting the condition shape. Always `deterministic`.<br/>
        /// Default Value: deterministic
        /// </summary>
        /// <default>"deterministic"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "deterministic";

        /// <summary>
        /// A UserFn expression evaluated against the target's just-completed turn, returning a<br/>
        /// boolean. The expression reads the turn as JSON with `get('$.…')`:<br/>
        /// - `$.output.text`: the response text.<br/>
        /// - `$.output.&lt;field&gt;`: structured-output fields.<br/>
        /// - `$.text`: the agent's text in the turn.<br/>
        /// - `$.tools.&lt;name&gt;.called`: whether the tool was called in the turn. Every tool configured on the target is present, so an uncalled one reads `false`.<br/>
        /// - `$.tools.&lt;name&gt;.count` / `.calls`: how many times it was called in the turn, and which calls.<br/>
        /// - `$.tools.&lt;name&gt;.inputs.latest.…` / `.outputs.latest.…`: the latest call's arguments and output.<br/>
        /// - `$.tool_calls[j].name` / `.arguments` / `.output` / `.error`: the turn's tool calls in order, so `get('$.tool_calls[0].name')` is the first tool the turn called.<br/>
        /// - `$.errors[k].message` / `.tool`: failures in the turn.<br/>
        /// - `$.turn`: the 1-based index of the turn, so also how many turns the target has taken.<br/>
        /// - `$.input_turn`: the same count since the move to this input, so 1 on the first turn there. A self-edge does not reset it, moving elsewhere does.<br/>
        /// - `$.agent.key`, `$.agent.name`, `$.agent.description`, `$.agent.metadata.&lt;field&gt;`: the target agent.<br/>
        /// - `$.session.key`, `$.session.name`, `$.session.description`, `$.session.metadata.&lt;field&gt;`: the session the target runs on, including the `session_metadata` it was created with.<br/>
        /// A criterion of a `userfn` evaluator reads these paths over the whole session instead of one turn, except `$.turn` and `$.input_turn`, which only a turn carries. It also reads `$.turns`, the session turn by turn, and `$.expected`, the session's answer key.<br/>
        /// Example: get('$.tools.upgrade_subscription.called') == true
        /// </summary>
        /// <example>get('$.tools.upgrade_subscription.called') == true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expression")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Expression { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioDeterministicCondition" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the condition shape. Always `deterministic`.<br/>
        /// Default Value: deterministic
        /// </param>
        /// <param name="expression">
        /// A UserFn expression evaluated against the target's just-completed turn, returning a<br/>
        /// boolean. The expression reads the turn as JSON with `get('$.…')`:<br/>
        /// - `$.output.text`: the response text.<br/>
        /// - `$.output.&lt;field&gt;`: structured-output fields.<br/>
        /// - `$.text`: the agent's text in the turn.<br/>
        /// - `$.tools.&lt;name&gt;.called`: whether the tool was called in the turn. Every tool configured on the target is present, so an uncalled one reads `false`.<br/>
        /// - `$.tools.&lt;name&gt;.count` / `.calls`: how many times it was called in the turn, and which calls.<br/>
        /// - `$.tools.&lt;name&gt;.inputs.latest.…` / `.outputs.latest.…`: the latest call's arguments and output.<br/>
        /// - `$.tool_calls[j].name` / `.arguments` / `.output` / `.error`: the turn's tool calls in order, so `get('$.tool_calls[0].name')` is the first tool the turn called.<br/>
        /// - `$.errors[k].message` / `.tool`: failures in the turn.<br/>
        /// - `$.turn`: the 1-based index of the turn, so also how many turns the target has taken.<br/>
        /// - `$.input_turn`: the same count since the move to this input, so 1 on the first turn there. A self-edge does not reset it, moving elsewhere does.<br/>
        /// - `$.agent.key`, `$.agent.name`, `$.agent.description`, `$.agent.metadata.&lt;field&gt;`: the target agent.<br/>
        /// - `$.session.key`, `$.session.name`, `$.session.description`, `$.session.metadata.&lt;field&gt;`: the session the target runs on, including the `session_metadata` it was created with.<br/>
        /// A criterion of a `userfn` evaluator reads these paths over the whole session instead of one turn, except `$.turn` and `$.input_turn`, which only a turn carries. It also reads `$.turns`, the session turn by turn, and `$.expected`, the session's answer key.<br/>
        /// Example: get('$.tools.upgrade_subscription.called') == true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ScenarioDeterministicCondition(
            string type,
            string expression)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Expression = expression ?? throw new global::System.ArgumentNullException(nameof(expression));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioDeterministicCondition" /> class.
        /// </summary>
        public ScenarioDeterministicCondition()
        {
        }

    }
}