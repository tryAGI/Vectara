
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Why a run stopped before every session ended, or failed.
    /// </summary>
    public sealed partial class EvaluationRunEndReason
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
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.EvaluationRunEndReasonCodeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.EvaluationRunEndReasonCode Code { get; set; }

        /// <summary>
        /// Human-readable detail for the code.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detail")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Detail { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunEndReason" /> class.
        /// </summary>
        /// <param name="code">
        /// The machine-readable cause.<br/>
        /// - `deadline`: the run reached `limits.max_duration_seconds`.<br/>
        /// - `token_limit`: the run reached `limits.max_input_tokens`.<br/>
        /// - `too_many_failures`: at least 20 sessions had ended, and 80% or more of the last 100 to end had failed, counting every ended session while fewer than 100 had ended. Sessions the run stopped are not counted. The run stopped early.<br/>
        /// - `quota`: a quota set on the account, on tokens or on requests, refused the run's calls. A play the quota refuses stops the run, and is not played again. A judge the quota refuses is asked again after a short wait in a new judge session, up to three times in all, and a refusal of its last ask stops the run. A limit set on one agent or one model does not stop the run: when it refuses the agent under test, the session fails with `agent_error`; when it refuses the simulator, the session fails with `simulator_error`; and when it refuses a judge, the criteria that judge has not answered come back `judge_error`.<br/>
        /// - `failed_to_start`: the run was stored but never started: the `createEvaluationRun` request that stored it got no answer, or answered an error saying the run is stored but could not be started, and the same request was not sent again with the same key within 15 minutes. A request whose error says the run was not kept leaves no run, so it does not end this way, and neither does a run waiting for the account's capacity, which stays `pending`.<br/>
        /// - `internal`: an unexpected failure.<br/>
        /// `deadline`, `token_limit`, `too_many_failures` and `quota` end the run `partial`; `failed_to_start` and `internal` end it `error`. New values may be added in later versions; clients must treat an unrecognized value as opaque.
        /// </param>
        /// <param name="detail">
        /// Human-readable detail for the code.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationRunEndReason(
            global::Vectara.EvaluationRunEndReasonCode code,
            string detail)
        {
            this.Code = code;
            this.Detail = detail ?? throw new global::System.ArgumentNullException(nameof(detail));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunEndReason" /> class.
        /// </summary>
        public EvaluationRunEndReason()
        {
        }

    }
}