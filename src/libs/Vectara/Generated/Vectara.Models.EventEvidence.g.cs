
#nullable enable

namespace Vectara
{
    /// <summary>
    /// A session event the answer rests on, with the span of it that was quoted where one was.
    /// </summary>
    public sealed partial class EventEvidence
    {
        /// <summary>
        /// Discriminator selecting the evidence kind. Always `event`.<br/>
        /// Default Value: event<br/>
        /// Example: event
        /// </summary>
        /// <default>"event"</default>
        /// <example>event</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "event";

        /// <summary>
        /// The event, one of the judged session's own, as the transcript labels it.<br/>
        /// Example: aev_3Kx9QpVn2mZr8YbLc5TdWe
        /// </summary>
        /// <example>aev_3Kx9QpVn2mZr8YbLc5TdWe</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EventId { get; set; }

        /// <summary>
        /// The span of the event that was quoted, verbatim.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quote")]
        public string? Quote { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EventEvidence" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the evidence kind. Always `event`.<br/>
        /// Default Value: event<br/>
        /// Example: event
        /// </param>
        /// <param name="eventId">
        /// The event, one of the judged session's own, as the transcript labels it.<br/>
        /// Example: aev_3Kx9QpVn2mZr8YbLc5TdWe
        /// </param>
        /// <param name="quote">
        /// The span of the event that was quoted, verbatim.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EventEvidence(
            string type,
            string eventId,
            string? quote)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.EventId = eventId ?? throw new global::System.ArgumentNullException(nameof(eventId));
            this.Quote = quote;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EventEvidence" /> class.
        /// </summary>
        public EventEvidence()
        {
        }

    }
}