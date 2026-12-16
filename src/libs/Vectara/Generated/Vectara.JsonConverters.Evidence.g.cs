#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Vectara.JsonConverters
{
    /// <inheritdoc />
    public class EvidenceJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vectara.Evidence>
    {
        /// <inheritdoc />
        public override global::Vectara.Evidence Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.EvidenceDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.EvidenceDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.EvidenceDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Vectara.EventEvidence? @event = default;
            if (discriminator?.Type == global::Vectara.EvidenceDiscriminatorType.Event)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.EventEvidence), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.EventEvidence> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.EventEvidence)}");
                @event = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Vectara.Evidence(
                discriminator?.Type,
                @event
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vectara.Evidence value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsEvent)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.EventEvidence), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.EventEvidence?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.EventEvidence).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickEvent(), typeInfo);
            }
        }
    }
}