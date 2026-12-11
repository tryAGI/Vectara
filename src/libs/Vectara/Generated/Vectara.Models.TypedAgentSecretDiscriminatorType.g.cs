
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public enum TypedAgentSecretDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        OauthClientCredentials,
        /// <summary>
        ///
        /// </summary>
        Static,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TypedAgentSecretDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TypedAgentSecretDiscriminatorType value)
        {
            return value switch
            {
                TypedAgentSecretDiscriminatorType.OauthClientCredentials => "oauth_client_credentials",
                TypedAgentSecretDiscriminatorType.Static => "static",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TypedAgentSecretDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "oauth_client_credentials" => TypedAgentSecretDiscriminatorType.OauthClientCredentials,
                "static" => TypedAgentSecretDiscriminatorType.Static,
                _ => null,
            };
        }
    }
}