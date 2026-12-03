#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// Source configuration for partial updates. Only provided fields are changed. Credentials are optional.
    /// </summary>
    public readonly partial struct UpdatePipelineSource : global::System.IEquatable<UpdatePipelineSource>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Vectara.UpdatePipelineSourceDiscriminatorType? Type { get; }

        /// <summary>
        /// Partial update for SharePoint source configuration. Only provided fields are merged. A<br/>
        /// provided `source_record_metadata` is replaced as a whole.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.UpdateSharepointSourceConfiguration? Sharepoint { get; init; }
#else
        public global::Vectara.UpdateSharepointSourceConfiguration? Sharepoint { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Sharepoint))]
#endif
        public bool IsSharepoint => Sharepoint != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSharepoint(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.UpdateSharepointSourceConfiguration? value)
        {
            value = Sharepoint;
            return IsSharepoint;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.UpdateSharepointSourceConfiguration PickSharepoint() => Sharepoint is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Sharepoint' but the value was {ToString()}.");

        /// <summary>
        /// Partial update for S3 source configuration. Only provided fields are merged. A provided<br/>
        /// `source_record_metadata` is replaced as a whole.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.UpdateS3SourceConfiguration? S3 { get; init; }
#else
        public global::Vectara.UpdateS3SourceConfiguration? S3 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(S3))]
#endif
        public bool IsS3 => S3 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickS3(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.UpdateS3SourceConfiguration? value)
        {
            value = S3;
            return IsS3;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.UpdateS3SourceConfiguration PickS3() => S3 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'S3' but the value was {ToString()}.");

        /// <summary>
        /// Partial update for Google Drive source configuration. Only provided fields are merged.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.UpdateGoogleDriveSourceConfiguration? GoogleDrive { get; init; }
#else
        public global::Vectara.UpdateGoogleDriveSourceConfiguration? GoogleDrive { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GoogleDrive))]
#endif
        public bool IsGoogleDrive => GoogleDrive != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGoogleDrive(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.UpdateGoogleDriveSourceConfiguration? value)
        {
            value = GoogleDrive;
            return IsGoogleDrive;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.UpdateGoogleDriveSourceConfiguration PickGoogleDrive() => GoogleDrive is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GoogleDrive' but the value was {ToString()}.");

        /// <summary>
        /// Partial update for Box source configuration. Only provided fields are merged.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.UpdateBoxSourceConfiguration? Box { get; init; }
#else
        public global::Vectara.UpdateBoxSourceConfiguration? Box { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Box))]
#endif
        public bool IsBox => Box != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBox(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.UpdateBoxSourceConfiguration? value)
        {
            value = Box;
            return IsBox;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.UpdateBoxSourceConfiguration PickBox() => Box is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Box' but the value was {ToString()}.");

        /// <summary>
        /// Partial update for Wolken source configuration. Only provided fields are merged.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.UpdateWolkenKbSourceConfiguration? WolkenKb { get; init; }
#else
        public global::Vectara.UpdateWolkenKbSourceConfiguration? WolkenKb { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WolkenKb))]
#endif
        public bool IsWolkenKb => WolkenKb != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWolkenKb(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.UpdateWolkenKbSourceConfiguration? value)
        {
            value = WolkenKb;
            return IsWolkenKb;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.UpdateWolkenKbSourceConfiguration PickWolkenKb() => WolkenKb is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WolkenKb' but the value was {ToString()}.");

        /// <summary>
        /// Partial update for Wolken forms source configuration. Only provided fields are merged.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.UpdateWolkenFormsSourceConfiguration? WolkenForms { get; init; }
#else
        public global::Vectara.UpdateWolkenFormsSourceConfiguration? WolkenForms { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WolkenForms))]
#endif
        public bool IsWolkenForms => WolkenForms != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWolkenForms(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.UpdateWolkenFormsSourceConfiguration? value)
        {
            value = WolkenForms;
            return IsWolkenForms;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.UpdateWolkenFormsSourceConfiguration PickWolkenForms() => WolkenForms is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WolkenForms' but the value was {ToString()}.");

        /// <summary>
        /// Partial update for Wolken tickets source configuration. Only provided fields are merged.<br/>
        /// An update cannot return `backfill_window` or `note_response_type_ids` to its unset state.<br/>
        /// A `null` value for either is accepted and ignored, keeping the stored value, and an empty<br/>
        /// `note_response_type_ids` is not a reset but the distinct no-notes state. To unset either<br/>
        /// field, replace the pipeline with `PUT /v2/pipelines/{pipeline_key}` using a configuration<br/>
        /// that omits it.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.UpdateWolkenTicketsSourceConfiguration? WolkenTickets { get; init; }
#else
        public global::Vectara.UpdateWolkenTicketsSourceConfiguration? WolkenTickets { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WolkenTickets))]
#endif
        public bool IsWolkenTickets => WolkenTickets != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWolkenTickets(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.UpdateWolkenTicketsSourceConfiguration? value)
        {
            value = WolkenTickets;
            return IsWolkenTickets;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.UpdateWolkenTicketsSourceConfiguration PickWolkenTickets() => WolkenTickets is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WolkenTickets' but the value was {ToString()}.");

        /// <summary>
        /// Partial update for Confluence source configuration. Only provided fields are merged.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.UpdateConfluenceSourceConfiguration? Confluence { get; init; }
#else
        public global::Vectara.UpdateConfluenceSourceConfiguration? Confluence { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Confluence))]
#endif
        public bool IsConfluence => Confluence != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickConfluence(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.UpdateConfluenceSourceConfiguration? value)
        {
            value = Confluence;
            return IsConfluence;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.UpdateConfluenceSourceConfiguration PickConfluence() => Confluence is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Confluence' but the value was {ToString()}.");

        /// <summary>
        /// Partial update for Fluid Topics source configuration. Only provided fields are merged.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.UpdateFluidtopicsSourceConfiguration? Fluidtopics { get; init; }
#else
        public global::Vectara.UpdateFluidtopicsSourceConfiguration? Fluidtopics { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Fluidtopics))]
#endif
        public bool IsFluidtopics => Fluidtopics != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFluidtopics(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.UpdateFluidtopicsSourceConfiguration? value)
        {
            value = Fluidtopics;
            return IsFluidtopics;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.UpdateFluidtopicsSourceConfiguration PickFluidtopics() => Fluidtopics is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Fluidtopics' but the value was {ToString()}.");

        /// <summary>
        /// Partial update for SCIM source configuration. Only provided fields are merged.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.UpdateScimSourceConfiguration? Scim { get; init; }
#else
        public global::Vectara.UpdateScimSourceConfiguration? Scim { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Scim))]
#endif
        public bool IsScim => Scim != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickScim(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.UpdateScimSourceConfiguration? value)
        {
            value = Scim;
            return IsScim;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.UpdateScimSourceConfiguration PickScim() => Scim is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Scim' but the value was {ToString()}.");

        /// <summary>
        /// Partial update for Docebo source configuration. Only provided fields are merged.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.UpdateDoceboSourceConfiguration? Docebo { get; init; }
#else
        public global::Vectara.UpdateDoceboSourceConfiguration? Docebo { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Docebo))]
#endif
        public bool IsDocebo => Docebo != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDocebo(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.UpdateDoceboSourceConfiguration? value)
        {
            value = Docebo;
            return IsDocebo;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.UpdateDoceboSourceConfiguration PickDocebo() => Docebo is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Docebo' but the value was {ToString()}.");

        /// <summary>
        /// Partial update for Google Sites source configuration. Only provided fields are merged. A<br/>
        /// provided `auth` replaces the stored credential as a whole, so rotating a secret resends<br/>
        /// every field of `auth`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.UpdateGoogleSitesSourceConfiguration? GoogleSites { get; init; }
#else
        public global::Vectara.UpdateGoogleSitesSourceConfiguration? GoogleSites { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GoogleSites))]
#endif
        public bool IsGoogleSites => GoogleSites != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGoogleSites(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.UpdateGoogleSitesSourceConfiguration? value)
        {
            value = GoogleSites;
            return IsGoogleSites;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.UpdateGoogleSitesSourceConfiguration PickGoogleSites() => GoogleSites is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GoogleSites' but the value was {ToString()}.");

        /// <summary>
        /// Partial update for a `web` source configuration. Top-level fields are merged into the existing<br/>
        /// configuration. A provided `pages_source` or `source_record_metadata` replaces that entire<br/>
        /// object. Switching modes or changing per-mode fields requires a complete `pages_source` object.<br/>
        /// A provided `source_record_metadata` must carry every value you want to keep.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.UpdateWebSourceConfiguration? Web { get; init; }
#else
        public global::Vectara.UpdateWebSourceConfiguration? Web { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Web))]
#endif
        public bool IsWeb => Web != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWeb(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.UpdateWebSourceConfiguration? value)
        {
            value = Web;
            return IsWeb;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.UpdateWebSourceConfiguration PickWeb() => Web is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Web' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdatePipelineSource(global::Vectara.UpdateSharepointSourceConfiguration value) => new UpdatePipelineSource((global::Vectara.UpdateSharepointSourceConfiguration?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.UpdateSharepointSourceConfiguration?(UpdatePipelineSource @this) => @this.Sharepoint;

        /// <summary>
        ///
        /// </summary>
        public UpdatePipelineSource(global::Vectara.UpdateSharepointSourceConfiguration? value)
        {
            Sharepoint = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdatePipelineSource FromSharepoint(global::Vectara.UpdateSharepointSourceConfiguration? value) => new UpdatePipelineSource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdatePipelineSource(global::Vectara.UpdateS3SourceConfiguration value) => new UpdatePipelineSource((global::Vectara.UpdateS3SourceConfiguration?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.UpdateS3SourceConfiguration?(UpdatePipelineSource @this) => @this.S3;

        /// <summary>
        ///
        /// </summary>
        public UpdatePipelineSource(global::Vectara.UpdateS3SourceConfiguration? value)
        {
            S3 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdatePipelineSource FromS3(global::Vectara.UpdateS3SourceConfiguration? value) => new UpdatePipelineSource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdatePipelineSource(global::Vectara.UpdateGoogleDriveSourceConfiguration value) => new UpdatePipelineSource((global::Vectara.UpdateGoogleDriveSourceConfiguration?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.UpdateGoogleDriveSourceConfiguration?(UpdatePipelineSource @this) => @this.GoogleDrive;

        /// <summary>
        ///
        /// </summary>
        public UpdatePipelineSource(global::Vectara.UpdateGoogleDriveSourceConfiguration? value)
        {
            GoogleDrive = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdatePipelineSource FromGoogleDrive(global::Vectara.UpdateGoogleDriveSourceConfiguration? value) => new UpdatePipelineSource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdatePipelineSource(global::Vectara.UpdateBoxSourceConfiguration value) => new UpdatePipelineSource((global::Vectara.UpdateBoxSourceConfiguration?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.UpdateBoxSourceConfiguration?(UpdatePipelineSource @this) => @this.Box;

        /// <summary>
        ///
        /// </summary>
        public UpdatePipelineSource(global::Vectara.UpdateBoxSourceConfiguration? value)
        {
            Box = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdatePipelineSource FromBox(global::Vectara.UpdateBoxSourceConfiguration? value) => new UpdatePipelineSource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdatePipelineSource(global::Vectara.UpdateWolkenKbSourceConfiguration value) => new UpdatePipelineSource((global::Vectara.UpdateWolkenKbSourceConfiguration?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.UpdateWolkenKbSourceConfiguration?(UpdatePipelineSource @this) => @this.WolkenKb;

        /// <summary>
        ///
        /// </summary>
        public UpdatePipelineSource(global::Vectara.UpdateWolkenKbSourceConfiguration? value)
        {
            WolkenKb = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdatePipelineSource FromWolkenKb(global::Vectara.UpdateWolkenKbSourceConfiguration? value) => new UpdatePipelineSource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdatePipelineSource(global::Vectara.UpdateWolkenFormsSourceConfiguration value) => new UpdatePipelineSource((global::Vectara.UpdateWolkenFormsSourceConfiguration?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.UpdateWolkenFormsSourceConfiguration?(UpdatePipelineSource @this) => @this.WolkenForms;

        /// <summary>
        ///
        /// </summary>
        public UpdatePipelineSource(global::Vectara.UpdateWolkenFormsSourceConfiguration? value)
        {
            WolkenForms = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdatePipelineSource FromWolkenForms(global::Vectara.UpdateWolkenFormsSourceConfiguration? value) => new UpdatePipelineSource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdatePipelineSource(global::Vectara.UpdateWolkenTicketsSourceConfiguration value) => new UpdatePipelineSource((global::Vectara.UpdateWolkenTicketsSourceConfiguration?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.UpdateWolkenTicketsSourceConfiguration?(UpdatePipelineSource @this) => @this.WolkenTickets;

        /// <summary>
        ///
        /// </summary>
        public UpdatePipelineSource(global::Vectara.UpdateWolkenTicketsSourceConfiguration? value)
        {
            WolkenTickets = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdatePipelineSource FromWolkenTickets(global::Vectara.UpdateWolkenTicketsSourceConfiguration? value) => new UpdatePipelineSource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdatePipelineSource(global::Vectara.UpdateConfluenceSourceConfiguration value) => new UpdatePipelineSource((global::Vectara.UpdateConfluenceSourceConfiguration?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.UpdateConfluenceSourceConfiguration?(UpdatePipelineSource @this) => @this.Confluence;

        /// <summary>
        ///
        /// </summary>
        public UpdatePipelineSource(global::Vectara.UpdateConfluenceSourceConfiguration? value)
        {
            Confluence = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdatePipelineSource FromConfluence(global::Vectara.UpdateConfluenceSourceConfiguration? value) => new UpdatePipelineSource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdatePipelineSource(global::Vectara.UpdateFluidtopicsSourceConfiguration value) => new UpdatePipelineSource((global::Vectara.UpdateFluidtopicsSourceConfiguration?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.UpdateFluidtopicsSourceConfiguration?(UpdatePipelineSource @this) => @this.Fluidtopics;

        /// <summary>
        ///
        /// </summary>
        public UpdatePipelineSource(global::Vectara.UpdateFluidtopicsSourceConfiguration? value)
        {
            Fluidtopics = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdatePipelineSource FromFluidtopics(global::Vectara.UpdateFluidtopicsSourceConfiguration? value) => new UpdatePipelineSource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdatePipelineSource(global::Vectara.UpdateScimSourceConfiguration value) => new UpdatePipelineSource((global::Vectara.UpdateScimSourceConfiguration?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.UpdateScimSourceConfiguration?(UpdatePipelineSource @this) => @this.Scim;

        /// <summary>
        ///
        /// </summary>
        public UpdatePipelineSource(global::Vectara.UpdateScimSourceConfiguration? value)
        {
            Scim = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdatePipelineSource FromScim(global::Vectara.UpdateScimSourceConfiguration? value) => new UpdatePipelineSource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdatePipelineSource(global::Vectara.UpdateDoceboSourceConfiguration value) => new UpdatePipelineSource((global::Vectara.UpdateDoceboSourceConfiguration?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.UpdateDoceboSourceConfiguration?(UpdatePipelineSource @this) => @this.Docebo;

        /// <summary>
        ///
        /// </summary>
        public UpdatePipelineSource(global::Vectara.UpdateDoceboSourceConfiguration? value)
        {
            Docebo = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdatePipelineSource FromDocebo(global::Vectara.UpdateDoceboSourceConfiguration? value) => new UpdatePipelineSource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdatePipelineSource(global::Vectara.UpdateGoogleSitesSourceConfiguration value) => new UpdatePipelineSource((global::Vectara.UpdateGoogleSitesSourceConfiguration?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.UpdateGoogleSitesSourceConfiguration?(UpdatePipelineSource @this) => @this.GoogleSites;

        /// <summary>
        ///
        /// </summary>
        public UpdatePipelineSource(global::Vectara.UpdateGoogleSitesSourceConfiguration? value)
        {
            GoogleSites = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdatePipelineSource FromGoogleSites(global::Vectara.UpdateGoogleSitesSourceConfiguration? value) => new UpdatePipelineSource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdatePipelineSource(global::Vectara.UpdateWebSourceConfiguration value) => new UpdatePipelineSource((global::Vectara.UpdateWebSourceConfiguration?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.UpdateWebSourceConfiguration?(UpdatePipelineSource @this) => @this.Web;

        /// <summary>
        ///
        /// </summary>
        public UpdatePipelineSource(global::Vectara.UpdateWebSourceConfiguration? value)
        {
            Web = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdatePipelineSource FromWeb(global::Vectara.UpdateWebSourceConfiguration? value) => new UpdatePipelineSource(value);

        /// <summary>
        ///
        /// </summary>
        public UpdatePipelineSource(
            global::Vectara.UpdatePipelineSourceDiscriminatorType? type,
            global::Vectara.UpdateSharepointSourceConfiguration? sharepoint,
            global::Vectara.UpdateS3SourceConfiguration? s3,
            global::Vectara.UpdateGoogleDriveSourceConfiguration? googleDrive,
            global::Vectara.UpdateBoxSourceConfiguration? box,
            global::Vectara.UpdateWolkenKbSourceConfiguration? wolkenKb,
            global::Vectara.UpdateWolkenFormsSourceConfiguration? wolkenForms,
            global::Vectara.UpdateWolkenTicketsSourceConfiguration? wolkenTickets,
            global::Vectara.UpdateConfluenceSourceConfiguration? confluence,
            global::Vectara.UpdateFluidtopicsSourceConfiguration? fluidtopics,
            global::Vectara.UpdateScimSourceConfiguration? scim,
            global::Vectara.UpdateDoceboSourceConfiguration? docebo,
            global::Vectara.UpdateGoogleSitesSourceConfiguration? googleSites,
            global::Vectara.UpdateWebSourceConfiguration? web
            )
        {
            Type = type;

            Sharepoint = sharepoint;
            S3 = s3;
            GoogleDrive = googleDrive;
            Box = box;
            WolkenKb = wolkenKb;
            WolkenForms = wolkenForms;
            WolkenTickets = wolkenTickets;
            Confluence = confluence;
            Fluidtopics = fluidtopics;
            Scim = scim;
            Docebo = docebo;
            GoogleSites = googleSites;
            Web = web;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Web as object ??
            GoogleSites as object ??
            Docebo as object ??
            Scim as object ??
            Fluidtopics as object ??
            Confluence as object ??
            WolkenTickets as object ??
            WolkenForms as object ??
            WolkenKb as object ??
            Box as object ??
            GoogleDrive as object ??
            S3 as object ??
            Sharepoint as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Sharepoint?.ToString() ??
            S3?.ToString() ??
            GoogleDrive?.ToString() ??
            Box?.ToString() ??
            WolkenKb?.ToString() ??
            WolkenForms?.ToString() ??
            WolkenTickets?.ToString() ??
            Confluence?.ToString() ??
            Fluidtopics?.ToString() ??
            Scim?.ToString() ??
            Docebo?.ToString() ??
            GoogleSites?.ToString() ??
            Web?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSharepoint && !IsS3 && !IsGoogleDrive && !IsBox && !IsWolkenKb && !IsWolkenForms && !IsWolkenTickets && !IsConfluence && !IsFluidtopics && !IsScim && !IsDocebo && !IsGoogleSites && !IsWeb || !IsSharepoint && IsS3 && !IsGoogleDrive && !IsBox && !IsWolkenKb && !IsWolkenForms && !IsWolkenTickets && !IsConfluence && !IsFluidtopics && !IsScim && !IsDocebo && !IsGoogleSites && !IsWeb || !IsSharepoint && !IsS3 && IsGoogleDrive && !IsBox && !IsWolkenKb && !IsWolkenForms && !IsWolkenTickets && !IsConfluence && !IsFluidtopics && !IsScim && !IsDocebo && !IsGoogleSites && !IsWeb || !IsSharepoint && !IsS3 && !IsGoogleDrive && IsBox && !IsWolkenKb && !IsWolkenForms && !IsWolkenTickets && !IsConfluence && !IsFluidtopics && !IsScim && !IsDocebo && !IsGoogleSites && !IsWeb || !IsSharepoint && !IsS3 && !IsGoogleDrive && !IsBox && IsWolkenKb && !IsWolkenForms && !IsWolkenTickets && !IsConfluence && !IsFluidtopics && !IsScim && !IsDocebo && !IsGoogleSites && !IsWeb || !IsSharepoint && !IsS3 && !IsGoogleDrive && !IsBox && !IsWolkenKb && IsWolkenForms && !IsWolkenTickets && !IsConfluence && !IsFluidtopics && !IsScim && !IsDocebo && !IsGoogleSites && !IsWeb || !IsSharepoint && !IsS3 && !IsGoogleDrive && !IsBox && !IsWolkenKb && !IsWolkenForms && IsWolkenTickets && !IsConfluence && !IsFluidtopics && !IsScim && !IsDocebo && !IsGoogleSites && !IsWeb || !IsSharepoint && !IsS3 && !IsGoogleDrive && !IsBox && !IsWolkenKb && !IsWolkenForms && !IsWolkenTickets && IsConfluence && !IsFluidtopics && !IsScim && !IsDocebo && !IsGoogleSites && !IsWeb || !IsSharepoint && !IsS3 && !IsGoogleDrive && !IsBox && !IsWolkenKb && !IsWolkenForms && !IsWolkenTickets && !IsConfluence && IsFluidtopics && !IsScim && !IsDocebo && !IsGoogleSites && !IsWeb || !IsSharepoint && !IsS3 && !IsGoogleDrive && !IsBox && !IsWolkenKb && !IsWolkenForms && !IsWolkenTickets && !IsConfluence && !IsFluidtopics && IsScim && !IsDocebo && !IsGoogleSites && !IsWeb || !IsSharepoint && !IsS3 && !IsGoogleDrive && !IsBox && !IsWolkenKb && !IsWolkenForms && !IsWolkenTickets && !IsConfluence && !IsFluidtopics && !IsScim && IsDocebo && !IsGoogleSites && !IsWeb || !IsSharepoint && !IsS3 && !IsGoogleDrive && !IsBox && !IsWolkenKb && !IsWolkenForms && !IsWolkenTickets && !IsConfluence && !IsFluidtopics && !IsScim && !IsDocebo && IsGoogleSites && !IsWeb || !IsSharepoint && !IsS3 && !IsGoogleDrive && !IsBox && !IsWolkenKb && !IsWolkenForms && !IsWolkenTickets && !IsConfluence && !IsFluidtopics && !IsScim && !IsDocebo && !IsGoogleSites && IsWeb;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.UpdateSharepointSourceConfiguration?, TResult>? sharepoint = null,
            global::System.Func<global::Vectara.UpdateS3SourceConfiguration?, TResult>? s3 = null,
            global::System.Func<global::Vectara.UpdateGoogleDriveSourceConfiguration?, TResult>? googleDrive = null,
            global::System.Func<global::Vectara.UpdateBoxSourceConfiguration?, TResult>? box = null,
            global::System.Func<global::Vectara.UpdateWolkenKbSourceConfiguration?, TResult>? wolkenKb = null,
            global::System.Func<global::Vectara.UpdateWolkenFormsSourceConfiguration?, TResult>? wolkenForms = null,
            global::System.Func<global::Vectara.UpdateWolkenTicketsSourceConfiguration?, TResult>? wolkenTickets = null,
            global::System.Func<global::Vectara.UpdateConfluenceSourceConfiguration?, TResult>? confluence = null,
            global::System.Func<global::Vectara.UpdateFluidtopicsSourceConfiguration?, TResult>? fluidtopics = null,
            global::System.Func<global::Vectara.UpdateScimSourceConfiguration?, TResult>? scim = null,
            global::System.Func<global::Vectara.UpdateDoceboSourceConfiguration?, TResult>? docebo = null,
            global::System.Func<global::Vectara.UpdateGoogleSitesSourceConfiguration?, TResult>? googleSites = null,
            global::System.Func<global::Vectara.UpdateWebSourceConfiguration?, TResult>? web = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Sharepoint is { } __value0 && sharepoint != null)
            {
                return sharepoint(__value0);
            }
            else if (S3 is { } __value1 && s3 != null)
            {
                return s3(__value1);
            }
            else if (GoogleDrive is { } __value2 && googleDrive != null)
            {
                return googleDrive(__value2);
            }
            else if (Box is { } __value3 && box != null)
            {
                return box(__value3);
            }
            else if (WolkenKb is { } __value4 && wolkenKb != null)
            {
                return wolkenKb(__value4);
            }
            else if (WolkenForms is { } __value5 && wolkenForms != null)
            {
                return wolkenForms(__value5);
            }
            else if (WolkenTickets is { } __value6 && wolkenTickets != null)
            {
                return wolkenTickets(__value6);
            }
            else if (Confluence is { } __value7 && confluence != null)
            {
                return confluence(__value7);
            }
            else if (Fluidtopics is { } __value8 && fluidtopics != null)
            {
                return fluidtopics(__value8);
            }
            else if (Scim is { } __value9 && scim != null)
            {
                return scim(__value9);
            }
            else if (Docebo is { } __value10 && docebo != null)
            {
                return docebo(__value10);
            }
            else if (GoogleSites is { } __value11 && googleSites != null)
            {
                return googleSites(__value11);
            }
            else if (Web is { } __value12 && web != null)
            {
                return web(__value12);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.UpdateSharepointSourceConfiguration?>? sharepoint = null,

            global::System.Action<global::Vectara.UpdateS3SourceConfiguration?>? s3 = null,

            global::System.Action<global::Vectara.UpdateGoogleDriveSourceConfiguration?>? googleDrive = null,

            global::System.Action<global::Vectara.UpdateBoxSourceConfiguration?>? box = null,

            global::System.Action<global::Vectara.UpdateWolkenKbSourceConfiguration?>? wolkenKb = null,

            global::System.Action<global::Vectara.UpdateWolkenFormsSourceConfiguration?>? wolkenForms = null,

            global::System.Action<global::Vectara.UpdateWolkenTicketsSourceConfiguration?>? wolkenTickets = null,

            global::System.Action<global::Vectara.UpdateConfluenceSourceConfiguration?>? confluence = null,

            global::System.Action<global::Vectara.UpdateFluidtopicsSourceConfiguration?>? fluidtopics = null,

            global::System.Action<global::Vectara.UpdateScimSourceConfiguration?>? scim = null,

            global::System.Action<global::Vectara.UpdateDoceboSourceConfiguration?>? docebo = null,

            global::System.Action<global::Vectara.UpdateGoogleSitesSourceConfiguration?>? googleSites = null,

            global::System.Action<global::Vectara.UpdateWebSourceConfiguration?>? web = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Sharepoint is { } __value0)
            {
                sharepoint?.Invoke(__value0);
            }
            else if (S3 is { } __value1)
            {
                s3?.Invoke(__value1);
            }
            else if (GoogleDrive is { } __value2)
            {
                googleDrive?.Invoke(__value2);
            }
            else if (Box is { } __value3)
            {
                box?.Invoke(__value3);
            }
            else if (WolkenKb is { } __value4)
            {
                wolkenKb?.Invoke(__value4);
            }
            else if (WolkenForms is { } __value5)
            {
                wolkenForms?.Invoke(__value5);
            }
            else if (WolkenTickets is { } __value6)
            {
                wolkenTickets?.Invoke(__value6);
            }
            else if (Confluence is { } __value7)
            {
                confluence?.Invoke(__value7);
            }
            else if (Fluidtopics is { } __value8)
            {
                fluidtopics?.Invoke(__value8);
            }
            else if (Scim is { } __value9)
            {
                scim?.Invoke(__value9);
            }
            else if (Docebo is { } __value10)
            {
                docebo?.Invoke(__value10);
            }
            else if (GoogleSites is { } __value11)
            {
                googleSites?.Invoke(__value11);
            }
            else if (Web is { } __value12)
            {
                web?.Invoke(__value12);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.UpdateSharepointSourceConfiguration?>? sharepoint = null,
            global::System.Action<global::Vectara.UpdateS3SourceConfiguration?>? s3 = null,
            global::System.Action<global::Vectara.UpdateGoogleDriveSourceConfiguration?>? googleDrive = null,
            global::System.Action<global::Vectara.UpdateBoxSourceConfiguration?>? box = null,
            global::System.Action<global::Vectara.UpdateWolkenKbSourceConfiguration?>? wolkenKb = null,
            global::System.Action<global::Vectara.UpdateWolkenFormsSourceConfiguration?>? wolkenForms = null,
            global::System.Action<global::Vectara.UpdateWolkenTicketsSourceConfiguration?>? wolkenTickets = null,
            global::System.Action<global::Vectara.UpdateConfluenceSourceConfiguration?>? confluence = null,
            global::System.Action<global::Vectara.UpdateFluidtopicsSourceConfiguration?>? fluidtopics = null,
            global::System.Action<global::Vectara.UpdateScimSourceConfiguration?>? scim = null,
            global::System.Action<global::Vectara.UpdateDoceboSourceConfiguration?>? docebo = null,
            global::System.Action<global::Vectara.UpdateGoogleSitesSourceConfiguration?>? googleSites = null,
            global::System.Action<global::Vectara.UpdateWebSourceConfiguration?>? web = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Sharepoint is { } __value0)
            {
                sharepoint?.Invoke(__value0);
            }
            else if (S3 is { } __value1)
            {
                s3?.Invoke(__value1);
            }
            else if (GoogleDrive is { } __value2)
            {
                googleDrive?.Invoke(__value2);
            }
            else if (Box is { } __value3)
            {
                box?.Invoke(__value3);
            }
            else if (WolkenKb is { } __value4)
            {
                wolkenKb?.Invoke(__value4);
            }
            else if (WolkenForms is { } __value5)
            {
                wolkenForms?.Invoke(__value5);
            }
            else if (WolkenTickets is { } __value6)
            {
                wolkenTickets?.Invoke(__value6);
            }
            else if (Confluence is { } __value7)
            {
                confluence?.Invoke(__value7);
            }
            else if (Fluidtopics is { } __value8)
            {
                fluidtopics?.Invoke(__value8);
            }
            else if (Scim is { } __value9)
            {
                scim?.Invoke(__value9);
            }
            else if (Docebo is { } __value10)
            {
                docebo?.Invoke(__value10);
            }
            else if (GoogleSites is { } __value11)
            {
                googleSites?.Invoke(__value11);
            }
            else if (Web is { } __value12)
            {
                web?.Invoke(__value12);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Sharepoint,
                typeof(global::Vectara.UpdateSharepointSourceConfiguration),
                S3,
                typeof(global::Vectara.UpdateS3SourceConfiguration),
                GoogleDrive,
                typeof(global::Vectara.UpdateGoogleDriveSourceConfiguration),
                Box,
                typeof(global::Vectara.UpdateBoxSourceConfiguration),
                WolkenKb,
                typeof(global::Vectara.UpdateWolkenKbSourceConfiguration),
                WolkenForms,
                typeof(global::Vectara.UpdateWolkenFormsSourceConfiguration),
                WolkenTickets,
                typeof(global::Vectara.UpdateWolkenTicketsSourceConfiguration),
                Confluence,
                typeof(global::Vectara.UpdateConfluenceSourceConfiguration),
                Fluidtopics,
                typeof(global::Vectara.UpdateFluidtopicsSourceConfiguration),
                Scim,
                typeof(global::Vectara.UpdateScimSourceConfiguration),
                Docebo,
                typeof(global::Vectara.UpdateDoceboSourceConfiguration),
                GoogleSites,
                typeof(global::Vectara.UpdateGoogleSitesSourceConfiguration),
                Web,
                typeof(global::Vectara.UpdateWebSourceConfiguration),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(UpdatePipelineSource other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.UpdateSharepointSourceConfiguration?>.Default.Equals(Sharepoint, other.Sharepoint) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.UpdateS3SourceConfiguration?>.Default.Equals(S3, other.S3) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.UpdateGoogleDriveSourceConfiguration?>.Default.Equals(GoogleDrive, other.GoogleDrive) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.UpdateBoxSourceConfiguration?>.Default.Equals(Box, other.Box) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.UpdateWolkenKbSourceConfiguration?>.Default.Equals(WolkenKb, other.WolkenKb) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.UpdateWolkenFormsSourceConfiguration?>.Default.Equals(WolkenForms, other.WolkenForms) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.UpdateWolkenTicketsSourceConfiguration?>.Default.Equals(WolkenTickets, other.WolkenTickets) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.UpdateConfluenceSourceConfiguration?>.Default.Equals(Confluence, other.Confluence) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.UpdateFluidtopicsSourceConfiguration?>.Default.Equals(Fluidtopics, other.Fluidtopics) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.UpdateScimSourceConfiguration?>.Default.Equals(Scim, other.Scim) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.UpdateDoceboSourceConfiguration?>.Default.Equals(Docebo, other.Docebo) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.UpdateGoogleSitesSourceConfiguration?>.Default.Equals(GoogleSites, other.GoogleSites) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.UpdateWebSourceConfiguration?>.Default.Equals(Web, other.Web)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(UpdatePipelineSource obj1, UpdatePipelineSource obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<UpdatePipelineSource>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(UpdatePipelineSource obj1, UpdatePipelineSource obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is UpdatePipelineSource o && Equals(o);
        }
    }
}
