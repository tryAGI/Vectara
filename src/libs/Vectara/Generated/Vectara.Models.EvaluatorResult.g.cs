
#nullable enable

namespace Vectara
{
    /// <summary>
    /// One evaluator's results on one session. For an agent evaluator, every criterion asked there was answered in one judge session.
    /// </summary>
    public sealed partial class EvaluatorResult
    {
        /// <summary>
        /// For an agent evaluator, a hash of what its judge session on this session saw: the criteria asked there in order, each with its name, question, guidance and answer shape, the `expected_fields` they list, the evaluator's `include_thinking`, and the evaluation's references. It is computed when the session is judged, from the criteria asked there.<br/>
        /// - It covers the whole set of questions asked together, because the other questions in a judge session can change how the judge answers one of them. Two sessions on which different criteria of the evaluator are asked get different fingerprints.<br/>
        /// - It leaves out what the judge never sees: the scopes, the labels and descriptions, and each criterion's pass rule and `version`. It covers the field names of `expected_fields`, not their values; `scenario_revision` covers those.<br/>
        /// - Two results of an agent criterion, from one run or from two, are comparable when this fingerprint is equal, the judge's `start_fingerprint` in the run's `agents.judges` is equal, and the rows' `scenario_revision` is equal. A result on a row with no `scenario_revision` is comparable only with results on the same session, with both fingerprints equal.<br/>
        /// - Absent for a `userfn` evaluator, whose criteria each carry their own.<br/>
        /// - Fingerprints are opaque strings. Compare them only for equality.<br/>
        /// Example: 6a1f3c8e0b2d4957
        /// </summary>
        /// <example>6a1f3c8e0b2d4957</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("fingerprint")]
        public string? Fingerprint { get; set; }

        /// <summary>
        /// A unique key that identifies an agent session.<br/>
        /// Example: customer_support_chat
        /// </summary>
        /// <example>customer_support_chat</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("judge_session_key")]
        public string? JudgeSessionKey { get; set; }

        /// <summary>
        /// The result of each criterion asked on the session, keyed by criterion name. A criterion not asked there is absent; `not_asked` lists the ones skipped for their answer key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Vectara.CriterionResult> Criteria { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluatorResult" /> class.
        /// </summary>
        /// <param name="criteria">
        /// The result of each criterion asked on the session, keyed by criterion name. A criterion not asked there is absent; `not_asked` lists the ones skipped for their answer key.
        /// </param>
        /// <param name="fingerprint">
        /// For an agent evaluator, a hash of what its judge session on this session saw: the criteria asked there in order, each with its name, question, guidance and answer shape, the `expected_fields` they list, the evaluator's `include_thinking`, and the evaluation's references. It is computed when the session is judged, from the criteria asked there.<br/>
        /// - It covers the whole set of questions asked together, because the other questions in a judge session can change how the judge answers one of them. Two sessions on which different criteria of the evaluator are asked get different fingerprints.<br/>
        /// - It leaves out what the judge never sees: the scopes, the labels and descriptions, and each criterion's pass rule and `version`. It covers the field names of `expected_fields`, not their values; `scenario_revision` covers those.<br/>
        /// - Two results of an agent criterion, from one run or from two, are comparable when this fingerprint is equal, the judge's `start_fingerprint` in the run's `agents.judges` is equal, and the rows' `scenario_revision` is equal. A result on a row with no `scenario_revision` is comparable only with results on the same session, with both fingerprints equal.<br/>
        /// - Absent for a `userfn` evaluator, whose criteria each carry their own.<br/>
        /// - Fingerprints are opaque strings. Compare them only for equality.<br/>
        /// Example: 6a1f3c8e0b2d4957
        /// </param>
        /// <param name="judgeSessionKey">
        /// A unique key that identifies an agent session.<br/>
        /// Example: customer_support_chat
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluatorResult(
            global::System.Collections.Generic.Dictionary<string, global::Vectara.CriterionResult> criteria,
            string? fingerprint,
            string? judgeSessionKey)
        {
            this.Fingerprint = fingerprint;
            this.JudgeSessionKey = judgeSessionKey;
            this.Criteria = criteria ?? throw new global::System.ArgumentNullException(nameof(criteria));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluatorResult" /> class.
        /// </summary>
        public EvaluatorResult()
        {
        }

    }
}