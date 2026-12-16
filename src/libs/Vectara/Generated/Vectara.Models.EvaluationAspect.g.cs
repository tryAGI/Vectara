
#nullable enable

namespace Vectara
{
    /// <summary>
    /// A way to read results together: a named set of criteria, taken from one evaluator or from several. For example, a `retrieval` aspect lists the whole `retrieval_grader` evaluator and the `called_search` criterion of the `code_checks` evaluator, so a client can show every retrieval check under one heading.<br/>
    /// - An aspect never changes what a run asks, how it asks it, or what it records. A run copies the aspects with its setup, and its result rows stay keyed by evaluator and criterion. The platform computes nothing per aspect.<br/>
    /// - A criterion can be read in several aspects, or in none.<br/>
    /// - An aspect reads the same in two runs when it resolves to the same criteria in both setups and every one of those criteria's results is comparable, as the result rows' fingerprints describe. Compare `passed` only where the criteria's pass rules are also the same: the run's `setup_fingerprint` covers pass rules, but a result row's fingerprints do not.
    /// </summary>
    public sealed partial class EvaluationAspect
    {
        /// <summary>
        /// The name of an aspect, unique among the aspects of its evaluation.<br/>
        /// Example: retrieval
        /// </summary>
        /// <example>retrieval</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Display text for the aspect, such as `Retrieval`. It is free text that the platform never reads and never matches to anything.<br/>
        /// Example: Retrieval
        /// </summary>
        /// <example>Retrieval</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// What the aspect covers, for people.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The evaluators and criteria the aspect reads, in the order saved. At least 1 and at most 100. Each evaluator appears in at most one member of an aspect.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("members")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vectara.AspectMember> Members { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationAspect" /> class.
        /// </summary>
        /// <param name="name">
        /// The name of an aspect, unique among the aspects of its evaluation.<br/>
        /// Example: retrieval
        /// </param>
        /// <param name="members">
        /// The evaluators and criteria the aspect reads, in the order saved. At least 1 and at most 100. Each evaluator appears in at most one member of an aspect.
        /// </param>
        /// <param name="label">
        /// Display text for the aspect, such as `Retrieval`. It is free text that the platform never reads and never matches to anything.<br/>
        /// Example: Retrieval
        /// </param>
        /// <param name="description">
        /// What the aspect covers, for people.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EvaluationAspect(
            string name,
            global::System.Collections.Generic.IList<global::Vectara.AspectMember> members,
            string? label,
            string? description)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Label = label;
            this.Description = description;
            this.Members = members ?? throw new global::System.ArgumentNullException(nameof(members));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EvaluationAspect" /> class.
        /// </summary>
        public EvaluationAspect()
        {
        }

    }
}