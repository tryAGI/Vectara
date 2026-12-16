
#nullable enable

namespace Vectara
{
    /// <summary>
    /// The outcome of one criterion on one session.<br/>
    /// - `ok`: answered. `value` holds the answer.<br/>
    /// - `unknown`: the judge answered that the session does not tell.<br/>
    /// - `judge_error`: the judge gave no valid answer, even after one follow-up, or its session failed. This is not a failure of the agent under test.<br/>
    /// - `error`: a `userfn` criterion's expression could not evaluate. `detail` says why.<br/>
    /// An `agent` criterion's result is `ok`, `unknown` or `judge_error`; a `userfn` criterion's is `ok` or `error`. Only `ok` carries a value. New values may be added in later versions; clients must treat an unrecognized value as opaque, and never as an answer.
    /// </summary>
    public enum CriterionResultStatus
    {
        /// <summary>
        /// the judge gave no valid answer, even after one follow-up, or its session failed. This is not a failure of the agent under test.
        /// </summary>
        Error,
        /// <summary>
        /// the judge gave no valid answer, even after one follow-up, or its session failed. This is not a failure of the agent under test.
        /// </summary>
        JudgeError,
        /// <summary>
        /// answered. `value` holds the answer.
        /// </summary>
        Ok,
        /// <summary>
        /// the judge answered that the session does not tell.
        /// </summary>
        Unknown,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CriterionResultStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CriterionResultStatus value)
        {
            return value switch
            {
                CriterionResultStatus.Error => "error",
                CriterionResultStatus.JudgeError => "judge_error",
                CriterionResultStatus.Ok => "ok",
                CriterionResultStatus.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CriterionResultStatus? ToEnum(string value)
        {
            return value switch
            {
                "error" => CriterionResultStatus.Error,
                "judge_error" => CriterionResultStatus.JudgeError,
                "ok" => CriterionResultStatus.Ok,
                "unknown" => CriterionResultStatus.Unknown,
                _ => null,
            };
        }
    }
}