
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Why one session of a run failed.
    /// </summary>
    public sealed partial class EvaluationRunFailure
    {
        /// <summary>
        /// The machine-readable cause. A session whose play failed takes the code of its simulation's `failure`: `agent_error`, `simulator_error`, `timeout`, `unstubbed_client_tool` and `infrastructure` keep their names, and a play whose simulation failed with `quota` stops the run instead, as end reason `quota` describes.<br/>
        /// - `agent_error`: the agent under test failed.<br/>
        /// - `timeout`: the play did not end within the run's `timeout_seconds`.<br/>
        /// - `unstubbed_client_tool`: the agent called a client tool, and its play had no output to send it. `tool_name` names it, as the simulation's `failure` does.<br/>
        /// - `simulator_error`: the simulator failed or did not answer through `simulator_action`.<br/>
        /// - `infrastructure`: the run could not play or grade the session because of a platform error it could not recover from, or because the session changed while it was graded. A platform error is a failed connection, an error the platform does not attribute to the agent, a refusal because the platform is busy, or the platform losing track of a play or a judge while it runs. The session fails this way when:<br/>
        ///   - its play failed with a platform error, or failed without its simulation recording why, or could not be started, or could not be read for 15 minutes, even after retries;<br/>
        ///   - its preparation, which reads the session and records the point it is judged at, or the platform's work around a judge, such as reading the session for it or storing its answers, failed even after retries. A judge that fails, or that the platform cannot reach, is not this case: it leaves the criteria it has not answered `judge_error`;<br/>
        ///   - its events before its `evaluation_point` changed after that point was recorded, such as events hidden since;<br/>
        ///   - anything else in the platform failed unexpectedly while playing or grading it; `detail` says what failed.<br/>
        /// - `scenario_deleted`: the scenario was deleted after the run started and before this play started.<br/>
        /// - `session_deleted`: the session to judge, or its agent, was gone when it was judged, such as an existing session deleted after the run started, or a play's session deleted before the play was graded. A play's simulation deleted after the play ended and before it was graded also ends here, since the answer key it carried is gone. A session that still exists but whose events changed fails with `infrastructure`.<br/>
        /// - `simulation_cancelled`: the play's simulation was cancelled through `cancelSimulation`, or deleted through `deleteSimulation`, while it played.<br/>
        /// - `judge_error`: every criterion asked on the session came back `judge_error`: no judge gave a valid answer, even after one follow-up, or the judge's own session failed. This is not a failure of the agent under test. `detail` names the evaluators, and `evaluators` keeps their `judge_error` results. A session with any criterion that came back otherwise is `judged`.<br/>
        /// Every failed session counts toward `too_many_failures`. New values may be added in later versions; clients must treat an unrecognized value as opaque.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.EvaluationRunFailureCodeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.EvaluationRunFailureCode Code { get; set; }

        /// <summary>
        /// Human-readable detail for the code.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detail")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Detail { get; set; }

        /// <summary>
        /// The client tool that got no answer. Present when `code` is `unstubbed_client_tool`.<br/>
        /// Example: lookup_order
        /// </summary>
        /// <example>lookup_order</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_name")]
        public string? ToolName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunFailure" /> class.
        /// </summary>
        /// <param name="code">
        /// The machine-readable cause. A session whose play failed takes the code of its simulation's `failure`: `agent_error`, `simulator_error`, `timeout`, `unstubbed_client_tool` and `infrastructure` keep their names, and a play whose simulation failed with `quota` stops the run instead, as end reason `quota` describes.<br/>
        /// - `agent_error`: the agent under test failed.<br/>
        /// - `timeout`: the play did not end within the run's `timeout_seconds`.<br/>
        /// - `unstubbed_client_tool`: the agent called a client tool, and its play had no output to send it. `tool_name` names it, as the simulation's `failure` does.<br/>
        /// - `simulator_error`: the simulator failed or did not answer through `simulator_action`.<br/>
        /// - `infrastructure`: the run could not play or grade the session because of a platform error it could not recover from, or because the session changed while it was graded. A platform error is a failed connection, an error the platform does not attribute to the agent, a refusal because the platform is busy, or the platform losing track of a play or a judge while it runs. The session fails this way when:<br/>
        ///   - its play failed with a platform error, or failed without its simulation recording why, or could not be started, or could not be read for 15 minutes, even after retries;<br/>
        ///   - its preparation, which reads the session and records the point it is judged at, or the platform's work around a judge, such as reading the session for it or storing its answers, failed even after retries. A judge that fails, or that the platform cannot reach, is not this case: it leaves the criteria it has not answered `judge_error`;<br/>
        ///   - its events before its `evaluation_point` changed after that point was recorded, such as events hidden since;<br/>
        ///   - anything else in the platform failed unexpectedly while playing or grading it; `detail` says what failed.<br/>
        /// - `scenario_deleted`: the scenario was deleted after the run started and before this play started.<br/>
        /// - `session_deleted`: the session to judge, or its agent, was gone when it was judged, such as an existing session deleted after the run started, or a play's session deleted before the play was graded. A play's simulation deleted after the play ended and before it was graded also ends here, since the answer key it carried is gone. A session that still exists but whose events changed fails with `infrastructure`.<br/>
        /// - `simulation_cancelled`: the play's simulation was cancelled through `cancelSimulation`, or deleted through `deleteSimulation`, while it played.<br/>
        /// - `judge_error`: every criterion asked on the session came back `judge_error`: no judge gave a valid answer, even after one follow-up, or the judge's own session failed. This is not a failure of the agent under test. `detail` names the evaluators, and `evaluators` keeps their `judge_error` results. A session with any criterion that came back otherwise is `judged`.<br/>
        /// Every failed session counts toward `too_many_failures`. New values may be added in later versions; clients must treat an unrecognized value as opaque.
        /// </param>
        /// <param name="detail">
        /// Human-readable detail for the code.
        /// </param>
        /// <param name="toolName">
        /// The client tool that got no answer. Present when `code` is `unstubbed_client_tool`.<br/>
        /// Example: lookup_order
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationRunFailure(
            global::Vectara.EvaluationRunFailureCode code,
            string detail,
            string? toolName)
        {
            this.Code = code;
            this.Detail = detail ?? throw new global::System.ArgumentNullException(nameof(detail));
            this.ToolName = toolName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationRunFailure" /> class.
        /// </summary>
        public EvaluationRunFailure()
        {
        }

    }
}