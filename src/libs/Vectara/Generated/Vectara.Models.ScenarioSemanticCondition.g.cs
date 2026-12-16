
#nullable enable

namespace Vectara
{
    /// <summary>
    /// A natural-language condition, decided by the simulator agent over the session. Suited<br/>
    /// to judgments no structured signal can express.
    /// </summary>
    public sealed partial class ScenarioSemanticCondition
    {
        /// <summary>
        /// Discriminator selecting the condition shape. Always `semantic`.<br/>
        /// Default Value: semantic
        /// </summary>
        /// <default>"semantic"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "semantic";

        /// <summary>
        /// A statement about the session; the rule fires when the simulator finds it true.<br/>
        /// Rendered as a Velocity template against the turn a `deterministic` condition reads —<br/>
        /// `$turn`, `$input_turn`, `$output.text`, `$tools.&lt;name&gt;.called`, `$agent.&lt;field&gt;`,<br/>
        /// `$session.&lt;field&gt;` — with secret values masked (`****`). Note the form is `$output.text`,<br/>
        /// not the `$.output.text` an expression uses. Writing the scenario rejects text that does not<br/>
        /// compile and any name beyond those, so a typo like `$sesion` is a 400; the fields below a<br/>
        /// name are yours to choose, and a missing one fails the simulation that reads it. Write a<br/>
        /// literal dollar as `#set($d = '$')` then `${d}`, as a backslash does not escape.<br/>
        /// Example: the agent refuses to help or deflects the question twice in a row
        /// </summary>
        /// <example>the agent refuses to help or deflects the question twice in a row</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("statement")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Statement { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioSemanticCondition" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the condition shape. Always `semantic`.<br/>
        /// Default Value: semantic
        /// </param>
        /// <param name="statement">
        /// A statement about the session; the rule fires when the simulator finds it true.<br/>
        /// Rendered as a Velocity template against the turn a `deterministic` condition reads —<br/>
        /// `$turn`, `$input_turn`, `$output.text`, `$tools.&lt;name&gt;.called`, `$agent.&lt;field&gt;`,<br/>
        /// `$session.&lt;field&gt;` — with secret values masked (`****`). Note the form is `$output.text`,<br/>
        /// not the `$.output.text` an expression uses. Writing the scenario rejects text that does not<br/>
        /// compile and any name beyond those, so a typo like `$sesion` is a 400; the fields below a<br/>
        /// name are yours to choose, and a missing one fails the simulation that reads it. Write a<br/>
        /// literal dollar as `#set($d = '$')` then `${d}`, as a backslash does not escape.<br/>
        /// Example: the agent refuses to help or deflects the question twice in a row
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ScenarioSemanticCondition(
            string type,
            string statement)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Statement = statement ?? throw new global::System.ArgumentNullException(nameof(statement));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioSemanticCondition" /> class.
        /// </summary>
        public ScenarioSemanticCondition()
        {
        }

    }
}