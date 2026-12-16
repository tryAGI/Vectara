
#nullable enable

namespace Vectara
{
    /// <summary>
    /// How far a session had progressed when it was judged.
    /// </summary>
    public sealed partial class EvaluationPoint
    {
        /// <summary>
        /// The number of session events read.<br/>
        /// Example: 42
        /// </summary>
        /// <example>42</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int EventCount { get; set; }

        /// <summary>
        /// The last session event read. Absent when `event_count` is zero, or when that event has since been deleted.<br/>
        /// Example: aev_3Kx9QpVn2mZr8YbLc5TdWe
        /// </summary>
        /// <example>aev_3Kx9QpVn2mZr8YbLc5TdWe</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_id")]
        public string? EventId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationPoint" /> class.
        /// </summary>
        /// <param name="eventCount">
        /// The number of session events read.<br/>
        /// Example: 42
        /// </param>
        /// <param name="eventId">
        /// The last session event read. Absent when `event_count` is zero, or when that event has since been deleted.<br/>
        /// Example: aev_3Kx9QpVn2mZr8YbLc5TdWe
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationPoint(
            int eventCount,
            string? eventId)
        {
            this.EventCount = eventCount;
            this.EventId = eventId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationPoint" /> class.
        /// </summary>
        public EvaluationPoint()
        {
        }

    }
}