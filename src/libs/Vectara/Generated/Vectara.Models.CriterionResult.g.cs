
#nullable enable

namespace Vectara
{
    /// <summary>
    /// One criterion's result on one session.
    /// </summary>
    public sealed partial class CriterionResult
    {
        /// <summary>
        /// The outcome of one criterion on one session.<br/>
        /// - `ok`: answered. `value` holds the answer.<br/>
        /// - `unknown`: the judge answered that the session does not tell.<br/>
        /// - `judge_error`: the judge gave no valid answer, even after one follow-up, or its session failed. This is not a failure of the agent under test.<br/>
        /// - `error`: a `userfn` criterion's expression could not evaluate. `detail` says why.<br/>
        /// An `agent` criterion's result is `ok`, `unknown` or `judge_error`; a `userfn` criterion's is `ok` or `error`. Only `ok` carries a value. New values may be added in later versions; clients must treat an unrecognized value as opaque, and never as an answer.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.CriterionResultStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.CriterionResultStatus Status { get; set; }

        /// <summary>
        /// The answer, present only when `status` is `ok`. For an `agent` criterion, typed by its `output`: a boolean for `binary`, a number for `number`, and an array of label names for `labels`, also when one label is selected. For a `userfn` criterion, the expression's boolean value.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        public object? Value { get; set; }

        /// <summary>
        /// Whether the answer meets the criterion's pass rule: `pass_if` for `binary` and for a `userfn` criterion, `pass_range` for `number`, `pass_when` for `labels`. Present only when `status` is `ok` and the criterion has a pass rule.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("passed")]
        public bool? Passed { get; set; }

        /// <summary>
        /// The judge's reasoning, for an `agent` criterion. Left out when the request sets `exclude_details`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rationale")]
        public string? Rationale { get; set; }

        /// <summary>
        /// For an `agent` criterion, the session events the answer rests on, each with the span it quoted where one was given. Empty when the judge cited none. Left out when the request sets `exclude_details`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evidence")]
        public global::System.Collections.Generic.IList<global::Vectara.Evidence>? Evidence { get; set; }

        /// <summary>
        /// Why a `userfn` criterion's expression could not evaluate, present only when `status` is `error`. Left out when the request sets `exclude_details`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detail")]
        public string? Detail { get; set; }

        /// <summary>
        /// For a `userfn` criterion, a hash of its `expression` and its `expected_fields`. Two of its results, from one run or from two, are comparable when this fingerprint and the rows' `scenario_revision` are equal. Absent for an `agent` criterion, whose evaluator result carries the fingerprint of the judge session. An opaque string; compare it only for equality.<br/>
        /// Example: 0d7b2e9f4a1c3865
        /// </summary>
        /// <example>0d7b2e9f4a1c3865</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("fingerprint")]
        public string? Fingerprint { get; set; }

        /// <summary>
        /// Your version of a criterion, e.g. a revision and a hash of its wording. Opaque to the platform: it is stored with the evaluation, returned with every result, and never read.<br/>
        /// Example: v3-1a2b3c4d
        /// </summary>
        /// <example>v3-1a2b3c4d</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CriterionResult" /> class.
        /// </summary>
        /// <param name="status">
        /// The outcome of one criterion on one session.<br/>
        /// - `ok`: answered. `value` holds the answer.<br/>
        /// - `unknown`: the judge answered that the session does not tell.<br/>
        /// - `judge_error`: the judge gave no valid answer, even after one follow-up, or its session failed. This is not a failure of the agent under test.<br/>
        /// - `error`: a `userfn` criterion's expression could not evaluate. `detail` says why.<br/>
        /// An `agent` criterion's result is `ok`, `unknown` or `judge_error`; a `userfn` criterion's is `ok` or `error`. Only `ok` carries a value. New values may be added in later versions; clients must treat an unrecognized value as opaque, and never as an answer.
        /// </param>
        /// <param name="value">
        /// The answer, present only when `status` is `ok`. For an `agent` criterion, typed by its `output`: a boolean for `binary`, a number for `number`, and an array of label names for `labels`, also when one label is selected. For a `userfn` criterion, the expression's boolean value.
        /// </param>
        /// <param name="passed">
        /// Whether the answer meets the criterion's pass rule: `pass_if` for `binary` and for a `userfn` criterion, `pass_range` for `number`, `pass_when` for `labels`. Present only when `status` is `ok` and the criterion has a pass rule.
        /// </param>
        /// <param name="rationale">
        /// The judge's reasoning, for an `agent` criterion. Left out when the request sets `exclude_details`.
        /// </param>
        /// <param name="evidence">
        /// For an `agent` criterion, the session events the answer rests on, each with the span it quoted where one was given. Empty when the judge cited none. Left out when the request sets `exclude_details`.
        /// </param>
        /// <param name="detail">
        /// Why a `userfn` criterion's expression could not evaluate, present only when `status` is `error`. Left out when the request sets `exclude_details`.
        /// </param>
        /// <param name="fingerprint">
        /// For a `userfn` criterion, a hash of its `expression` and its `expected_fields`. Two of its results, from one run or from two, are comparable when this fingerprint and the rows' `scenario_revision` are equal. Absent for an `agent` criterion, whose evaluator result carries the fingerprint of the judge session. An opaque string; compare it only for equality.<br/>
        /// Example: 0d7b2e9f4a1c3865
        /// </param>
        /// <param name="version">
        /// Your version of a criterion, e.g. a revision and a hash of its wording. Opaque to the platform: it is stored with the evaluation, returned with every result, and never read.<br/>
        /// Example: v3-1a2b3c4d
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CriterionResult(
            global::Vectara.CriterionResultStatus status,
            object? value,
            bool? passed,
            string? rationale,
            global::System.Collections.Generic.IList<global::Vectara.Evidence>? evidence,
            string? detail,
            string? fingerprint,
            string? version)
        {
            this.Status = status;
            this.Value = value;
            this.Passed = passed;
            this.Rationale = rationale;
            this.Evidence = evidence;
            this.Detail = detail;
            this.Fingerprint = fingerprint;
            this.Version = version;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CriterionResult" /> class.
        /// </summary>
        public CriterionResult()
        {
        }

    }
}