#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Vectara.JsonConverters
{
    /// <inheritdoc />
    public class ScenarioSelectionJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vectara.ScenarioSelection>
    {
        /// <inheritdoc />
        public override global::Vectara.ScenarioSelection Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioSelectionDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioSelectionDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.ScenarioSelectionDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Vectara.ScenarioKeysSelection? keys = default;
            if (discriminator?.Type == global::Vectara.ScenarioSelectionDiscriminatorType.Keys)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioKeysSelection), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioKeysSelection> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.ScenarioKeysSelection)}");
                keys = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.ScenarioMetadataSelection? metadata = default;
            if (discriminator?.Type == global::Vectara.ScenarioSelectionDiscriminatorType.Metadata)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioMetadataSelection), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioMetadataSelection> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.ScenarioMetadataSelection)}");
                metadata = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Vectara.ScenarioSelection(
                discriminator?.Type,
                keys,

                metadata
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vectara.ScenarioSelection value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsKeys)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioKeysSelection), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioKeysSelection?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.ScenarioKeysSelection).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickKeys(), typeInfo);
            }
            else if (value.IsMetadata)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioMetadataSelection), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioMetadataSelection?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.ScenarioMetadataSelection).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMetadata(), typeInfo);
            }
        }
    }
}