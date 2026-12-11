#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Vectara.JsonConverters
{
    /// <inheritdoc />
    public class AgentSecretDestinationsJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vectara.AgentSecretDestinations>
    {
        /// <inheritdoc />
        public override global::Vectara.AgentSecretDestinations Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.AgentSecretDestinationsDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.AgentSecretDestinationsDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.AgentSecretDestinationsDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Vectara.AllowedUrlsAgentSecretDestinations? allowedUrls = default;
            if (discriminator?.Type == global::Vectara.AgentSecretDestinationsDiscriminatorType.AllowedUrls)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.AllowedUrlsAgentSecretDestinations), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.AllowedUrlsAgentSecretDestinations> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.AllowedUrlsAgentSecretDestinations)}");
                allowedUrls = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.UnrestrictedAgentSecretDestinations? unrestricted = default;
            if (discriminator?.Type == global::Vectara.AgentSecretDestinationsDiscriminatorType.Unrestricted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.UnrestrictedAgentSecretDestinations), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.UnrestrictedAgentSecretDestinations> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.UnrestrictedAgentSecretDestinations)}");
                unrestricted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Vectara.AgentSecretDestinations(
                discriminator?.Type,
                allowedUrls,

                unrestricted
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vectara.AgentSecretDestinations value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsAllowedUrls)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.AllowedUrlsAgentSecretDestinations), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.AllowedUrlsAgentSecretDestinations?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.AllowedUrlsAgentSecretDestinations).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAllowedUrls(), typeInfo);
            }
            else if (value.IsUnrestricted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.UnrestrictedAgentSecretDestinations), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.UnrestrictedAgentSecretDestinations?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.UnrestrictedAgentSecretDestinations).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickUnrestricted(), typeInfo);
            }
        }
    }
}