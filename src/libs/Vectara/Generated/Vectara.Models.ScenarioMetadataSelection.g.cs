
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Selects scenarios by a filter expression over their `metadata`. Resolved when a run starts, newest first.
    /// </summary>
    public sealed partial class ScenarioMetadataSelection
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
        /// A filter expression over the scenarios' `metadata`, in the syntax of `listScenarios`' `metadata_filter`. A run plays every scenario it matches, newest first, and refuses an expression that matches none.<br/>
        /// Example: suite = 'billing'
        /// </summary>
        /// <example>suite = 'billing'</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata_filter")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MetadataFilter { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioMetadataSelection" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the clause shape. Always `metadata`.<br/>
        /// Default Value: metadata
        /// </param>
        /// <param name="metadataFilter">
        /// A filter expression over the scenarios' `metadata`, in the syntax of `listScenarios`' `metadata_filter`. A run plays every scenario it matches, newest first, and refuses an expression that matches none.<br/>
        /// Example: suite = 'billing'
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ScenarioMetadataSelection(
            string type,
            string metadataFilter)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.MetadataFilter = metadataFilter ?? throw new global::System.ArgumentNullException(nameof(metadataFilter));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScenarioMetadataSelection" /> class.
        /// </summary>
        public ScenarioMetadataSelection()
        {
        }

    }
}