
#nullable enable

namespace Vectara
{
    /// <summary>
    /// A run's sessions counted by state. `queued`, `running`, `judged`, `failed` and `stopped` add up to `planned`. A run that has ended has no `queued` or `running` session.
    /// </summary>
    public sealed partial class EvaluationRunProgress
    {
        /// <summary>
        /// The sessions the run planned, the same as `plan.session_count`.<br/>
        /// Example: 6
        /// </summary>
        /// <example>6</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("planned")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Planned { get; set; }

        /// <summary>
        /// The sessions not yet started.<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("queued")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Queued { get; set; }

        /// <summary>
        /// The sessions being played or judged.<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("running")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Running { get; set; }

        /// <summary>
        /// The sessions whose results are written. A session that failed with `judge_error` keeps its results but counts under `failed`.<br/>
        /// Example: 5
        /// </summary>
        /// <example>5</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("judged")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Judged { get; set; }

        /// <summary>
        /// The sessions that ended without being judged, or with every criterion `judge_error`. `failures` counts them by code.<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("failed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Failed { get; set; }

        /// <summary>
        /// The sessions the run ended before they finished.<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("stopped")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Stopped { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunProgress" /> class.
        /// </summary>
        /// <param name="planned">
        /// The sessions the run planned, the same as `plan.session_count`.<br/>
        /// Example: 6
        /// </param>
        /// <param name="queued">
        /// The sessions not yet started.<br/>
        /// Example: 0
        /// </param>
        /// <param name="running">
        /// The sessions being played or judged.<br/>
        /// Example: 0
        /// </param>
        /// <param name="judged">
        /// The sessions whose results are written. A session that failed with `judge_error` keeps its results but counts under `failed`.<br/>
        /// Example: 5
        /// </param>
        /// <param name="failed">
        /// The sessions that ended without being judged, or with every criterion `judge_error`. `failures` counts them by code.<br/>
        /// Example: 1
        /// </param>
        /// <param name="stopped">
        /// The sessions the run ended before they finished.<br/>
        /// Example: 0
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationRunProgress(
            int planned,
            int queued,
            int running,
            int judged,
            int failed,
            int stopped)
        {
            this.Planned = planned;
            this.Queued = queued;
            this.Running = running;
            this.Judged = judged;
            this.Failed = failed;
            this.Stopped = stopped;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunProgress" /> class.
        /// </summary>
        public EvaluationRunProgress()
        {
        }

    }
}