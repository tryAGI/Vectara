
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public enum GoogleSitesAuthDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        OauthRefreshToken,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GoogleSitesAuthDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GoogleSitesAuthDiscriminatorType value)
        {
            return value switch
            {
                GoogleSitesAuthDiscriminatorType.OauthRefreshToken => "oauth_refresh_token",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GoogleSitesAuthDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "oauth_refresh_token" => GoogleSitesAuthDiscriminatorType.OauthRefreshToken,
                _ => null,
            };
        }
    }
}