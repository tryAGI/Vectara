
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// An AI agent that can use tools to provide intelligent responses and actions.
    /// </summary>
    public sealed partial class Agent
    {
        /// <summary>
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </summary>
        /// <example>customer_support</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        /// The human-readable name of an agent.<br/>
        /// Example: Customer Support Agent
        /// </summary>
        /// <example>Customer Support Agent</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// A detailed description of the agent's purpose and capabilities.<br/>
        /// Example: An AI agent specialized in handling customer support inquiries using company documentation and support tools.
        /// </summary>
        /// <example>An AI agent specialized in handling customer support inquiries using company documentation and support tools.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// A map of tool configurations available to the agent. The key is the name of the tool configuration and the value is an agent tool configuration.<br/>
        /// Example: {"customer_search":{"type":"corpora_search","argument_override":{"query":"customer support documentation"}}}
        /// </summary>
        /// <example>{"customer_search":{"type":"corpora_search","argument_override":{"query":"customer support documentation"}}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_configurations")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Vectara.AgentToolConfiguration> ToolConfigurations { get; set; }

        /// <summary>
        /// A map of skills available to the agent, keyed by skill name.<br/>
        /// Skills provide specialized instructions that can be invoked during agent execution.<br/>
        /// The skill list (name + description) is shown in the system message; content is loaded on invocation.<br/>
        /// Example: {"code_review":{"description":"Reviews code for best practices and security issues.","content":"When reviewing code, focus on..."}}
        /// </summary>
        /// <example>{"code_review":{"description":"Reviews code for best practices and security issues.","content":"When reviewing code, focus on..."}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("skills")]
        public global::System.Collections.Generic.Dictionary<string, global::Vectara.AgentSkill>? Skills { get; set; }

        /// <summary>
        /// Configuration for the model used in this step, including the model name and arbitrary parameters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.AgentModel Model { get; set; }

        /// <summary>
        /// The entry point step for an agent, with a unique name.<br/>
        /// See AgentStep for full step documentation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("first_step")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.FirstAgentStep FirstStep { get; set; }

        /// <summary>
        /// The name of the agent's entry point step. References a key in the steps map. Matches first_step.name.<br/>
        /// Example: classifier
        /// </summary>
        /// <example>classifier</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("first_step_name")]
        public string? FirstStepName { get; set; }

        /// <summary>
        /// A map of named steps keyed by step name.<br/>
        /// Steps can transition to other steps defined here via next_steps.<br/>
        /// The entry point is the step named by first_step_name.<br/>
        /// Example: {"sales_handler":{"instructions":[{"type":"inline","template":"Handle sales inquiries"}],"output_parser":{"type":"default"}},"support_handler":{"instructions":[{"type":"inline","template":"Handle support requests"}],"output_parser":{"type":"default"}}}
        /// </summary>
        /// <example>{"sales_handler":{"instructions":[{"type":"inline","template":"Handle sales inquiries"}],"output_parser":{"type":"default"}},"support_handler":{"instructions":[{"type":"inline","template":"Handle support requests"}],"output_parser":{"type":"default"}}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("steps")]
        public global::System.Collections.Generic.Dictionary<string, global::Vectara.AgentStep>? Steps { get; set; }

        /// <summary>
        /// Arbitrary metadata associated with the agent for customization and configuration.<br/>
        /// Example: {"department":"customer_service","version":"1.2.0","owner":"support-team"}
        /// </summary>
        /// <example>{"department":"customer_service","version":"1.2.0","owner":"support-team"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Whether the agent is currently enabled and available for use. A disabled agent does no new work: creating a session or a conversation on it, directly or through an alias, returns `403`, and so does an input of type `input_message`, `compact` or `tool_output` sent to one of its sessions. Its scheduled executions fail. An input of type `interrupt`, `notice` or `handover` is still accepted, and the agent, its sessions and their events can still be read.<br/>
        /// Default Value: true<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Enabled { get; set; }

        /// <summary>
        /// Configuration for automatic context compaction.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("compaction")]
        public global::Vectara.CompactionConfig? Compaction { get; set; }

        /// <summary>
        /// Tool calls run at session creation to populate the new session's metadata before the agent's first turn. Each call invokes one of the agent's enrichment-only tool configurations and writes its output into the session metadata. The agent, run conditions, and routing can then read values fetched or computed at session start. Enrichment tools are ordinary entries in the agent's tool_configurations marked enrichment_only, so they are never exposed to the agent's LLM. Enrichment runs for every session the agent creates regardless of trigger, including the API, chat connectors, and schedules. Independent calls run in parallel and a call may consume an earlier call's output. Enrichment is fail-closed: unless a call sets continue_on_error, a failed call aborts session creation and no session is created. The abort status names the failure: 422 for an invalid configuration or a failed transform, 502 for a tool failure, and 504 for a timeout. A jq error raised by the called tool configuration's input_transform or output_transform is a call failure like any other: continue_on_error skips it, and otherwise its message is returned in the error response's messages array.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_enrichment")]
        public global::Vectara.SessionEnrichmentConfig? SessionEnrichment { get; set; }

        /// <summary>
        /// Controls how large tool outputs are kept from overwhelming the agent context window.<br/>
        /// Tool outputs are inspected as they are produced. A small output is always passed through unchanged. A larger output is handled in one of two cases: when the output on its own is big enough to dominate the context, or when adding it to the conversation would leave too little room for the agent to continue. In either case the output is handled according to `mode` — stored as an artifact and replaced with a compact reference, or truncated in place with the head and tail preserved and the middle omitted. When stored as an artifact, the agent is expected to have artifact_read, artifact_grep, or artifact_jq configured so it can retrieve the full content on demand.<br/>
        /// All fields are optional; omitted fields fall back to defaults.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_output_offloading")]
        public global::Vectara.ToolOutputOffloadingConfiguration? ToolOutputOffloading { get; set; }

        /// <summary>
        /// Deprecated alias of `session_description.enabled`. On requests, ignored when `session_description` is also set, and when sent alone it leaves `session_description.deliver_before_turn_end` unchanged. On responses, mirrors `session_description.enabled`.<br/>
        /// Default Value: true<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("generate_session_descriptions")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public bool? GenerateSessionDescriptions { get; set; }

        /// <summary>
        /// Controls how this agent's sessions created without a description get one. Generation sends one additional request to the agent's model, using the text of the input message that triggers it (the first input message with text, or the next one after a failed request), and stores the result on the session. That request consumes tokens. When the response is streamed, the stream also carries a `session_description` event. A description supplied on session create or update is never replaced, and an empty description turns off generation for that session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_description")]
        public global::Vectara.SessionDescriptionConfiguration? SessionDescription { get; set; }

        /// <summary>
        /// Timestamp when the agent was created.<br/>
        /// Example: 2024-01-15T10:30:00Z
        /// </summary>
        /// <example>2024-01-15T10:30:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Timestamp when the agent was last updated.<br/>
        /// Example: 2024-01-16T14:45:00Z
        /// </summary>
        /// <example>2024-01-16T14:45:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        public global::System.DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// The bytes one corpus or agent stores, as of the latest hourly measurement. Absent until it has been measured.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("storage")]
        public global::Vectara.MeasuredStorage? Storage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Agent" /> class.
        /// </summary>
        /// <param name="key">
        /// A unique key that identifies an agent.<br/>
        /// Example: customer_support
        /// </param>
        /// <param name="name">
        /// The human-readable name of an agent.<br/>
        /// Example: Customer Support Agent
        /// </param>
        /// <param name="toolConfigurations">
        /// A map of tool configurations available to the agent. The key is the name of the tool configuration and the value is an agent tool configuration.<br/>
        /// Example: {"customer_search":{"type":"corpora_search","argument_override":{"query":"customer support documentation"}}}
        /// </param>
        /// <param name="model">
        /// Configuration for the model used in this step, including the model name and arbitrary parameters.
        /// </param>
        /// <param name="firstStep">
        /// The entry point step for an agent, with a unique name.<br/>
        /// See AgentStep for full step documentation.
        /// </param>
        /// <param name="enabled">
        /// Whether the agent is currently enabled and available for use. A disabled agent does no new work: creating a session or a conversation on it, directly or through an alias, returns `403`, and so does an input of type `input_message`, `compact` or `tool_output` sent to one of its sessions. Its scheduled executions fail. An input of type `interrupt`, `notice` or `handover` is still accepted, and the agent, its sessions and their events can still be read.<br/>
        /// Default Value: true<br/>
        /// Example: true
        /// </param>
        /// <param name="description">
        /// A detailed description of the agent's purpose and capabilities.<br/>
        /// Example: An AI agent specialized in handling customer support inquiries using company documentation and support tools.
        /// </param>
        /// <param name="skills">
        /// A map of skills available to the agent, keyed by skill name.<br/>
        /// Skills provide specialized instructions that can be invoked during agent execution.<br/>
        /// The skill list (name + description) is shown in the system message; content is loaded on invocation.<br/>
        /// Example: {"code_review":{"description":"Reviews code for best practices and security issues.","content":"When reviewing code, focus on..."}}
        /// </param>
        /// <param name="firstStepName">
        /// The name of the agent's entry point step. References a key in the steps map. Matches first_step.name.<br/>
        /// Example: classifier
        /// </param>
        /// <param name="steps">
        /// A map of named steps keyed by step name.<br/>
        /// Steps can transition to other steps defined here via next_steps.<br/>
        /// The entry point is the step named by first_step_name.<br/>
        /// Example: {"sales_handler":{"instructions":[{"type":"inline","template":"Handle sales inquiries"}],"output_parser":{"type":"default"}},"support_handler":{"instructions":[{"type":"inline","template":"Handle support requests"}],"output_parser":{"type":"default"}}}
        /// </param>
        /// <param name="metadata">
        /// Arbitrary metadata associated with the agent for customization and configuration.<br/>
        /// Example: {"department":"customer_service","version":"1.2.0","owner":"support-team"}
        /// </param>
        /// <param name="compaction">
        /// Configuration for automatic context compaction.
        /// </param>
        /// <param name="sessionEnrichment">
        /// Tool calls run at session creation to populate the new session's metadata before the agent's first turn. Each call invokes one of the agent's enrichment-only tool configurations and writes its output into the session metadata. The agent, run conditions, and routing can then read values fetched or computed at session start. Enrichment tools are ordinary entries in the agent's tool_configurations marked enrichment_only, so they are never exposed to the agent's LLM. Enrichment runs for every session the agent creates regardless of trigger, including the API, chat connectors, and schedules. Independent calls run in parallel and a call may consume an earlier call's output. Enrichment is fail-closed: unless a call sets continue_on_error, a failed call aborts session creation and no session is created. The abort status names the failure: 422 for an invalid configuration or a failed transform, 502 for a tool failure, and 504 for a timeout. A jq error raised by the called tool configuration's input_transform or output_transform is a call failure like any other: continue_on_error skips it, and otherwise its message is returned in the error response's messages array.
        /// </param>
        /// <param name="toolOutputOffloading">
        /// Controls how large tool outputs are kept from overwhelming the agent context window.<br/>
        /// Tool outputs are inspected as they are produced. A small output is always passed through unchanged. A larger output is handled in one of two cases: when the output on its own is big enough to dominate the context, or when adding it to the conversation would leave too little room for the agent to continue. In either case the output is handled according to `mode` — stored as an artifact and replaced with a compact reference, or truncated in place with the head and tail preserved and the middle omitted. When stored as an artifact, the agent is expected to have artifact_read, artifact_grep, or artifact_jq configured so it can retrieve the full content on demand.<br/>
        /// All fields are optional; omitted fields fall back to defaults.
        /// </param>
        /// <param name="sessionDescription">
        /// Controls how this agent's sessions created without a description get one. Generation sends one additional request to the agent's model, using the text of the input message that triggers it (the first input message with text, or the next one after a failed request), and stores the result on the session. That request consumes tokens. When the response is streamed, the stream also carries a `session_description` event. A description supplied on session create or update is never replaced, and an empty description turns off generation for that session.
        /// </param>
        /// <param name="createdAt">
        /// Timestamp when the agent was created.<br/>
        /// Example: 2024-01-15T10:30:00Z
        /// </param>
        /// <param name="updatedAt">
        /// Timestamp when the agent was last updated.<br/>
        /// Example: 2024-01-16T14:45:00Z
        /// </param>
        /// <param name="storage">
        /// The bytes one corpus or agent stores, as of the latest hourly measurement. Absent until it has been measured.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Agent(
            string key,
            string name,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.AgentToolConfiguration> toolConfigurations,
            global::Vectara.AgentModel model,
            global::Vectara.FirstAgentStep firstStep,
            bool enabled,
            string? description,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.AgentSkill>? skills,
            string? firstStepName,
            global::System.Collections.Generic.Dictionary<string, global::Vectara.AgentStep>? steps,
            object? metadata,
            global::Vectara.CompactionConfig? compaction,
            global::Vectara.SessionEnrichmentConfig? sessionEnrichment,
            global::Vectara.ToolOutputOffloadingConfiguration? toolOutputOffloading,
            global::Vectara.SessionDescriptionConfiguration? sessionDescription,
            global::System.DateTime? createdAt,
            global::System.DateTime? updatedAt,
            global::Vectara.MeasuredStorage? storage)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.ToolConfigurations = toolConfigurations ?? throw new global::System.ArgumentNullException(nameof(toolConfigurations));
            this.Skills = skills;
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.FirstStep = firstStep ?? throw new global::System.ArgumentNullException(nameof(firstStep));
            this.FirstStepName = firstStepName;
            this.Steps = steps;
            this.Metadata = metadata;
            this.Enabled = enabled;
            this.Compaction = compaction;
            this.SessionEnrichment = sessionEnrichment;
            this.ToolOutputOffloading = toolOutputOffloading;
            this.SessionDescription = sessionDescription;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.Storage = storage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Agent" /> class.
        /// </summary>
        public Agent()
        {
        }

    }
}