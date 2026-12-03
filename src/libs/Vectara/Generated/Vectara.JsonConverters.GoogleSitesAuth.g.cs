#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Vectara.JsonConverters
{
    /// <inheritdoc />
    public class GoogleSitesAuthJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vectara.GoogleSitesAuth>
    {
        /// <inheritdoc />
        public override global::Vectara.GoogleSitesAuth Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.GoogleSitesAuthDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.GoogleSitesAuthDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.GoogleSitesAuthDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Vectara.GoogleSitesOAuthRefreshTokenAuth? oauthRefreshToken = default;
            if (discriminator?.Type == global::Vectara.GoogleSitesAuthDiscriminatorType.OauthRefreshToken)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.GoogleSitesOAuthRefreshTokenAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.GoogleSitesOAuthRefreshTokenAuth> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.GoogleSitesOAuthRefreshTokenAuth)}");
                oauthRefreshToken = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Vectara.GoogleSitesAuth(
                discriminator?.Type,
                oauthRefreshToken
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vectara.GoogleSitesAuth value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsOauthRefreshToken)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.GoogleSitesOAuthRefreshTokenAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.GoogleSitesOAuthRefreshTokenAuth?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.GoogleSitesOAuthRefreshTokenAuth).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOauthRefreshToken(), typeInfo);
            }
        }
    }
}