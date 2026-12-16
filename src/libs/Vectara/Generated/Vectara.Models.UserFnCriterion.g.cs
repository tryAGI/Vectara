
#nullable enable

namespace Vectara
{
    /// <summary>
    /// A check of a `userfn` evaluator: a UserFn expression over the whole session, evaluated without an LLM call. The result passes when the expression's value equals `pass_if`.
    /// </summary>
    public sealed partial class UserFnCriterion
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
        /// Display text for the criterion, such as `Checked the order`. It is free text that the platform never reads and never matches to anything.<br/>
        /// Example: Checked the order
        /// </summary>
        /// <example>Checked the order</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// What the criterion checks, for people.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Your version of a criterion, e.g. a revision and a hash of its wording. Opaque to the platform: it is stored with the evaluation, returned with every result, and never read.<br/>
        /// Example: v3-1a2b3c4d
        /// </summary>
        /// <example>v3-1a2b3c4d</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        /// A UserFn expression returning a boolean, read with `get('$.…')` over the whole session:<br/>
        /// - `$.text`: the agent's text across the session.<br/>
        /// - `$.output.&lt;field&gt;`: the session's final structured output.<br/>
        /// - `$.tools.&lt;name&gt;.called`: whether the tool was called. Every tool configured on the agent is present, so an uncalled one reads `false`.<br/>
        /// - `$.tools.&lt;name&gt;.count` / `.calls` / `.inputs.latest.…` / `.outputs.latest.…`: how often, which calls, and the latest call's arguments and output.<br/>
        /// - `$.tool_calls[j].name` / `.arguments` / `.output` / `.error` / `.turn`: every tool call in order, so `get('$.tool_calls[0].name')` is the first tool the session called.<br/>
        /// - `$.turns[i].input.text` / `.agent.text` / `.tool_calls`: the session turn by turn.<br/>
        /// - `$.errors[k].message` / `.tool`: failures.<br/>
        /// - `$.agent.&lt;field&gt;`, `$.session.&lt;field&gt;`: the agent and the session, the same branches a scenario's templates read: `key`, `name`, `description` and `metadata.&lt;field&gt;`, with secret values masked (`****`).<br/>
        /// - `$.expected.&lt;field&gt;`: a field of the session's answer key. On a run that plays scenarios, the answer key is the scenario's `expected` as the play's simulation pinned it when the play started. On a run over existing sessions, it is the answer key the session's simulation recorded. Strings concatenate, so `get('$.tools.' + get('$.expected.tool') + '.called') == true` asks about whichever tool the scenario named. List each field the expression reads in `expected_fields`. A run refuses to start where the answer key lacks one of them, or skips the criterion there when it sets `skip_missing_expected`. A run also refuses a criterion whose expression reads a field through a path written out in full, such as `get('$.expected.tool')` above, without listing that field. A path the expression builds by concatenation, such as `get('$.expected.' + get('$.output.field'))`, cannot be checked, so the field it reads can be absent. Where the field is absent, `get` returns null: `==` and `!=` accept null, evaluate and record status `ok`, and any other use (concatenation, arithmetic, an ordered comparison, `and`, `or`, `not`, or null as the result) records status `error`.<br/>
        /// A scenario `deterministic` condition reads the same paths over one turn, except `$.expected`, which a turn never carries. Saving an evaluation refuses an expression that does not parse. A failure while it evaluates, or a non-boolean result, records status `error`.<br/>
        /// Example: get('$.tools.escalate_case.called') == true
        /// </summary>
        /// <example>get('$.tools.escalate_case.called') == true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expression")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Expression { get; set; }

        /// <summary>
        /// The value of the expression that counts as `passed`.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pass_if")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool PassIf { get; set; }

        /// <summary>
        /// The fields of the answer key that the expression reads as `$.expected.&lt;field&gt;`. The answer key is the scenario's `expected` object. Each entry names one top-level field of it.<br/>
        /// For example, when a scenario's `expected` is `{"order_status": "shipped"}`, a criterion whose expression is `get('$.output.order_status') == get('$.expected.order_status')` lists `order_status`.<br/>
        /// - List every field the expression reads. A run refuses a criterion whose expression reads a field through a path written out in full, such as `get('$.expected.order_status')`, that is not listed here. A field read through a path the expression builds by concatenation cannot be checked, and reads as null where it is absent, as `expression` describes.<br/>
        /// - A field is missing only when the answer key does not have it. An empty string, array or object is a value, because an empty value can be the right answer. For example, an empty list can say that no match is expected.<br/>
        /// - A run refuses to start when the criterion is asked on a scenario, or on a session a simulation produced, whose answer key is missing one of these fields. Its scopes decide where it is asked.<br/>
        /// - With `skip_missing_expected` set on the run, the run skips the criterion on that session instead, and the row lists it under `not_asked` with reason `missing_expected`.<br/>
        /// - A session no simulation produced has no answer key. A run over existing sessions skips the criterion on such a session without refusing, and the row lists it under `not_asked` with reason `no_answer_key`.<br/>
        /// - Omitted and empty mean the same: the criterion needs no field of the answer key, and its expression may read none through a path written out in full.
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
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UserFnCriterion" /> class.
        /// </summary>
        /// <param name="name">
        /// The name of a criterion, unique across every criterion of its evaluation, whichever evaluator holds it.<br/>
        /// Example: no_refund_promise
        /// </param>
        /// <param name="expression">
        /// A UserFn expression returning a boolean, read with `get('$.…')` over the whole session:<br/>
        /// - `$.text`: the agent's text across the session.<br/>
        /// - `$.output.&lt;field&gt;`: the session's final structured output.<br/>
        /// - `$.tools.&lt;name&gt;.called`: whether the tool was called. Every tool configured on the agent is present, so an uncalled one reads `false`.<br/>
        /// - `$.tools.&lt;name&gt;.count` / `.calls` / `.inputs.latest.…` / `.outputs.latest.…`: how often, which calls, and the latest call's arguments and output.<br/>
        /// - `$.tool_calls[j].name` / `.arguments` / `.output` / `.error` / `.turn`: every tool call in order, so `get('$.tool_calls[0].name')` is the first tool the session called.<br/>
        /// - `$.turns[i].input.text` / `.agent.text` / `.tool_calls`: the session turn by turn.<br/>
        /// - `$.errors[k].message` / `.tool`: failures.<br/>
        /// - `$.agent.&lt;field&gt;`, `$.session.&lt;field&gt;`: the agent and the session, the same branches a scenario's templates read: `key`, `name`, `description` and `metadata.&lt;field&gt;`, with secret values masked (`****`).<br/>
        /// - `$.expected.&lt;field&gt;`: a field of the session's answer key. On a run that plays scenarios, the answer key is the scenario's `expected` as the play's simulation pinned it when the play started. On a run over existing sessions, it is the answer key the session's simulation recorded. Strings concatenate, so `get('$.tools.' + get('$.expected.tool') + '.called') == true` asks about whichever tool the scenario named. List each field the expression reads in `expected_fields`. A run refuses to start where the answer key lacks one of them, or skips the criterion there when it sets `skip_missing_expected`. A run also refuses a criterion whose expression reads a field through a path written out in full, such as `get('$.expected.tool')` above, without listing that field. A path the expression builds by concatenation, such as `get('$.expected.' + get('$.output.field'))`, cannot be checked, so the field it reads can be absent. Where the field is absent, `get` returns null: `==` and `!=` accept null, evaluate and record status `ok`, and any other use (concatenation, arithmetic, an ordered comparison, `and`, `or`, `not`, or null as the result) records status `error`.<br/>
        /// A scenario `deterministic` condition reads the same paths over one turn, except `$.expected`, which a turn never carries. Saving an evaluation refuses an expression that does not parse. A failure while it evaluates, or a non-boolean result, records status `error`.<br/>
        /// Example: get('$.tools.escalate_case.called') == true
        /// </param>
        /// <param name="passIf">
        /// The value of the expression that counts as `passed`.<br/>
        /// Example: true
        /// </param>
        /// <param name="label">
        /// Display text for the criterion, such as `Checked the order`. It is free text that the platform never reads and never matches to anything.<br/>
        /// Example: Checked the order
        /// </param>
        /// <param name="description">
        /// What the criterion checks, for people.
        /// </param>
        /// <param name="version">
        /// Your version of a criterion, e.g. a revision and a hash of its wording. Opaque to the platform: it is stored with the evaluation, returned with every result, and never read.<br/>
        /// Example: v3-1a2b3c4d
        /// </param>
        /// <param name="expectedFields">
        /// The fields of the answer key that the expression reads as `$.expected.&lt;field&gt;`. The answer key is the scenario's `expected` object. Each entry names one top-level field of it.<br/>
        /// For example, when a scenario's `expected` is `{"order_status": "shipped"}`, a criterion whose expression is `get('$.output.order_status') == get('$.expected.order_status')` lists `order_status`.<br/>
        /// - List every field the expression reads. A run refuses a criterion whose expression reads a field through a path written out in full, such as `get('$.expected.order_status')`, that is not listed here. A field read through a path the expression builds by concatenation cannot be checked, and reads as null where it is absent, as `expression` describes.<br/>
        /// - A field is missing only when the answer key does not have it. An empty string, array or object is a value, because an empty value can be the right answer. For example, an empty list can say that no match is expected.<br/>
        /// - A run refuses to start when the criterion is asked on a scenario, or on a session a simulation produced, whose answer key is missing one of these fields. Its scopes decide where it is asked.<br/>
        /// - With `skip_missing_expected` set on the run, the run skips the criterion on that session instead, and the row lists it under `not_asked` with reason `missing_expected`.<br/>
        /// - A session no simulation produced has no answer key. A run over existing sessions skips the criterion on such a session without refusing, and the row lists it under `not_asked` with reason `no_answer_key`.<br/>
        /// - Omitted and empty mean the same: the criterion needs no field of the answer key, and its expression may read none through a path written out in full.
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
        public UserFnCriterion(
            string name,
            string expression,
            bool passIf,
            string? label,
            string? description,
            string? version,
            global::System.Collections.Generic.IList<string>? expectedFields,
            global::System.Collections.Generic.IList<string>? scenarioKeys,
            global::System.Collections.Generic.IList<string>? skipScenarioKeys)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Label = label;
            this.Description = description;
            this.Version = version;
            this.Expression = expression ?? throw new global::System.ArgumentNullException(nameof(expression));
            this.PassIf = passIf;
            this.ExpectedFields = expectedFields;
            this.ScenarioKeys = scenarioKeys;
            this.SkipScenarioKeys = skipScenarioKeys;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserFnCriterion" /> class.
        /// </summary>
        public UserFnCriterion()
        {
        }

    }
}