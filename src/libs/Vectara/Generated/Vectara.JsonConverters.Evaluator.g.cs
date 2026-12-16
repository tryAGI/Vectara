#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Vectara.JsonConverters
{
    /// <inheritdoc />
    public class EvaluatorJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vectara.Evaluator>
    {
        /// <inheritdoc />
        public override global::Vectara.Evaluator Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.EvaluatorDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.EvaluatorDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.EvaluatorDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Vectara.AgentEvaluator? agent = default;
            if (discriminator?.Type == global::Vectara.EvaluatorDiscriminatorType.Agent)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.AgentEvaluator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.AgentEvaluator> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.AgentEvaluator)}");
                agent = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.UserFnEvaluator? userfn = default;
            if (discriminator?.Type == global::Vectara.EvaluatorDiscriminatorType.Userfn)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.UserFnEvaluator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.UserFnEvaluator> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.UserFnEvaluator)}");
                userfn = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Vectara.Evaluator(
                discriminator?.Type,
                agent,

                userfn
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vectara.Evaluator value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsAgent)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.AgentEvaluator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.AgentEvaluator> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.AgentEvaluator).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAgent(), typeInfo);
            }
            else if (value.IsUserfn)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.UserFnEvaluator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.UserFnEvaluator> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.UserFnEvaluator).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickUserfn(), typeInfo);
            }
        }
    }
}