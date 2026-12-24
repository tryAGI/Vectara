#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// A session event visible to the end user who owns the session.<br/>
    /// The `input_message`, `agent_output`, `error`, `session_interrupted`, and `client_tool_pending` variants are always visible, as are the `tool_input` and `tool_output` variants of client tool calls.<br/>
    /// The `tool_input` and `tool_output` variants of other tools, and the `thinking` and `structured_output` variants, appear only when the widget connector the session is bound to reveals the matching output category via `revealed_output_types`.<br/>
    /// Revealed variants carry the same payload as their operator representations. Unless `tool_calls` is revealed, client tool `tool_input` events omit `argument_override_paths`. Client tool `tool_output` events keep `resolved_argument_overrides`, with secret values masked, so a client can show an answered call with the arguments it ran with.<br/>
    /// `client_tool_pending` appears in the response and stream of the turn that calls a client tool, but not in the session's history. It carries the call's arguments, including argument override values, with secrets unmasked.<br/>
    /// `session_interrupted` ends a turn that stopped before it finished, either at the end user's interrupt or because the platform interrupted it. A reply the agent was still writing is not saved, so a turn that ends this way can have no `agent_output`.
    /// </summary>
    public readonly partial struct EndUserEvent : global::System.IEquatable<EndUserEvent>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Vectara.EndUserEventDiscriminatorType? Type { get; }

        /// <summary>
        /// Always visible. An input message from the end user.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.EndUserInputMessageEvent? InputMessage { get; init; }
#else
        public global::Vectara.EndUserInputMessageEvent? InputMessage { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InputMessage))]
#endif
        public bool IsInputMessage => InputMessage != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInputMessage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.EndUserInputMessageEvent? value)
        {
            value = InputMessage;
            return IsInputMessage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.EndUserInputMessageEvent PickInputMessage() => InputMessage is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputMessage' but the value was {ToString()}.");

        /// <summary>
        /// Always visible. A complete agent response.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.EndUserAgentOutputEvent? AgentOutput { get; init; }
#else
        public global::Vectara.EndUserAgentOutputEvent? AgentOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentOutput))]
#endif
        public bool IsAgentOutput => AgentOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.EndUserAgentOutputEvent? value)
        {
            value = AgentOutput;
            return IsAgentOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.EndUserAgentOutputEvent PickAgentOutput() => AgentOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentOutput' but the value was {ToString()}.");

        /// <summary>
        /// Always visible. A turn-ending event emitted when the turn fails. `code` says why the turn failed and `message` describes it<br/>
        /// for the end user. Configured limits, token counts, and internal diagnostic details are not exposed. Reaching a step's<br/>
        /// `actions_limit` does not emit this event; the agent still produces its final response.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.EndUserErrorEvent? Error { get; init; }
#else
        public global::Vectara.EndUserErrorEvent? Error { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Error))]
#endif
        public bool IsError => Error != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.EndUserErrorEvent? value)
        {
            value = Error;
            return IsError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.EndUserErrorEvent PickError() => Error is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Error' but the value was {ToString()}.");

        /// <summary>
        /// Signals that the agent is waiting for the client to deliver outputs for the listed client tool<br/>
        /// calls before it continues. Not persisted to session history. Resume by submitting a `tool_output`<br/>
        /// input containing one entry per `event_id` in `pending_calls`.<br/>
        /// Only client tools awaiting output are listed. Each call carries its fully materialized arguments —<br/>
        /// the agent-supplied arguments already merged with the tool configuration's argument overrides and<br/>
        /// literals, with `$ref`s resolved against the session — so the client can dispatch the call without<br/>
        /// cross-referencing the corresponding `tool_input` event. Secret-derived values are delivered unmasked<br/>
        /// because the client needs them to execute the tool.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.ClientToolPendingEvent? ClientToolPending { get; init; }
#else
        public global::Vectara.ClientToolPendingEvent? ClientToolPending { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ClientToolPending))]
#endif
        public bool IsClientToolPending => ClientToolPending != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickClientToolPending(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.ClientToolPendingEvent? value)
        {
            value = ClientToolPending;
            return IsClientToolPending;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ClientToolPendingEvent PickClientToolPending() => ClientToolPending is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ClientToolPending' but the value was {ToString()}.");

        /// <summary>
        /// An event representing input to a tool call.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.ToolInputEvent? ToolInput { get; init; }
#else
        public global::Vectara.ToolInputEvent? ToolInput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ToolInput))]
#endif
        public bool IsToolInput => ToolInput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickToolInput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.ToolInputEvent? value)
        {
            value = ToolInput;
            return IsToolInput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ToolInputEvent PickToolInput() => ToolInput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolInput' but the value was {ToString()}.");

        /// <summary>
        /// An event representing output from a tool call.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.ToolOutputEvent? ToolOutput { get; init; }
#else
        public global::Vectara.ToolOutputEvent? ToolOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ToolOutput))]
#endif
        public bool IsToolOutput => ToolOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickToolOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.ToolOutputEvent? value)
        {
            value = ToolOutput;
            return IsToolOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ToolOutputEvent PickToolOutput() => ToolOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolOutput' but the value was {ToString()}.");

        /// <summary>
        /// An event representing chain-of-thought thinking by the agent.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.ThinkingEvent? Thinking { get; init; }
#else
        public global::Vectara.ThinkingEvent? Thinking { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Thinking))]
#endif
        public bool IsThinking => Thinking != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickThinking(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.ThinkingEvent? value)
        {
            value = Thinking;
            return IsThinking;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ThinkingEvent PickThinking() => Thinking is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Thinking' but the value was {ToString()}.");

        /// <summary>
        /// An event representing a complete agent response with structured JSON content conforming to a schema.<br/>
        /// The agent emits this event instead of AgentOutputEvent when its output_parser type is<br/>
        /// "structured". It contains the agent's final response parsed as validated JSON that<br/>
        /// conforms to the schema specified in the StructuredOutputParser configuration.<br/>
        /// When streaming is enabled, this event appears as a single complete event (not streamed in chunks)<br/>
        /// after any tool interactions are complete. The content field contains the parsed JSON,<br/>
        /// and schema_name identifies which schema the content was validated against.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.StructuredOutputEvent? StructuredOutput { get; init; }
#else
        public global::Vectara.StructuredOutputEvent? StructuredOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(StructuredOutput))]
#endif
        public bool IsStructuredOutput => StructuredOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickStructuredOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.StructuredOutputEvent? value)
        {
            value = StructuredOutput;
            return IsStructuredOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.StructuredOutputEvent PickStructuredOutput() => StructuredOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'StructuredOutput' but the value was {ToString()}.");

        /// <summary>
        /// A turn-ending event indicating the current turn was interrupted, by a user request or by the platform, for example when the server running the session shuts down.<br/>
        /// A subsequent turn can be started with the next input. Persisted to the session history.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.SessionInterruptedEvent? SessionInterrupted { get; init; }
#else
        public global::Vectara.SessionInterruptedEvent? SessionInterrupted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SessionInterrupted))]
#endif
        public bool IsSessionInterrupted => SessionInterrupted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSessionInterrupted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.SessionInterruptedEvent? value)
        {
            value = SessionInterrupted;
            return IsSessionInterrupted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.SessionInterruptedEvent PickSessionInterrupted() => SessionInterrupted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SessionInterrupted' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator EndUserEvent(global::Vectara.EndUserInputMessageEvent value) => new EndUserEvent((global::Vectara.EndUserInputMessageEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.EndUserInputMessageEvent?(EndUserEvent @this) => @this.InputMessage;

        /// <summary>
        ///
        /// </summary>
        public EndUserEvent(global::Vectara.EndUserInputMessageEvent? value)
        {
            InputMessage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EndUserEvent FromInputMessage(global::Vectara.EndUserInputMessageEvent? value) => new EndUserEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EndUserEvent(global::Vectara.EndUserAgentOutputEvent value) => new EndUserEvent((global::Vectara.EndUserAgentOutputEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.EndUserAgentOutputEvent?(EndUserEvent @this) => @this.AgentOutput;

        /// <summary>
        ///
        /// </summary>
        public EndUserEvent(global::Vectara.EndUserAgentOutputEvent? value)
        {
            AgentOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EndUserEvent FromAgentOutput(global::Vectara.EndUserAgentOutputEvent? value) => new EndUserEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EndUserEvent(global::Vectara.EndUserErrorEvent value) => new EndUserEvent((global::Vectara.EndUserErrorEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.EndUserErrorEvent?(EndUserEvent @this) => @this.Error;

        /// <summary>
        ///
        /// </summary>
        public EndUserEvent(global::Vectara.EndUserErrorEvent? value)
        {
            Error = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EndUserEvent FromError(global::Vectara.EndUserErrorEvent? value) => new EndUserEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EndUserEvent(global::Vectara.ClientToolPendingEvent value) => new EndUserEvent((global::Vectara.ClientToolPendingEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ClientToolPendingEvent?(EndUserEvent @this) => @this.ClientToolPending;

        /// <summary>
        ///
        /// </summary>
        public EndUserEvent(global::Vectara.ClientToolPendingEvent? value)
        {
            ClientToolPending = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EndUserEvent FromClientToolPending(global::Vectara.ClientToolPendingEvent? value) => new EndUserEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EndUserEvent(global::Vectara.ToolInputEvent value) => new EndUserEvent((global::Vectara.ToolInputEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ToolInputEvent?(EndUserEvent @this) => @this.ToolInput;

        /// <summary>
        ///
        /// </summary>
        public EndUserEvent(global::Vectara.ToolInputEvent? value)
        {
            ToolInput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EndUserEvent FromToolInput(global::Vectara.ToolInputEvent? value) => new EndUserEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EndUserEvent(global::Vectara.ToolOutputEvent value) => new EndUserEvent((global::Vectara.ToolOutputEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ToolOutputEvent?(EndUserEvent @this) => @this.ToolOutput;

        /// <summary>
        ///
        /// </summary>
        public EndUserEvent(global::Vectara.ToolOutputEvent? value)
        {
            ToolOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EndUserEvent FromToolOutput(global::Vectara.ToolOutputEvent? value) => new EndUserEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EndUserEvent(global::Vectara.ThinkingEvent value) => new EndUserEvent((global::Vectara.ThinkingEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ThinkingEvent?(EndUserEvent @this) => @this.Thinking;

        /// <summary>
        ///
        /// </summary>
        public EndUserEvent(global::Vectara.ThinkingEvent? value)
        {
            Thinking = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EndUserEvent FromThinking(global::Vectara.ThinkingEvent? value) => new EndUserEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EndUserEvent(global::Vectara.StructuredOutputEvent value) => new EndUserEvent((global::Vectara.StructuredOutputEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.StructuredOutputEvent?(EndUserEvent @this) => @this.StructuredOutput;

        /// <summary>
        ///
        /// </summary>
        public EndUserEvent(global::Vectara.StructuredOutputEvent? value)
        {
            StructuredOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EndUserEvent FromStructuredOutput(global::Vectara.StructuredOutputEvent? value) => new EndUserEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EndUserEvent(global::Vectara.SessionInterruptedEvent value) => new EndUserEvent((global::Vectara.SessionInterruptedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.SessionInterruptedEvent?(EndUserEvent @this) => @this.SessionInterrupted;

        /// <summary>
        ///
        /// </summary>
        public EndUserEvent(global::Vectara.SessionInterruptedEvent? value)
        {
            SessionInterrupted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EndUserEvent FromSessionInterrupted(global::Vectara.SessionInterruptedEvent? value) => new EndUserEvent(value);

        /// <summary>
        ///
        /// </summary>
        public EndUserEvent(
            global::Vectara.EndUserEventDiscriminatorType? type,
            global::Vectara.EndUserInputMessageEvent? inputMessage,
            global::Vectara.EndUserAgentOutputEvent? agentOutput,
            global::Vectara.EndUserErrorEvent? error,
            global::Vectara.ClientToolPendingEvent? clientToolPending,
            global::Vectara.ToolInputEvent? toolInput,
            global::Vectara.ToolOutputEvent? toolOutput,
            global::Vectara.ThinkingEvent? thinking,
            global::Vectara.StructuredOutputEvent? structuredOutput,
            global::Vectara.SessionInterruptedEvent? sessionInterrupted
            )
        {
            Type = type;

            InputMessage = inputMessage;
            AgentOutput = agentOutput;
            Error = error;
            ClientToolPending = clientToolPending;
            ToolInput = toolInput;
            ToolOutput = toolOutput;
            Thinking = thinking;
            StructuredOutput = structuredOutput;
            SessionInterrupted = sessionInterrupted;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            SessionInterrupted as object ??
            StructuredOutput as object ??
            Thinking as object ??
            ToolOutput as object ??
            ToolInput as object ??
            ClientToolPending as object ??
            Error as object ??
            AgentOutput as object ??
            InputMessage as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            InputMessage?.ToString() ??
            AgentOutput?.ToString() ??
            Error?.ToString() ??
            ClientToolPending?.ToString() ??
            ToolInput?.ToString() ??
            ToolOutput?.ToString() ??
            Thinking?.ToString() ??
            StructuredOutput?.ToString() ??
            SessionInterrupted?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsInputMessage && !IsAgentOutput && !IsError && !IsClientToolPending && !IsToolInput && !IsToolOutput && !IsThinking && !IsStructuredOutput && !IsSessionInterrupted || !IsInputMessage && IsAgentOutput && !IsError && !IsClientToolPending && !IsToolInput && !IsToolOutput && !IsThinking && !IsStructuredOutput && !IsSessionInterrupted || !IsInputMessage && !IsAgentOutput && IsError && !IsClientToolPending && !IsToolInput && !IsToolOutput && !IsThinking && !IsStructuredOutput && !IsSessionInterrupted || !IsInputMessage && !IsAgentOutput && !IsError && IsClientToolPending && !IsToolInput && !IsToolOutput && !IsThinking && !IsStructuredOutput && !IsSessionInterrupted || !IsInputMessage && !IsAgentOutput && !IsError && !IsClientToolPending && IsToolInput && !IsToolOutput && !IsThinking && !IsStructuredOutput && !IsSessionInterrupted || !IsInputMessage && !IsAgentOutput && !IsError && !IsClientToolPending && !IsToolInput && IsToolOutput && !IsThinking && !IsStructuredOutput && !IsSessionInterrupted || !IsInputMessage && !IsAgentOutput && !IsError && !IsClientToolPending && !IsToolInput && !IsToolOutput && IsThinking && !IsStructuredOutput && !IsSessionInterrupted || !IsInputMessage && !IsAgentOutput && !IsError && !IsClientToolPending && !IsToolInput && !IsToolOutput && !IsThinking && IsStructuredOutput && !IsSessionInterrupted || !IsInputMessage && !IsAgentOutput && !IsError && !IsClientToolPending && !IsToolInput && !IsToolOutput && !IsThinking && !IsStructuredOutput && IsSessionInterrupted;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.EndUserInputMessageEvent?, TResult>? inputMessage = null,
            global::System.Func<global::Vectara.EndUserAgentOutputEvent?, TResult>? agentOutput = null,
            global::System.Func<global::Vectara.EndUserErrorEvent?, TResult>? error = null,
            global::System.Func<global::Vectara.ClientToolPendingEvent?, TResult>? clientToolPending = null,
            global::System.Func<global::Vectara.ToolInputEvent?, TResult>? toolInput = null,
            global::System.Func<global::Vectara.ToolOutputEvent?, TResult>? toolOutput = null,
            global::System.Func<global::Vectara.ThinkingEvent?, TResult>? thinking = null,
            global::System.Func<global::Vectara.StructuredOutputEvent?, TResult>? structuredOutput = null,
            global::System.Func<global::Vectara.SessionInterruptedEvent?, TResult>? sessionInterrupted = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (InputMessage is { } __value0 && inputMessage != null)
            {
                return inputMessage(__value0);
            }
            else if (AgentOutput is { } __value1 && agentOutput != null)
            {
                return agentOutput(__value1);
            }
            else if (Error is { } __value2 && error != null)
            {
                return error(__value2);
            }
            else if (ClientToolPending is { } __value3 && clientToolPending != null)
            {
                return clientToolPending(__value3);
            }
            else if (ToolInput is { } __value4 && toolInput != null)
            {
                return toolInput(__value4);
            }
            else if (ToolOutput is { } __value5 && toolOutput != null)
            {
                return toolOutput(__value5);
            }
            else if (Thinking is { } __value6 && thinking != null)
            {
                return thinking(__value6);
            }
            else if (StructuredOutput is { } __value7 && structuredOutput != null)
            {
                return structuredOutput(__value7);
            }
            else if (SessionInterrupted is { } __value8 && sessionInterrupted != null)
            {
                return sessionInterrupted(__value8);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.EndUserInputMessageEvent?>? inputMessage = null,

            global::System.Action<global::Vectara.EndUserAgentOutputEvent?>? agentOutput = null,

            global::System.Action<global::Vectara.EndUserErrorEvent?>? error = null,

            global::System.Action<global::Vectara.ClientToolPendingEvent?>? clientToolPending = null,

            global::System.Action<global::Vectara.ToolInputEvent?>? toolInput = null,

            global::System.Action<global::Vectara.ToolOutputEvent?>? toolOutput = null,

            global::System.Action<global::Vectara.ThinkingEvent?>? thinking = null,

            global::System.Action<global::Vectara.StructuredOutputEvent?>? structuredOutput = null,

            global::System.Action<global::Vectara.SessionInterruptedEvent?>? sessionInterrupted = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (InputMessage is { } __value0)
            {
                inputMessage?.Invoke(__value0);
            }
            else if (AgentOutput is { } __value1)
            {
                agentOutput?.Invoke(__value1);
            }
            else if (Error is { } __value2)
            {
                error?.Invoke(__value2);
            }
            else if (ClientToolPending is { } __value3)
            {
                clientToolPending?.Invoke(__value3);
            }
            else if (ToolInput is { } __value4)
            {
                toolInput?.Invoke(__value4);
            }
            else if (ToolOutput is { } __value5)
            {
                toolOutput?.Invoke(__value5);
            }
            else if (Thinking is { } __value6)
            {
                thinking?.Invoke(__value6);
            }
            else if (StructuredOutput is { } __value7)
            {
                structuredOutput?.Invoke(__value7);
            }
            else if (SessionInterrupted is { } __value8)
            {
                sessionInterrupted?.Invoke(__value8);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.EndUserInputMessageEvent?>? inputMessage = null,
            global::System.Action<global::Vectara.EndUserAgentOutputEvent?>? agentOutput = null,
            global::System.Action<global::Vectara.EndUserErrorEvent?>? error = null,
            global::System.Action<global::Vectara.ClientToolPendingEvent?>? clientToolPending = null,
            global::System.Action<global::Vectara.ToolInputEvent?>? toolInput = null,
            global::System.Action<global::Vectara.ToolOutputEvent?>? toolOutput = null,
            global::System.Action<global::Vectara.ThinkingEvent?>? thinking = null,
            global::System.Action<global::Vectara.StructuredOutputEvent?>? structuredOutput = null,
            global::System.Action<global::Vectara.SessionInterruptedEvent?>? sessionInterrupted = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (InputMessage is { } __value0)
            {
                inputMessage?.Invoke(__value0);
            }
            else if (AgentOutput is { } __value1)
            {
                agentOutput?.Invoke(__value1);
            }
            else if (Error is { } __value2)
            {
                error?.Invoke(__value2);
            }
            else if (ClientToolPending is { } __value3)
            {
                clientToolPending?.Invoke(__value3);
            }
            else if (ToolInput is { } __value4)
            {
                toolInput?.Invoke(__value4);
            }
            else if (ToolOutput is { } __value5)
            {
                toolOutput?.Invoke(__value5);
            }
            else if (Thinking is { } __value6)
            {
                thinking?.Invoke(__value6);
            }
            else if (StructuredOutput is { } __value7)
            {
                structuredOutput?.Invoke(__value7);
            }
            else if (SessionInterrupted is { } __value8)
            {
                sessionInterrupted?.Invoke(__value8);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                InputMessage,
                typeof(global::Vectara.EndUserInputMessageEvent),
                AgentOutput,
                typeof(global::Vectara.EndUserAgentOutputEvent),
                Error,
                typeof(global::Vectara.EndUserErrorEvent),
                ClientToolPending,
                typeof(global::Vectara.ClientToolPendingEvent),
                ToolInput,
                typeof(global::Vectara.ToolInputEvent),
                ToolOutput,
                typeof(global::Vectara.ToolOutputEvent),
                Thinking,
                typeof(global::Vectara.ThinkingEvent),
                StructuredOutput,
                typeof(global::Vectara.StructuredOutputEvent),
                SessionInterrupted,
                typeof(global::Vectara.SessionInterruptedEvent),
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
        public bool Equals(EndUserEvent other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.EndUserInputMessageEvent?>.Default.Equals(InputMessage, other.InputMessage) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.EndUserAgentOutputEvent?>.Default.Equals(AgentOutput, other.AgentOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.EndUserErrorEvent?>.Default.Equals(Error, other.Error) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ClientToolPendingEvent?>.Default.Equals(ClientToolPending, other.ClientToolPending) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ToolInputEvent?>.Default.Equals(ToolInput, other.ToolInput) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ToolOutputEvent?>.Default.Equals(ToolOutput, other.ToolOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ThinkingEvent?>.Default.Equals(Thinking, other.Thinking) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.StructuredOutputEvent?>.Default.Equals(StructuredOutput, other.StructuredOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.SessionInterruptedEvent?>.Default.Equals(SessionInterrupted, other.SessionInterrupted)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(EndUserEvent obj1, EndUserEvent obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<EndUserEvent>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(EndUserEvent obj1, EndUserEvent obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is EndUserEvent o && Equals(o);
        }
    }
}
