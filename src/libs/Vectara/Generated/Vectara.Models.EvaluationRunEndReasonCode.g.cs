
#nullable enable

namespace Vectara
{
    /// <summary>
    /// The machine-readable cause.<br/>
    /// - `deadline`: the run reached `limits.max_duration_seconds`.<br/>
    /// - `token_limit`: the run reached `limits.max_input_tokens`.<br/>
    /// - `too_many_failures`: at least 20 sessions had ended, and 80% or more of the last 100 to end had failed, counting every ended session while fewer than 100 had ended. Sessions the run stopped are not counted. The run stopped early.<br/>
    /// - `quota`: a quota set on the account, on tokens or on requests, refused the run's calls. A play the quota refuses stops the run, and is not played again. A judge the quota refuses is asked again after a short wait in a new judge session, up to three times in all, and a refusal of its last ask stops the run. A limit set on one agent or one model does not stop the run: when it refuses the agent under test, the session fails with `agent_error`; when it refuses the simulator, the session fails with `simulator_error`; and when it refuses a judge, the criteria that judge has not answered come back `judge_error`.<br/>
    /// - `failed_to_start`: the run was stored but never started: the `createEvaluationRun` request that stored it got no answer, or answered an error saying the run is stored but could not be started, and the same request was not sent again with the same key within 15 minutes. A request whose error says the run was not kept leaves no run, so it does not end this way, and neither does a run waiting for the account's capacity, which stays `pending`.<br/>
    /// - `internal`: an unexpected failure.<br/>
    /// `deadline`, `token_limit`, `too_many_failures` and `quota` end the run `partial`; `failed_to_start` and `internal` end it `error`. New values may be added in later versions; clients must treat an unrecognized value as opaque.
    /// </summary>
    public enum EvaluationRunEndReasonCode
    {
        /// <summary>
        /// the run reached `limits.max_duration_seconds`.
        /// </summary>
        Deadline,
        /// <summary>
        /// the run was stored but never started: the `createEvaluationRun` request that stored it got no answer, or answered an error saying the run is stored but could not be started, and the same request was not sent again with the same key within 15 minutes. A request whose error says the run was not kept leaves no run, so it does not end this way, and neither does a run waiting for the account's capacity, which stays `pending`.
        /// </summary>
        FailedToStart,
        /// <summary>
        /// an unexpected failure.
        /// </summary>
        Internal,
        /// <summary>
        /// a quota set on the account, on tokens or on requests, refused the run's calls. A play the quota refuses stops the run, and is not played again. A judge the quota refuses is asked again after a short wait in a new judge session, up to three times in all, and a refusal of its last ask stops the run. A limit set on one agent or one model does not stop the run: when it refuses the agent under test, the session fails with `agent_error`; when it refuses the simulator, the session fails with `simulator_error`; and when it refuses a judge, the criteria that judge has not answered come back `judge_error`.
        /// </summary>
        Quota,
        /// <summary>
        /// the run reached `limits.max_input_tokens`.
        /// </summary>
        TokenLimit,
        /// <summary>
        /// at least 20 sessions had ended, and 80% or more of the last 100 to end had failed, counting every ended session while fewer than 100 had ended. Sessions the run stopped are not counted. The run stopped early.
        /// </summary>
        TooManyFailures,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EvaluationRunEndReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluationRunEndReasonCode value)
        {
            return value switch
            {
                EvaluationRunEndReasonCode.Deadline => "deadline",
                EvaluationRunEndReasonCode.FailedToStart => "failed_to_start",
                EvaluationRunEndReasonCode.Internal => "internal",
                EvaluationRunEndReasonCode.Quota => "quota",
                EvaluationRunEndReasonCode.TokenLimit => "token_limit",
                EvaluationRunEndReasonCode.TooManyFailures => "too_many_failures",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluationRunEndReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "deadline" => EvaluationRunEndReasonCode.Deadline,
                "failed_to_start" => EvaluationRunEndReasonCode.FailedToStart,
                "internal" => EvaluationRunEndReasonCode.Internal,
                "quota" => EvaluationRunEndReasonCode.Quota,
                "token_limit" => EvaluationRunEndReasonCode.TokenLimit,
                "too_many_failures" => EvaluationRunEndReasonCode.TooManyFailures,
                _ => null,
            };
        }
    }
}