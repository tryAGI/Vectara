
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public enum OutputDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Binary,
        /// <summary>
        ///
        /// </summary>
        Labels,
        /// <summary>
        ///
        /// </summary>
        Number,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OutputDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OutputDiscriminatorType value)
        {
            return value switch
            {
                OutputDiscriminatorType.Binary => "binary",
                OutputDiscriminatorType.Labels => "labels",
                OutputDiscriminatorType.Number => "number",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OutputDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "binary" => OutputDiscriminatorType.Binary,
                "labels" => OutputDiscriminatorType.Labels,
                "number" => OutputDiscriminatorType.Number,
                _ => null,
            };
        }
    }
}