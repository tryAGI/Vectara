#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Vectara.JsonConverters
{
    /// <inheritdoc />
    public class SessionFilterJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vectara.SessionFilter>
    {
        /// <inheritdoc />
        public override global::Vectara.SessionFilter Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.SessionFilterDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.SessionFilterDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.SessionFilterDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Vectara.KeysFilter? keys = default;
            if (discriminator?.Type == global::Vectara.SessionFilterDiscriminatorType.Keys)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.KeysFilter), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.KeysFilter> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.KeysFilter)}");
                keys = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.MetadataFilter? metadata = default;
            if (discriminator?.Type == global::Vectara.SessionFilterDiscriminatorType.Metadata)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.MetadataFilter), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.MetadataFilter> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.MetadataFilter)}");
                metadata = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.DateFilter? date = default;
            if (discriminator?.Type == global::Vectara.SessionFilterDiscriminatorType.Date)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.DateFilter), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.DateFilter> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.DateFilter)}");
                date = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Vectara.SessionFilter(
                discriminator?.Type,
                keys,

                metadata,

                date
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vectara.SessionFilter value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsKeys)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.KeysFilter), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.KeysFilter?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.KeysFilter).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickKeys(), typeInfo);
            }
            else if (value.IsMetadata)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.MetadataFilter), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.MetadataFilter?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.MetadataFilter).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMetadata(), typeInfo);
            }
            else if (value.IsDate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.DateFilter), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.DateFilter?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.DateFilter).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickDate(), typeInfo);
            }
        }
    }
}