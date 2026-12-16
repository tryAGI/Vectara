
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Selects sessions by a `listAgentSessions` metadata filter expression, optionally bounded to a creation-time window. The bounds are AND with the expression. Resolved when a run starts, newest first, capped by `max_sessions`. `created_before` is clamped to the run's start, so a session created after the run starts never joins it.
    /// </summary>
    public sealed partial class MetadataFilter
    {
        /// <summary>
        /// Discriminator selecting the clause shape. Always `metadata`.<br/>
        /// Default Value: metadata
        /// </summary>
        /// <default>"metadata"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "metadata";

        /// <summary>
        /// A `listAgentSessions` metadata filter expression over the caller's own session metadata. It may not be empty.<br/>
        /// Example: surface = 'console'
        /// </summary>
        /// <example>surface = 'console'</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expression")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Expression { get; set; }

        /// <summary>
        /// Restricts the clause to sessions created at or after this time. AND with `created_before` when both are given; an inverted window is refused.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_after")]
        public global::System.DateTime? CreatedAfter { get; set; }

        /// <summary>
        /// Restricts the clause to sessions created at or before this time.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_before")]
        public global::System.DateTime? CreatedBefore { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MetadataFilter" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the clause shape. Always `metadata`.<br/>
        /// Default Value: metadata
        /// </param>
        /// <param name="expression">
        /// A `listAgentSessions` metadata filter expression over the caller's own session metadata. It may not be empty.<br/>
        /// Example: surface = 'console'
        /// </param>
        /// <param name="createdAfter">
        /// Restricts the clause to sessions created at or after this time. AND with `created_before` when both are given; an inverted window is refused.
        /// </param>
        /// <param name="createdBefore">
        /// Restricts the clause to sessions created at or before this time.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MetadataFilter(
            string type,
            string expression,
            global::System.DateTime? createdAfter,
            global::System.DateTime? createdBefore)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Expression = expression ?? throw new global::System.ArgumentNullException(nameof(expression));
            this.CreatedAfter = createdAfter;
            this.CreatedBefore = createdBefore;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MetadataFilter" /> class.
        /// </summary>
        public MetadataFilter()
        {
        }

    }
}