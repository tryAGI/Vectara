
#nullable enable

namespace Vectara
{
    /// <summary>
    /// An inclusive numeric interval. At least one bound is required. A value is inside the interval when it satisfies every bound given. An inverted interval is rejected. A bound outside the output's `min` to `max` is rejected. Whether the bounds must be whole numbers follows the output's `integer` flag.
    /// </summary>
    public sealed partial class NumberRange
    {
        /// <summary>
        /// A value at or above this is inside the range.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("min")]
        public double? Min { get; set; }

        /// <summary>
        /// A value at or below this is inside the range.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max")]
        public double? Max { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="NumberRange" /> class.
        /// </summary>
        /// <param name="min">
        /// A value at or above this is inside the range.
        /// </param>
        /// <param name="max">
        /// A value at or below this is inside the range.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public NumberRange(
            double? min,
            double? max)
        {
            this.Min = min;
            this.Max = max;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NumberRange" /> class.
        /// </summary>
        public NumberRange()
        {
        }

    }
}