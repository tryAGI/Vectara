
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public enum EvidenceDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Event,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EvidenceDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvidenceDiscriminatorType value)
        {
            return value switch
            {
                EvidenceDiscriminatorType.Event => "event",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvidenceDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "event" => EvidenceDiscriminatorType.Event,
                _ => null,
            };
        }
    }
}