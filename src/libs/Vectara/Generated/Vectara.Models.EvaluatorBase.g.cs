
#nullable enable

namespace Vectara
{
    /// <summary>
    /// The fields common to every evaluator. The kind adds its criteria and how they are answered.
    /// </summary>
    public sealed partial class EvaluatorBase
    {
        /// <summary>
        /// The name of an evaluator, unique among the evaluators of its evaluation.<br/>
        /// Example: retrieval_grader
        /// </summary>
        /// <example>retrieval_grader</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Display text for the evaluator, such as `Retrieval`. It is free text that the platform never reads and never matches to anything.<br/>
        /// Example: Retrieval
        /// </summary>
        /// <example>Retrieval</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// What the evaluator checks, for people. It is never sent to a judge.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The scenarios the evaluator is asked on, for checks that only make sense in some of them. For example, an evaluator that checks the order status the agent gave, with `scenario_keys` set to `order_shipped` and `order_delayed`, is asked on the plays of those two scenarios only.<br/>
        /// - Omitted or null asks it on every session the run grades.<br/>
        /// - An empty list asks it on none, and the run's `plan` shows it asked nowhere.<br/>
        /// - Each key appears once. At most 2,000 keys.<br/>
        /// - A criterion narrows this with its own `scenario_keys`, or leaves scenarios out with `skip_scenario_keys`.<br/>
        /// - On a run over existing sessions, a session's scenario is the one its simulation ran. A session no simulation produced has none, so an evaluator with `scenario_keys` is not asked on it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scenario_keys")]
        public global::System.Collections.Generic.IList<string>? ScenarioKeys { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluatorBase" /> class.
        /// </summary>
        /// <param name="name">
        /// The name of an evaluator, unique among the evaluators of its evaluation.<br/>
        /// Example: retrieval_grader
        /// </param>
        /// <param name="label">
        /// Display text for the evaluator, such as `Retrieval`. It is free text that the platform never reads and never matches to anything.<br/>
        /// Example: Retrieval
        /// </param>
        /// <param name="description">
        /// What the evaluator checks, for people. It is never sent to a judge.
        /// </param>
        /// <param name="scenarioKeys">
        /// The scenarios the evaluator is asked on, for checks that only make sense in some of them. For example, an evaluator that checks the order status the agent gave, with `scenario_keys` set to `order_shipped` and `order_delayed`, is asked on the plays of those two scenarios only.<br/>
        /// - Omitted or null asks it on every session the run grades.<br/>
        /// - An empty list asks it on none, and the run's `plan` shows it asked nowhere.<br/>
        /// - Each key appears once. At most 2,000 keys.<br/>
        /// - A criterion narrows this with its own `scenario_keys`, or leaves scenarios out with `skip_scenario_keys`.<br/>
        /// - On a run over existing sessions, a session's scenario is the one its simulation ran. A session no simulation produced has none, so an evaluator with `scenario_keys` is not asked on it.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluatorBase(
            string name,
            string? label,
            string? description,
            global::System.Collections.Generic.IList<string>? scenarioKeys)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Label = label;
            this.Description = description;
            this.ScenarioKeys = scenarioKeys;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluatorBase" /> class.
        /// </summary>
        public EvaluatorBase()
        {
        }

    }
}