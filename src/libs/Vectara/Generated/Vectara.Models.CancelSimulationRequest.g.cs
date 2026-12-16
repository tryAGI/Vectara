
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Request object for cancelling a running simulation.
    /// </summary>
    public sealed partial class CancelSimulationRequest
    {
        /// <summary>
        /// An optional reason for the cancellation, kept as the reason the simulation ended.<br/>
        /// When omitted, the simulation ends as `cancelled by user`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CancelSimulationRequest" /> class.
        /// </summary>
        /// <param name="reason">
        /// An optional reason for the cancellation, kept as the reason the simulation ended.<br/>
        /// When omitted, the simulation ends as `cancelled by user`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CancelSimulationRequest(
            string? reason)
        {
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CancelSimulationRequest" /> class.
        /// </summary>
        public CancelSimulationRequest()
        {
        }

    }
}