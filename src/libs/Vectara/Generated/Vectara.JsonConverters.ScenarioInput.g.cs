#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Vectara.JsonConverters
{
    /// <inheritdoc />
    public class ScenarioInputJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vectara.ScenarioInput>
    {
        /// <inheritdoc />
        public override global::Vectara.ScenarioInput Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioInputDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioInputDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.ScenarioInputDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Vectara.ScenarioExactInput? exact = default;
            if (discriminator?.Type == global::Vectara.ScenarioInputDiscriminatorType.Exact)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioExactInput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioExactInput> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.ScenarioExactInput)}");
                exact = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.ScenarioSimulatedInput? simulated = default;
            if (discriminator?.Type == global::Vectara.ScenarioInputDiscriminatorType.Simulated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioSimulatedInput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioSimulatedInput> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.ScenarioSimulatedInput)}");
                simulated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Vectara.ScenarioInput(
                discriminator?.Type,
                exact,

                simulated
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vectara.ScenarioInput value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsExact)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioExactInput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioExactInput> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.ScenarioExactInput).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExact(), typeInfo);
            }
            else if (value.IsSimulated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioSimulatedInput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioSimulatedInput> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.ScenarioSimulatedInput).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSimulated(), typeInfo);
            }
        }
    }
}