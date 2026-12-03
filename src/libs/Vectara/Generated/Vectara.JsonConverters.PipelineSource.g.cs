#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Vectara.JsonConverters
{
    /// <inheritdoc />
    public class PipelineSourceJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Vectara.PipelineSource>
    {
        /// <inheritdoc />
        public override global::Vectara.PipelineSource Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.PipelineSourceDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.PipelineSourceDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.PipelineSourceDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Vectara.SharepointSourceConfiguration? sharepoint = default;
            if (discriminator?.Type == global::Vectara.PipelineSourceDiscriminatorType.Sharepoint)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.SharepointSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.SharepointSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.SharepointSourceConfiguration)}");
                sharepoint = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.S3SourceConfiguration? s3 = default;
            if (discriminator?.Type == global::Vectara.PipelineSourceDiscriminatorType.S3)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.S3SourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.S3SourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.S3SourceConfiguration)}");
                s3 = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.GoogleDriveSourceConfiguration? googleDrive = default;
            if (discriminator?.Type == global::Vectara.PipelineSourceDiscriminatorType.GoogleDrive)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.GoogleDriveSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.GoogleDriveSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.GoogleDriveSourceConfiguration)}");
                googleDrive = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.BoxSourceConfiguration? box = default;
            if (discriminator?.Type == global::Vectara.PipelineSourceDiscriminatorType.Box)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.BoxSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.BoxSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.BoxSourceConfiguration)}");
                box = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.WolkenKbSourceConfiguration? wolkenKb = default;
            if (discriminator?.Type == global::Vectara.PipelineSourceDiscriminatorType.WolkenKb)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.WolkenKbSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.WolkenKbSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.WolkenKbSourceConfiguration)}");
                wolkenKb = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.WolkenFormsSourceConfiguration? wolkenForms = default;
            if (discriminator?.Type == global::Vectara.PipelineSourceDiscriminatorType.WolkenForms)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.WolkenFormsSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.WolkenFormsSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.WolkenFormsSourceConfiguration)}");
                wolkenForms = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.WolkenTicketsSourceConfiguration? wolkenTickets = default;
            if (discriminator?.Type == global::Vectara.PipelineSourceDiscriminatorType.WolkenTickets)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.WolkenTicketsSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.WolkenTicketsSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.WolkenTicketsSourceConfiguration)}");
                wolkenTickets = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.ConfluenceSourceConfiguration? confluence = default;
            if (discriminator?.Type == global::Vectara.PipelineSourceDiscriminatorType.Confluence)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ConfluenceSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ConfluenceSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.ConfluenceSourceConfiguration)}");
                confluence = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.FluidtopicsSourceConfiguration? fluidtopics = default;
            if (discriminator?.Type == global::Vectara.PipelineSourceDiscriminatorType.Fluidtopics)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.FluidtopicsSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.FluidtopicsSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.FluidtopicsSourceConfiguration)}");
                fluidtopics = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.ScimSourceConfiguration? scim = default;
            if (discriminator?.Type == global::Vectara.PipelineSourceDiscriminatorType.Scim)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScimSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScimSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.ScimSourceConfiguration)}");
                scim = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.DoceboSourceConfiguration? docebo = default;
            if (discriminator?.Type == global::Vectara.PipelineSourceDiscriminatorType.Docebo)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.DoceboSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.DoceboSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.DoceboSourceConfiguration)}");
                docebo = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.GoogleSitesSourceConfiguration? googleSites = default;
            if (discriminator?.Type == global::Vectara.PipelineSourceDiscriminatorType.GoogleSites)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.GoogleSitesSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.GoogleSitesSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.GoogleSitesSourceConfiguration)}");
                googleSites = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Vectara.WebSourceConfiguration? web = default;
            if (discriminator?.Type == global::Vectara.PipelineSourceDiscriminatorType.Web)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.WebSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.WebSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Vectara.WebSourceConfiguration)}");
                web = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Vectara.PipelineSource(
                discriminator?.Type,
                sharepoint,

                s3,

                googleDrive,

                box,

                wolkenKb,

                wolkenForms,

                wolkenTickets,

                confluence,

                fluidtopics,

                scim,

                docebo,

                googleSites,

                web
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Vectara.PipelineSource value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsSharepoint)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.SharepointSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.SharepointSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.SharepointSourceConfiguration).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSharepoint(), typeInfo);
            }
            else if (value.IsS3)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.S3SourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.S3SourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.S3SourceConfiguration).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickS3(), typeInfo);
            }
            else if (value.IsGoogleDrive)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.GoogleDriveSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.GoogleDriveSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.GoogleDriveSourceConfiguration).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGoogleDrive(), typeInfo);
            }
            else if (value.IsBox)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.BoxSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.BoxSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.BoxSourceConfiguration).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickBox(), typeInfo);
            }
            else if (value.IsWolkenKb)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.WolkenKbSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.WolkenKbSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.WolkenKbSourceConfiguration).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWolkenKb(), typeInfo);
            }
            else if (value.IsWolkenForms)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.WolkenFormsSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.WolkenFormsSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.WolkenFormsSourceConfiguration).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWolkenForms(), typeInfo);
            }
            else if (value.IsWolkenTickets)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.WolkenTicketsSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.WolkenTicketsSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.WolkenTicketsSourceConfiguration).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWolkenTickets(), typeInfo);
            }
            else if (value.IsConfluence)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ConfluenceSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ConfluenceSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.ConfluenceSourceConfiguration).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickConfluence(), typeInfo);
            }
            else if (value.IsFluidtopics)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.FluidtopicsSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.FluidtopicsSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.FluidtopicsSourceConfiguration).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickFluidtopics(), typeInfo);
            }
            else if (value.IsScim)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.ScimSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.ScimSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.ScimSourceConfiguration).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickScim(), typeInfo);
            }
            else if (value.IsDocebo)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.DoceboSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.DoceboSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.DoceboSourceConfiguration).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickDocebo(), typeInfo);
            }
            else if (value.IsGoogleSites)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.GoogleSitesSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.GoogleSitesSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.GoogleSitesSourceConfiguration).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGoogleSites(), typeInfo);
            }
            else if (value.IsWeb)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Vectara.WebSourceConfiguration), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Vectara.WebSourceConfiguration> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Vectara.WebSourceConfiguration).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWeb(), typeInfo);
            }
        }
    }
}