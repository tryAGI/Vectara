
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Where a run is in its lifecycle.<br/>
    /// - `pending`: planned, and no session has started. A run waiting for the account's capacity stays `pending` until a slot frees.<br/>
    /// - `running`: playing or judging sessions.<br/>
    /// - `stopping`: stopping its running sessions, after a cancel or for the cause `end_reason` names, until none is running. It ends `cancelled` after a cancel, and otherwise as that cause says.<br/>
    /// - `completed`: every planned session is `judged` or `failed`.<br/>
    /// - `partial`: the run stopped before every session ended. `end_reason` says why.<br/>
    /// - `cancelled`: the run was cancelled.<br/>
    /// - `error`: the run itself failed. `end_reason` says why.<br/>
    /// A run that is `completed`, `partial`, `cancelled` or `error` has ended. New values may be added in later versions; clients must treat an unrecognized value as opaque.
    /// </summary>
    public enum EvaluationRunStatus
    {
        /// <summary>
        /// stopping its running sessions, after a cancel or for the cause `end_reason` names, until none is running. It ends `cancelled` after a cancel, and otherwise as that cause says.
        /// </summary>
        Cancelled,
        /// <summary>
        /// every planned session is `judged` or `failed`.
        /// </summary>
        Completed,
        /// <summary>
        /// the run itself failed. `end_reason` says why.
        /// </summary>
        Error,
        /// <summary>
        /// the run stopped before every session ended. `end_reason` says why.
        /// </summary>
        Partial,
        /// <summary>
        /// planned, and no session has started. A run waiting for the account's capacity stays `pending` until a slot frees.
        /// </summary>
        Pending,
        /// <summary>
        /// playing or judging sessions.
        /// </summary>
        Running,
        /// <summary>
        /// stopping its running sessions, after a cancel or for the cause `end_reason` names, until none is running. It ends `cancelled` after a cancel, and otherwise as that cause says.
        /// </summary>
        Stopping,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EvaluationRunStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluationRunStatus value)
        {
            return value switch
            {
                EvaluationRunStatus.Cancelled => "cancelled",
                EvaluationRunStatus.Completed => "completed",
                EvaluationRunStatus.Error => "error",
                EvaluationRunStatus.Partial => "partial",
                EvaluationRunStatus.Pending => "pending",
                EvaluationRunStatus.Running => "running",
                EvaluationRunStatus.Stopping => "stopping",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluationRunStatus? ToEnum(string value)
        {
            return value switch
            {
                "cancelled" => EvaluationRunStatus.Cancelled,
                "completed" => EvaluationRunStatus.Completed,
                "error" => EvaluationRunStatus.Error,
                "partial" => EvaluationRunStatus.Partial,
                "pending" => EvaluationRunStatus.Pending,
                "running" => EvaluationRunStatus.Running,
                "stopping" => EvaluationRunStatus.Stopping,
                _ => null,
            };
        }
    }
}