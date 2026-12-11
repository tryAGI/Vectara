
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentSecretDestinationsDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        AllowedUrls,
        /// <summary>
        ///
        /// </summary>
        Unrestricted,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentSecretDestinationsDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentSecretDestinationsDiscriminatorType value)
        {
            return value switch
            {
                AgentSecretDestinationsDiscriminatorType.AllowedUrls => "allowed_urls",
                AgentSecretDestinationsDiscriminatorType.Unrestricted => "unrestricted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentSecretDestinationsDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "allowed_urls" => AgentSecretDestinationsDiscriminatorType.AllowedUrls,
                "unrestricted" => AgentSecretDestinationsDiscriminatorType.Unrestricted,
                _ => null,
            };
        }
    }
}