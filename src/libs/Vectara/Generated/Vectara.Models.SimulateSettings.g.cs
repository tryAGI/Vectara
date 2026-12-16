
#nullable enable

namespace Vectara
{
    /// <summary>
    /// How a run plays each scenario.
    /// </summary>
    public sealed partial class SimulateSettings
    {
        /// <summary>
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </summary>
        /// <example>customer_support</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("simulator_agent_key")]
        public string? SimulatorAgentKey { get; set; }

        /// <summary>
        /// How many times a run plays each scenario. Treated as 1 when omitted. A run may set its own.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repeat_count")]
        public int? RepeatCount { get; set; }

        /// <summary>
        /// How long one play may run. A play that reaches it fails with code `timeout`. The platform default is 600, and the highest accepted value is 3,600. It bounds the play alone; judging a session has no limit of its own beyond the run's `limits.max_duration_seconds`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeout_seconds")]
        public int? TimeoutSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SimulateSettings" /> class.
        /// </summary>
        /// <param name="simulatorAgentKey">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
        /// <param name="repeatCount">
        /// How many times a run plays each scenario. Treated as 1 when omitted. A run may set its own.
        /// </param>
        /// <param name="timeoutSeconds">
        /// How long one play may run. A play that reaches it fails with code `timeout`. The platform default is 600, and the highest accepted value is 3,600. It bounds the play alone; judging a session has no limit of its own beyond the run's `limits.max_duration_seconds`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SimulateSettings(
            string? simulatorAgentKey,
            int? repeatCount,
            int? timeoutSeconds)
        {
            this.SimulatorAgentKey = simulatorAgentKey;
            this.RepeatCount = repeatCount;
            this.TimeoutSeconds = timeoutSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SimulateSettings" /> class.
        /// </summary>
        public SimulateSettings()
        {
        }

    }
}