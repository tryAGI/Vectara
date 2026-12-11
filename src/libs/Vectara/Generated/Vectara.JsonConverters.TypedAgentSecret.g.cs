#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Vectara.JsonConverters
{
    /// <inheritdoc />
    public class TypedAgentSecretJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vectara.TypedAgentSecret>
    {
        /// <inheritdoc />
        public override global::Vectara.TypedAgentSecret Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.TypedAgentSecretDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.TypedAgentSecretDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.TypedAgentSecretDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Vectara.StaticAgentSecret? @static = default;
            if (discriminator?.Type == global::Vectara.TypedAgentSecretDiscriminatorType.Static)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.StaticAgentSecret), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.StaticAgentSecret> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.StaticAgentSecret)}");
                @static = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.OAuthClientCredentialsAgentSecret? oauthClientCredentials = default;
            if (discriminator?.Type == global::Vectara.TypedAgentSecretDiscriminatorType.OauthClientCredentials)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.OAuthClientCredentialsAgentSecret), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.OAuthClientCredentialsAgentSecret> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.OAuthClientCredentialsAgentSecret)}");
                oauthClientCredentials = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Vectara.TypedAgentSecret(
                discriminator?.Type,
                @static,

                oauthClientCredentials
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vectara.TypedAgentSecret value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsStatic)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.StaticAgentSecret), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.StaticAgentSecret> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.StaticAgentSecret).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickStatic(), typeInfo);
            }
            else if (value.IsOauthClientCredentials)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.OAuthClientCredentialsAgentSecret), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.OAuthClientCredentialsAgentSecret> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.OAuthClientCredentialsAgentSecret).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOauthClientCredentials(), typeInfo);
            }
        }
    }
}