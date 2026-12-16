
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Names exact sessions to judge. A run refuses a key that matches no live session of the agent under test. A key naming the simulator's side of a simulation, a judge session of an earlier run, or a session an earlier run's sessions created is skipped, not refused, and is never judged or counted. Resolved when a run starts, newest first, capped by `max_sessions`.
    /// </summary>
    public sealed partial class KeysFilter
    {
        /// <summary>
        /// Discriminator selecting the clause shape. Always `keys`.<br/>
        /// Default Value: keys
        /// </summary>
        /// <default>"keys"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "keys";

        /// <summary>
        /// The sessions to judge, named within the agent under test.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_keys")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> SessionKeys { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="KeysFilter" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the clause shape. Always `keys`.<br/>
        /// Default Value: keys
        /// </param>
        /// <param name="sessionKeys">
        /// The sessions to judge, named within the agent under test.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public KeysFilter(
            string type,
            global::System.Collections.Generic.IList<string> sessionKeys)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.SessionKeys = sessionKeys ?? throw new global::System.ArgumentNullException(nameof(sessionKeys));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="KeysFilter" /> class.
        /// </summary>
        public KeysFilter()
        {
        }

    }
}