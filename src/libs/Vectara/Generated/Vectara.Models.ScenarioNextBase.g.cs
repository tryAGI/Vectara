
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Common fields shared by every routing rule regardless of type.
    /// </summary>
    public sealed partial class ScenarioNextBase
    {
        /// <summary>
        /// A condition on a routing rule. The scenario evaluates a `deterministic` condition against<br/>
        /// the target's just-completed turn without an LLM call. The simulator agent decides a<br/>
        /// `semantic` condition over the session so far.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("condition")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.ScenarioConditionJsonConverter))]
        public global::Vectara.ScenarioCondition? Condition { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioNextBase" /> class.
        /// </summary>
        /// <param name="condition">
        /// A condition on a routing rule. The scenario evaluates a `deterministic` condition against<br/>
        /// the target's just-completed turn without an LLM call. The simulator agent decides a<br/>
        /// `semantic` condition over the session so far.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ScenarioNextBase(
            global::Vectara.ScenarioCondition? condition)
        {
            this.Condition = condition;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioNextBase" /> class.
        /// </summary>
        public ScenarioNextBase()
        {
        }

    }
}