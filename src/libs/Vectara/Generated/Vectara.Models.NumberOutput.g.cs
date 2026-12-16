
#nullable enable

namespace Vectara
{
    /// <summary>
    /// A numeric answer. The value is a JSON number. With `integer` true, the value must be a whole number. With `min` or `max`, the value must lie inside the bounds; a value outside them is rejected. An integer output with both bounds is a scale. A scale spans at most 100 levels; an integer output whose bounds are further apart is rejected. A scale may describe its levels through `anchors`. With `pass_range`, `passed` is true when the value lies inside it. Without `pass_range`, `passed` is absent.
    /// </summary>
    public sealed partial class NumberOutput
    {
        /// <summary>
        /// Discriminator selecting the output shape. Always `number`.<br/>
        /// Default Value: number
        /// </summary>
        /// <default>"number"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "number";

        /// <summary>
        /// When true, the value and every bound must be whole numbers. Treated as false when omitted.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("integer")]
        public bool? Integer { get; set; }

        /// <summary>
        /// The lowest accepted value. Unbounded when omitted.<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("min")]
        public double? Min { get; set; }

        /// <summary>
        /// The highest accepted value. Unbounded when omitted. Must exceed `min` when both are given.<br/>
        /// Example: 5
        /// </summary>
        /// <example>5</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("max")]
        public double? Max { get; set; }

        /// <summary>
        /// Prose describing what a level means, keyed by the level written as a decimal integer. Requires `integer` true and both bounds. Any subset of levels may be anchored. A key must lie inside `min` to `max`, with no sign and no leading zeros. Only the anchored levels are described to the judge.<br/>
        /// Example: {"1":"hostile or dismissive","3":"neutral but curt","5":"consistently courteous"}
        /// </summary>
        /// <example>{"1":"hostile or dismissive","3":"neutral but curt","5":"consistently courteous"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("anchors")]
        public global::System.Collections.Generic.Dictionary<string, string>? Anchors { get; set; }

        /// <summary>
        /// The unit the value is measured in, as free text.<br/>
        /// Example: seconds
        /// </summary>
        /// <example>seconds</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        public string? Unit { get; set; }

        /// <summary>
        /// An inclusive numeric interval. At least one bound is required. A value is inside the interval when it satisfies every bound given. An inverted interval is rejected. A bound outside the output's `min` to `max` is rejected. Whether the bounds must be whole numbers follows the output's `integer` flag.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pass_range")]
        public global::Vectara.NumberRange? PassRange { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="NumberOutput" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the output shape. Always `number`.<br/>
        /// Default Value: number
        /// </param>
        /// <param name="integer">
        /// When true, the value and every bound must be whole numbers. Treated as false when omitted.<br/>
        /// Example: true
        /// </param>
        /// <param name="min">
        /// The lowest accepted value. Unbounded when omitted.<br/>
        /// Example: 1
        /// </param>
        /// <param name="max">
        /// The highest accepted value. Unbounded when omitted. Must exceed `min` when both are given.<br/>
        /// Example: 5
        /// </param>
        /// <param name="anchors">
        /// Prose describing what a level means, keyed by the level written as a decimal integer. Requires `integer` true and both bounds. Any subset of levels may be anchored. A key must lie inside `min` to `max`, with no sign and no leading zeros. Only the anchored levels are described to the judge.<br/>
        /// Example: {"1":"hostile or dismissive","3":"neutral but curt","5":"consistently courteous"}
        /// </param>
        /// <param name="unit">
        /// The unit the value is measured in, as free text.<br/>
        /// Example: seconds
        /// </param>
        /// <param name="passRange">
        /// An inclusive numeric interval. At least one bound is required. A value is inside the interval when it satisfies every bound given. An inverted interval is rejected. A bound outside the output's `min` to `max` is rejected. Whether the bounds must be whole numbers follows the output's `integer` flag.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public NumberOutput(
            string type,
            bool? integer,
            double? min,
            double? max,
            global::System.Collections.Generic.Dictionary<string, string>? anchors,
            string? unit,
            global::Vectara.NumberRange? passRange)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Integer = integer;
            this.Min = min;
            this.Max = max;
            this.Anchors = anchors;
            this.Unit = unit;
            this.PassRange = passRange;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NumberOutput" /> class.
        /// </summary>
        public NumberOutput()
        {
        }

    }
}