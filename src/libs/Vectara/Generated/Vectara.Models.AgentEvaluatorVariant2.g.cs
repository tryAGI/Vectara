
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentEvaluatorVariant2
    {
        /// <summary>
        /// Selects the judge-agent variant of the evaluator union. Always `agent`.<br/>
        /// Default Value: agent<br/>
        /// Example: agent
        /// </summary>
        /// <default>"agent"</default>
        /// <example>agent</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "agent";

        /// <summary>
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </summary>
        /// <example>customer_support</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_key")]
        public string? AgentKey { get; set; }

        /// <summary>
        /// Whether the judge sees the agent's thinking. Treated as false when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include_thinking")]
        public bool? IncludeThinking { get; set; }

        /// <summary>
        /// The criteria the judge answers, returned in the order saved. At least 1 and at most 25. The questions, guidance, label names, label definitions and anchors of one evaluator together may not exceed 65,536 characters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vectara.AgentCriterion> Criteria { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentEvaluatorVariant2" /> class.
        /// </summary>
        /// <param name="type">
        /// Selects the judge-agent variant of the evaluator union. Always `agent`.<br/>
        /// Default Value: agent<br/>
        /// Example: agent
        /// </param>
        /// <param name="criteria">
        /// The criteria the judge answers, returned in the order saved. At least 1 and at most 25. The questions, guidance, label names, label definitions and anchors of one evaluator together may not exceed 65,536 characters.
        /// </param>
        /// <param name="agentKey">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
        /// <param name="includeThinking">
        /// Whether the judge sees the agent's thinking. Treated as false when omitted.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentEvaluatorVariant2(
            string type,
            global::System.Collections.Generic.IList<global::Vectara.AgentCriterion> criteria,
            string? agentKey,
            bool? includeThinking)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.AgentKey = agentKey;
            this.IncludeThinking = includeThinking;
            this.Criteria = criteria ?? throw new global::System.ArgumentNullException(nameof(criteria));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentEvaluatorVariant2" /> class.
        /// </summary>
        public AgentEvaluatorVariant2()
        {
        }

    }
}