
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Fields every typed secret carries.
    /// </summary>
    public sealed partial class TypedAgentSecretBase
    {
        /// <summary>
        /// Where a tool may send a typed secret's value or token. `allowed_urls` limits it to the listed URLs. `unrestricted` lets a tool<br/>
        /// send it to any URL it calls, so anyone who can edit the agent's tool configurations or plain secrets can choose where it goes.<br/>
        /// Like every field of a typed secret, it changes only when the secret is replaced as a whole with its plaintext. New `type`<br/>
        /// values may be added; clients should treat a `type` they do not recognize as opaque.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("destinations")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vectara.JsonConverters.AgentSecretDestinationsJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.AgentSecretDestinations Destinations { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TypedAgentSecretBase" /> class.
        /// </summary>
        /// <param name="destinations">
        /// Where a tool may send a typed secret's value or token. `allowed_urls` limits it to the listed URLs. `unrestricted` lets a tool<br/>
        /// send it to any URL it calls, so anyone who can edit the agent's tool configurations or plain secrets can choose where it goes.<br/>
        /// Like every field of a typed secret, it changes only when the secret is replaced as a whole with its plaintext. New `type`<br/>
        /// values may be added; clients should treat a `type` they do not recognize as opaque.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TypedAgentSecretBase(
            global::Vectara.AgentSecretDestinations destinations)
        {
            this.Destinations = destinations;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TypedAgentSecretBase" /> class.
        /// </summary>
        public TypedAgentSecretBase()
        {
        }

    }
}