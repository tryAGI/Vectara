#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Vectara.JsonConverters
{
    /// <inheritdoc />
    public class ScenarioNextJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vectara.ScenarioNext>
    {
        /// <inheritdoc />
        public override global::Vectara.ScenarioNext Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioNextDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioNextDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.ScenarioNextDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Vectara.ScenarioGoto? @goto = default;
            if (discriminator?.Type == global::Vectara.ScenarioNextDiscriminatorType.Goto)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioGoto), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioGoto> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.ScenarioGoto)}");
                @goto = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.ScenarioStop? stop = default;
            if (discriminator?.Type == global::Vectara.ScenarioNextDiscriminatorType.Stop)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioStop), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioStop> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.ScenarioStop)}");
                stop = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Vectara.ScenarioNext(
                discriminator?.Type,
                @goto,

                stop
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vectara.ScenarioNext value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsGoto)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioGoto), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioGoto> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.ScenarioGoto).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGoto(), typeInfo);
            }
            else if (value.IsStop)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioStop), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioStop> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.ScenarioStop).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickStop(), typeInfo);
            }
        }
    }
}