#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Vectara.JsonConverters
{
    /// <inheritdoc />
    public class OutputJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vectara.Output>
    {
        /// <inheritdoc />
        public override global::Vectara.Output Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.OutputDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.OutputDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.OutputDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Vectara.BinaryOutput? binary = default;
            if (discriminator?.Type == global::Vectara.OutputDiscriminatorType.Binary)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.BinaryOutput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.BinaryOutput> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.BinaryOutput)}");
                binary = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.NumberOutput? number = default;
            if (discriminator?.Type == global::Vectara.OutputDiscriminatorType.Number)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.NumberOutput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.NumberOutput> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.NumberOutput)}");
                number = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.LabelsOutput? labels = default;
            if (discriminator?.Type == global::Vectara.OutputDiscriminatorType.Labels)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.LabelsOutput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.LabelsOutput> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.LabelsOutput)}");
                labels = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Vectara.Output(
                discriminator?.Type,
                binary,

                number,

                labels
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vectara.Output value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsBinary)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.BinaryOutput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.BinaryOutput?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.BinaryOutput).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickBinary(), typeInfo);
            }
            else if (value.IsNumber)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.NumberOutput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.NumberOutput?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.NumberOutput).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickNumber(), typeInfo);
            }
            else if (value.IsLabels)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.LabelsOutput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.LabelsOutput?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.LabelsOutput).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickLabels(), typeInfo);
            }
        }
    }
}