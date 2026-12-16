
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UserFnEvaluatorVariant2
    {
        /// <summary>
        /// Selects the UserFn-expression variant of the evaluator union. Always `userfn`.<br/>
        /// Default Value: userfn<br/>
        /// Example: userfn
        /// </summary>
        /// <default>"userfn"</default>
        /// <example>userfn</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "userfn";

        /// <summary>
        /// The checks, returned in the order saved. At least 1 and at most 100.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vectara.UserFnCriterion> Criteria { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UserFnEvaluatorVariant2" /> class.
        /// </summary>
        /// <param name="type">
        /// Selects the UserFn-expression variant of the evaluator union. Always `userfn`.<br/>
        /// Default Value: userfn<br/>
        /// Example: userfn
        /// </param>
        /// <param name="criteria">
        /// The checks, returned in the order saved. At least 1 and at most 100.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UserFnEvaluatorVariant2(
            string type,
            global::System.Collections.Generic.IList<global::Vectara.UserFnCriterion> criteria)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Criteria = criteria ?? throw new global::System.ArgumentNullException(nameof(criteria));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserFnEvaluatorVariant2" /> class.
        /// </summary>
        public UserFnEvaluatorVariant2()
        {
        }

    }
}