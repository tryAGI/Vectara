
#nullable enable

namespace Vectara
{
    /// <summary>
    /// What a run has used.
    /// </summary>
    public sealed partial class EvaluationRunUsage
    {
        /// <summary>
        /// The input tokens the run has used, counting its plays and its judging: the input tokens of every model call made for each session the run tagged, cached tokens included. Those are each play's target and simulator sessions, each judge session, and the sessions they create, such as a sub-agent's session, the session a conversation is handed over to, or the judge of a hook's agent condition. Every model call made for those sessions counts, including model calls a tool makes itself, except the calls the platform makes to a model while a search tool queries a corpus. The count is read about every 30 seconds while the run's sessions run, so it lags them by up to that much, and it never goes down: a read that fails leaves it as it was until the next one, and when the platform loses its count of the run, the usage stays where it was until the new count passes it. Tokens the platform fails to record when they are spent are never counted, and neither are tokens spent after a lost count until the new count passes the old one, so the count can be lower than what the run spent.<br/>
        /// Example: 412000
        /// </summary>
        /// <example>412000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long InputTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunUsage" /> class.
        /// </summary>
        /// <param name="inputTokens">
        /// The input tokens the run has used, counting its plays and its judging: the input tokens of every model call made for each session the run tagged, cached tokens included. Those are each play's target and simulator sessions, each judge session, and the sessions they create, such as a sub-agent's session, the session a conversation is handed over to, or the judge of a hook's agent condition. Every model call made for those sessions counts, including model calls a tool makes itself, except the calls the platform makes to a model while a search tool queries a corpus. The count is read about every 30 seconds while the run's sessions run, so it lags them by up to that much, and it never goes down: a read that fails leaves it as it was until the next one, and when the platform loses its count of the run, the usage stays where it was until the new count passes it. Tokens the platform fails to record when they are spent are never counted, and neither are tokens spent after a lost count until the new count passes the old one, so the count can be lower than what the run spent.<br/>
        /// Example: 412000
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationRunUsage(
            long inputTokens)
        {
            this.InputTokens = inputTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunUsage" /> class.
        /// </summary>
        public EvaluationRunUsage()
        {
        }

    }
}