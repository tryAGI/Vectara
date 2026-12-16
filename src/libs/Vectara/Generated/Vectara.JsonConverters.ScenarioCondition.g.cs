#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Vectara.JsonConverters
{
    /// <inheritdoc />
    public class ScenarioConditionJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vectara.ScenarioCondition>
    {
        /// <inheritdoc />
        public override global::Vectara.ScenarioCondition Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioConditionDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioConditionDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.ScenarioConditionDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Vectara.ScenarioDeterministicCondition? deterministic = default;
            if (discriminator?.Type == global::Vectara.ScenarioConditionDiscriminatorType.Deterministic)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioDeterministicCondition), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioDeterministicCondition> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.ScenarioDeterministicCondition)}");
                deterministic = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.ScenarioSemanticCondition? semantic = default;
            if (discriminator?.Type == global::Vectara.ScenarioConditionDiscriminatorType.Semantic)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioSemanticCondition), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioSemanticCondition> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.ScenarioSemanticCondition)}");
                semantic = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Vectara.ScenarioCondition(
                discriminator?.Type,
                deterministic,

                semantic
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vectara.ScenarioCondition value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsDeterministic)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioDeterministicCondition), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioDeterministicCondition?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.ScenarioDeterministicCondition).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickDeterministic(), typeInfo);
            }
            else if (value.IsSemantic)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScenarioSemanticCondition), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScenarioSemanticCondition?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.ScenarioSemanticCondition).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSemantic(), typeInfo);
            }
        }
    }
}