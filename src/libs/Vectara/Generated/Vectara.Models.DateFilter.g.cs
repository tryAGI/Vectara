
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Selects sessions by creation time alone. At least one bound is required, so a clause with `type` alone is refused. Both bounds are AND, and an inverted window is refused. Resolved when a run starts, newest first, capped by `max_sessions`. `created_before` is clamped to the run's start, so a session created after the run starts never joins it.
    /// </summary>
    public sealed partial class DateFilter
    {
        /// <summary>
        /// Discriminator selecting the clause shape. Always `date`.<br/>
        /// Default Value: date
        /// </summary>
        /// <default>"date"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "date";

        /// <summary>
        /// Restricts the clause to sessions created at or after this time.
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
        /// Initializes a new instance of the <see cref="DateFilter" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the clause shape. Always `date`.<br/>
        /// Default Value: date
        /// </param>
        /// <param name="createdAfter">
        /// Restricts the clause to sessions created at or after this time.
        /// </param>
        /// <param name="createdBefore">
        /// Restricts the clause to sessions created at or before this time.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DateFilter(
            string type,
            global::System.DateTime? createdAfter,
            global::System.DateTime? createdBefore)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.CreatedAfter = createdAfter;
            this.CreatedBefore = createdBefore;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DateFilter" /> class.
        /// </summary>
        public DateFilter()
        {
        }

    }
}