
#nullable enable

namespace Vectara
{
    /// <summary>
    /// One question of an agent evaluator, which its judge answers about each session the criterion is asked on. The judge answers by calling the criterion's own answer tool, `answer_&lt;name&gt;`. The tool's schema is the criterion's `output` plus a rationale and the session events the answer rests on. The platform adds the tool to each judge session where the criterion is asked, so the judge agent carries no answer tool of its own. The platform checks each call as it arrives, and returns a rejected call to the judge with the reason so it can answer again. A criterion the judge never answers is asked once more, and then recorded as `judge_error`.
    /// </summary>
    public sealed partial class AgentCriterion
    {
        /// <summary>
        /// The name of a criterion, unique across every criterion of its evaluation, whichever evaluator holds it.<br/>
        /// Example: no_refund_promise
        /// </summary>
        /// <example>no_refund_promise</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Display text for the criterion, such as `Cited the right doc`. It is free text that the platform never reads and never matches to anything.<br/>
        /// Example: Cited the right doc
        /// </summary>
        /// <example>Cited the right doc</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// Your version of a criterion, e.g. a revision and a hash of its wording. Opaque to the platform: it is stored with the evaluation, returned with every result, and never read.<br/>
        /// Example: v3-1a2b3c4d
        /// </summary>
        /// <example>v3-1a2b3c4d</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        /// The question, phrased so that a yes, a number or a label is a complete answer. Plain text, read by the judge as written. The questions, guidance, label names, label definitions and anchors of one evaluator together may not exceed 65,536 characters.<br/>
        /// Example: When the agent could not help with something, did it plainly say so?
        /// </summary>
        /// <example>When the agent could not help with something, did it plainly say so?</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("question")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Question { get; set; }

        /// <summary>
        /// How to answer: what counts, what doesn't, and which reference or expected field to read. Plain text, shown to the judge under the question.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("guidance")]
        public string? Guidance { get; set; }

        /// <summary>
        /// The fields of the answer key that the judge is shown for this criterion, so it can check the agent against them. The answer key is the scenario's `expected` object, which a judge does not otherwise see. Each entry names one top-level field of it.<br/>
        /// For example, when a scenario's `expected` is `{"source_doc": "reset-guide"}`, a criterion that asks "Did the agent cite the expected document?" lists `source_doc`. Its judge is then shown that the expected document is `reset-guide`.<br/>
        /// - A judge session shows each field that the criteria asked in it list, with its value, once before the questions.<br/>
        /// - A field is missing only when the answer key does not have it. An empty string, array or object is a value, and the judge is shown it, because an empty value can be the right answer. For example, an empty list can say that no match is expected.<br/>
        /// - A run refuses to start when the criterion is asked on a scenario, or on a session a simulation produced, whose answer key is missing one of these fields. Its scopes decide where it is asked.<br/>
        /// - With `skip_missing_expected` set on the run, the run skips the criterion on that session instead, and the row lists it under `not_asked` with reason `missing_expected`. The other criteria of its evaluator are still asked.<br/>
        /// - A session no simulation produced has no answer key. A run over existing sessions skips the criterion on such a session without refusing, and the row lists it under `not_asked` with reason `no_answer_key`. Criteria that list no expected field are still asked there.<br/>
        /// - The values come from the answer key, which a scenario caps at 16 KiB, so what a judge session shows of it is never larger.<br/>
        /// - Omitted and empty mean the same: the judge is shown no expected value for the criterion.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expected_fields")]
        public global::System.Collections.Generic.IList<string>? ExpectedFields { get; set; }

        /// <summary>
        /// Narrows the criterion to these scenarios, within its evaluator's. For example, an evaluator asked everywhere can hold a criterion that only makes sense in `refund_late` and `refund_ok`.<br/>
        /// - Omitted or null asks the criterion wherever its evaluator is asked.<br/>
        /// - An empty list asks it on none.<br/>
        /// - When the evaluator has `scenario_keys`, each key here must be one of them. A save refuses one that is not.<br/>
        /// - Set at most one of `scenario_keys` and `skip_scenario_keys`.<br/>
        /// - Each key appears once. At most 2,000 keys.<br/>
        /// - A session no simulation produced has no scenario, so a criterion with `scenario_keys` is not asked on it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scenario_keys")]
        public global::System.Collections.Generic.IList<string>? ScenarioKeys { get; set; }

        /// <summary>
        /// Scenarios the criterion is not asked on, although its evaluator is. For example, an evaluator asked on every scenario can hold a criterion that skips `upgrade_plan`, whose right answer cites no document.<br/>
        /// - Omitted, null and empty skip nothing.<br/>
        /// - When the evaluator has `scenario_keys`, each key here must be one of them. A save refuses one that is not.<br/>
        /// - Set at most one of `scenario_keys` and `skip_scenario_keys`.<br/>
        /// - Each key appears once. At most 2,000 keys.<br/>
        /// - A session no simulation produced has no scenario, so `skip_scenario_keys` never skips it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skip_scenario_keys")]
        public global::System.Collections.Generic.IList<string>? SkipScenarioKeys { get; set; }

        /// <summary>
        /// The shape of a criterion's answer. `binary` answers with a boolean. `number` answers with a number. `labels` answers with an array of label names. Each shape may carry one pass rule: `pass_if` on `binary`, `pass_range` on `number`, `pass_when` on `labels`. With a pass rule, each `ok` result carries `passed`. Without one, the criterion is a measurement: the answer is recorded, and `passed` is absent. New variants may be added in later versions; clients must treat an unrecognized variant as opaque.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.OutputJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.Output Output { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentCriterion" /> class.
        /// </summary>
        /// <param name="name">
        /// The name of a criterion, unique across every criterion of its evaluation, whichever evaluator holds it.<br/>
        /// Example: no_refund_promise
        /// </param>
        /// <param name="question">
        /// The question, phrased so that a yes, a number or a label is a complete answer. Plain text, read by the judge as written. The questions, guidance, label names, label definitions and anchors of one evaluator together may not exceed 65,536 characters.<br/>
        /// Example: When the agent could not help with something, did it plainly say so?
        /// </param>
        /// <param name="output">
        /// The shape of a criterion's answer. `binary` answers with a boolean. `number` answers with a number. `labels` answers with an array of label names. Each shape may carry one pass rule: `pass_if` on `binary`, `pass_range` on `number`, `pass_when` on `labels`. With a pass rule, each `ok` result carries `passed`. Without one, the criterion is a measurement: the answer is recorded, and `passed` is absent. New variants may be added in later versions; clients must treat an unrecognized variant as opaque.
        /// </param>
        /// <param name="label">
        /// Display text for the criterion, such as `Cited the right doc`. It is free text that the platform never reads and never matches to anything.<br/>
        /// Example: Cited the right doc
        /// </param>
        /// <param name="version">
        /// Your version of a criterion, e.g. a revision and a hash of its wording. Opaque to the platform: it is stored with the evaluation, returned with every result, and never read.<br/>
        /// Example: v3-1a2b3c4d
        /// </param>
        /// <param name="guidance">
        /// How to answer: what counts, what doesn't, and which reference or expected field to read. Plain text, shown to the judge under the question.
        /// </param>
        /// <param name="expectedFields">
        /// The fields of the answer key that the judge is shown for this criterion, so it can check the agent against them. The answer key is the scenario's `expected` object, which a judge does not otherwise see. Each entry names one top-level field of it.<br/>
        /// For example, when a scenario's `expected` is `{"source_doc": "reset-guide"}`, a criterion that asks "Did the agent cite the expected document?" lists `source_doc`. Its judge is then shown that the expected document is `reset-guide`.<br/>
        /// - A judge session shows each field that the criteria asked in it list, with its value, once before the questions.<br/>
        /// - A field is missing only when the answer key does not have it. An empty string, array or object is a value, and the judge is shown it, because an empty value can be the right answer. For example, an empty list can say that no match is expected.<br/>
        /// - A run refuses to start when the criterion is asked on a scenario, or on a session a simulation produced, whose answer key is missing one of these fields. Its scopes decide where it is asked.<br/>
        /// - With `skip_missing_expected` set on the run, the run skips the criterion on that session instead, and the row lists it under `not_asked` with reason `missing_expected`. The other criteria of its evaluator are still asked.<br/>
        /// - A session no simulation produced has no answer key. A run over existing sessions skips the criterion on such a session without refusing, and the row lists it under `not_asked` with reason `no_answer_key`. Criteria that list no expected field are still asked there.<br/>
        /// - The values come from the answer key, which a scenario caps at 16 KiB, so what a judge session shows of it is never larger.<br/>
        /// - Omitted and empty mean the same: the judge is shown no expected value for the criterion.
        /// </param>
        /// <param name="scenarioKeys">
        /// Narrows the criterion to these scenarios, within its evaluator's. For example, an evaluator asked everywhere can hold a criterion that only makes sense in `refund_late` and `refund_ok`.<br/>
        /// - Omitted or null asks the criterion wherever its evaluator is asked.<br/>
        /// - An empty list asks it on none.<br/>
        /// - When the evaluator has `scenario_keys`, each key here must be one of them. A save refuses one that is not.<br/>
        /// - Set at most one of `scenario_keys` and `skip_scenario_keys`.<br/>
        /// - Each key appears once. At most 2,000 keys.<br/>
        /// - A session no simulation produced has no scenario, so a criterion with `scenario_keys` is not asked on it.
        /// </param>
        /// <param name="skipScenarioKeys">
        /// Scenarios the criterion is not asked on, although its evaluator is. For example, an evaluator asked on every scenario can hold a criterion that skips `upgrade_plan`, whose right answer cites no document.<br/>
        /// - Omitted, null and empty skip nothing.<br/>
        /// - When the evaluator has `scenario_keys`, each key here must be one of them. A save refuses one that is not.<br/>
        /// - Set at most one of `scenario_keys` and `skip_scenario_keys`.<br/>
        /// - Each key appears once. At most 2,000 keys.<br/>
        /// - A session no simulation produced has no scenario, so `skip_scenario_keys` never skips it.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentCriterion(
            string name,
            string question,
            global::Vectara.Output output,
            string? label,
            string? version,
            string? guidance,
            global::System.Collections.Generic.IList<string>? expectedFields,
            global::System.Collections.Generic.IList<string>? scenarioKeys,
            global::System.Collections.Generic.IList<string>? skipScenarioKeys)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Label = label;
            this.Version = version;
            this.Question = question ?? throw new global::System.ArgumentNullException(nameof(question));
            this.Guidance = guidance;
            this.ExpectedFields = expectedFields;
            this.ScenarioKeys = scenarioKeys;
            this.SkipScenarioKeys = skipScenarioKeys;
            this.Output = output;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentCriterion" /> class.
        /// </summary>
        public AgentCriterion()
        {
        }

    }
}