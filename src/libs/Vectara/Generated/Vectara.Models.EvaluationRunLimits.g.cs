
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Limits on one run. A limit left out takes the platform's default, and the run records the value it used. A run plays or judges at most 10,000 sessions. A run that plans more than 1,000 sessions must have all three limits set, by the evaluation or by the run.
    /// </summary>
    public sealed partial class EvaluationRunLimits
    {
        /// <summary>
        /// The most sessions the run plays or judges at the same time. A session here is one result row: a row's judge sessions run one after another and are not counted apart from it. The platform default is 4, and the highest accepted value is 16. An account plays or judges at most 32 sessions at once across all its runs, so a run can get fewer.<br/>
        /// Example: 4
        /// </summary>
        /// <example>4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_concurrency")]
        public int? MaxConcurrency { get; set; }

        /// <summary>
        /// How long the run may take from when its first session starts, its `started_at`. A run waiting for the account's capacity has not started, and its time does not count. A run that reaches it stops as `partial` with end reason `deadline`. The platform default is 7,200 seconds (two hours), and the highest accepted value is 86,400 seconds (one day).<br/>
        /// Example: 7200
        /// </summary>
        /// <example>7200</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_duration_seconds")]
        public int? MaxDurationSeconds { get; set; }

        /// <summary>
        /// The input tokens the run may use, counting its plays and its judging. A run that reaches it stops as `partial` with end reason `token_limit`. The run reads its usage about every 30 seconds, as `usage.input_tokens` describes, so it can pass the limit by what its sessions spend between two reads. While its usage cannot be read, the limit is not checked, and `max_duration_seconds` still applies. The platform default is 50,000,000. No maximum applies beyond the account's token quota; end reason `quota` describes how a run handles a refusal from that quota.<br/>
        /// Example: 50000000
        /// </summary>
        /// <example>50000000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_input_tokens")]
        public long? MaxInputTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunLimits" /> class.
        /// </summary>
        /// <param name="maxConcurrency">
        /// The most sessions the run plays or judges at the same time. A session here is one result row: a row's judge sessions run one after another and are not counted apart from it. The platform default is 4, and the highest accepted value is 16. An account plays or judges at most 32 sessions at once across all its runs, so a run can get fewer.<br/>
        /// Example: 4
        /// </param>
        /// <param name="maxDurationSeconds">
        /// How long the run may take from when its first session starts, its `started_at`. A run waiting for the account's capacity has not started, and its time does not count. A run that reaches it stops as `partial` with end reason `deadline`. The platform default is 7,200 seconds (two hours), and the highest accepted value is 86,400 seconds (one day).<br/>
        /// Example: 7200
        /// </param>
        /// <param name="maxInputTokens">
        /// The input tokens the run may use, counting its plays and its judging. A run that reaches it stops as `partial` with end reason `token_limit`. The run reads its usage about every 30 seconds, as `usage.input_tokens` describes, so it can pass the limit by what its sessions spend between two reads. While its usage cannot be read, the limit is not checked, and `max_duration_seconds` still applies. The platform default is 50,000,000. No maximum applies beyond the account's token quota; end reason `quota` describes how a run handles a refusal from that quota.<br/>
        /// Example: 50000000
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationRunLimits(
            int? maxConcurrency,
            int? maxDurationSeconds,
            long? maxInputTokens)
        {
            this.MaxConcurrency = maxConcurrency;
            this.MaxDurationSeconds = maxDurationSeconds;
            this.MaxInputTokens = maxInputTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunLimits" /> class.
        /// </summary>
        public EvaluationRunLimits()
        {
        }

    }
}