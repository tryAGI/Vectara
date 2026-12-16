
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Response containing a page of simulations, newest first.
    /// </summary>
    public sealed partial class ListSimulationsResponse
    {
        /// <summary>
        /// The page of simulations.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("simulations")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vectara.Simulation> Simulations { get; set; }

        /// <summary>
        /// The standard metadata in the response of a list operation.<br/>
        /// Example: {"page_key":"eyJvZmZzZXQiOjF9"}
        /// </summary>
        /// <example>{"page_key":"eyJvZmZzZXQiOjF9"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.ListMetadata Metadata { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSimulationsResponse" /> class.
        /// </summary>
        /// <param name="simulations">
        /// The page of simulations.
        /// </param>
        /// <param name="metadata">
        /// The standard metadata in the response of a list operation.<br/>
        /// Example: {"page_key":"eyJvZmZzZXQiOjF9"}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListSimulationsResponse(
            global::System.Collections.Generic.IList<global::Vectara.Simulation> simulations,
            global::Vectara.ListMetadata metadata)
        {
            this.Simulations = simulations ?? throw new global::System.ArgumentNullException(nameof(simulations));
            this.Metadata = metadata ?? throw new global::System.ArgumentNullException(nameof(metadata));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSimulationsResponse" /> class.
        /// </summary>
        public ListSimulationsResponse()
        {
        }

    }
}