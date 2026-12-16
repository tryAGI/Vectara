
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public enum SessionFilterDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Date,
        /// <summary>
        ///
        /// </summary>
        Keys,
        /// <summary>
        ///
        /// </summary>
        Metadata,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SessionFilterDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SessionFilterDiscriminatorType value)
        {
            return value switch
            {
                SessionFilterDiscriminatorType.Date => "date",
                SessionFilterDiscriminatorType.Keys => "keys",
                SessionFilterDiscriminatorType.Metadata => "metadata",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SessionFilterDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "date" => SessionFilterDiscriminatorType.Date,
                "keys" => SessionFilterDiscriminatorType.Keys,
                "metadata" => SessionFilterDiscriminatorType.Metadata,
                _ => null,
            };
        }
    }
}