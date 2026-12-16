
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Where one session of a run stands.<br/>
    /// - `queued`: not started.<br/>
    /// - `running`: being played or judged.<br/>
    /// - `judged`: the session was graded, and at least one criterion asked on it came back other than `judge_error`, or none was asked. `evaluators` holds its results.<br/>
    /// - `failed`: the session ended without being judged, or with every criterion `judge_error`. `failure` says why.<br/>
    /// - `stopped`: the run ended before the session finished.<br/>
    /// New values may be added in later versions; clients must treat an unrecognized value as opaque.
    /// </summary>
    public enum EvaluationRunResultState
    {
        /// <summary>
        /// the session ended without being judged, or with every criterion `judge_error`. `failure` says why.
        /// </summary>
        Failed,
        /// <summary>
        /// being played or judged.
        /// </summary>
        Judged,
        /// <summary>
        /// not started.
        /// </summary>
        Queued,
        /// <summary>
        /// being played or judged.
        /// </summary>
        Running,
        /// <summary>
        /// the run ended before the session finished.
        /// </summary>
        Stopped,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EvaluationRunResultStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluationRunResultState value)
        {
            return value switch
            {
                EvaluationRunResultState.Failed => "failed",
                EvaluationRunResultState.Judged => "judged",
                EvaluationRunResultState.Queued => "queued",
                EvaluationRunResultState.Running => "running",
                EvaluationRunResultState.Stopped => "stopped",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluationRunResultState? ToEnum(string value)
        {
            return value switch
            {
                "failed" => EvaluationRunResultState.Failed,
                "judged" => EvaluationRunResultState.Judged,
                "queued" => EvaluationRunResultState.Queued,
                "running" => EvaluationRunResultState.Running,
                "stopped" => EvaluationRunResultState.Stopped,
                _ => null,
            };
        }
    }
}