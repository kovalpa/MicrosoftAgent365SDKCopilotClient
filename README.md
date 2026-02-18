# Copilot Studio Custom Chat UI

A custom chat interface for [Microsoft Copilot Studio](https://copilotstudio.microsoft.com) agents, built with **Blazor Server** and the **Microsoft 365 Agents SDK**. This project replaces the default Copilot Studio embedded webchat with a fully customizable UI that supports real-time streaming, adaptive cards, tool call visualization, and more.

![Blazor](https://img.shields.io/badge/Blazor-Server-512BD4?logo=blazor)
![.NET](https://img.shields.io/badge/.NET-8.0+-512BD4?logo=dotnet)
![License](https://img.shields.io/badge/License-MIT-green)

---

## Why This Exists

The default Copilot Studio webchat widget offers limited customization. This project provides a ground-up chat UI that gives you full control over the user experience while maintaining full compatibility with Copilot Studio agents, including streaming responses, adaptive card forms, tool execution visibility, and conversation management.

## Features

### Core Chat
- **Real-time streaming** — responses stream token-by-token via the Copilot Studio Direct Line protocol, with accumulated text rendering and Markdown support
- **Adaptive Card rendering** — full support for Copilot Studio adaptive cards (forms, inputs, submit actions) with bidirectional invoke handling
- **Conversation management** — start new conversations, reset state, and maintain conversation continuity through the `CopilotClient`
- **Authentication** — integrated with `Microsoft.Identity.Web` for authorized access with user profile display (initials avatar)

### Agent Reasoning & Tool Calls
- **"Persist reasoning" toggle** — shows or hides the agent's internal reasoning, informative messages, and tool call details
- **Tool call visualization** — collapsible panels showing each tool execution with:
  - Short tool name + full task dialog ID
  - Execution time and completion status
  - **Arguments** — formatted JSON with copy-to-clipboard
  - **Observation** — the tool's response/result, also with formatted JSON and copy-to-clipboard
- **Event aggregation** — tool call events arriving across multiple steps are buffered by `planIdentifier` and displayed as a single unified entry once completed

### UI / UX
- **M365 design language** — styling consistent with Microsoft 365 / Copilot Studio aesthetics (Segoe UI, Fluent-inspired colors, subtle shadows)
- **Markdown rendering** — assistant responses rendered with [Markdig](https://github.com/xoofx/markdig), including advanced extensions and sanitization
- **Auto-resize input** — textarea grows up to 5 lines as you type, submits on Enter (Shift+Enter for newline)
- **Scroll behavior** — scrolls to show your message when sent; does **not** auto-scroll during streaming so you can read at your own pace
- **Loading states** — animated spinner during response generation with informative status messages from the agent


## Chat Area Project Structure

```
Components/Pages/Chat/
├── Chat.razor                    # Main page — orchestrates messages, streaming, state
├── Chat.razor.css                # Page-level layout styles
├── ChatHeader.razor              # Header bar — title, persist reasoning toggle, new chat, user profile
├── ChatHeader.razor.css          # Header styles
├── ChatInput.razor               # Message input — textarea with auto-resize and submit
├── ChatInput.razor.js            # Input JS — Enter to submit, Shift+Enter for newline, auto-resize
├── ChatInput.razor.css           # Input styles
├── ChatMessageList.razor         # Message list — previous/current turn split, scroll management
├── ChatMessageList.razor.js      # Scroll logic — forced scroll on send, viewport tracking
├── ChatMessageList.razor.css     # List layout styles
├── ChatMessageItem.razor         # Single message — markdown, adaptive cards, tool calls, info messages
├── ChatMessageItem.razor.css     # Message item styles — tool panels, JSON blocks, copy buttons
├── AdaptiveCardRenderer.razor    # Adaptive card rendering via JS interop with action callbacks
└── LoadingSpinner.razor          # Animated loading indicator

Services/
└── CopilotStudioIChatClient.cs   # IChatClient wrapper over CopilotClient — streaming, buffering, events
```

## Key Components

### `CopilotStudioIChatClient`

The bridge between the standard `Microsoft.Extensions.AI.IChatClient` interface and the Copilot Studio `CopilotClient`. Handles:

- **Streaming protocol** — parses `ChannelData` metadata to distinguish `streaming`, `informative`, and `final` message types
- **Tool call aggregation** — buffers event fragments by `planIdentifier`, merging `taskDialogId`, `arguments`, `observation`, `state`, and `executionTime` across multiple events, yielding only when `state == "completed"`
- **Adaptive card routing** — detects adaptive card attachments and yields them as `FunctionCallContent` for the UI to render
- **Conversation lifecycle** — manages `StartConversationAsync` with lazy initialization and reset support

### `ChatMessageItem`

Renders four content types based on `FunctionCallContent.CallId` discriminators:

| CallId | Renders |
|---|---|
| *(TextContent)* | Markdown-rendered assistant message |
| `RenderAdaptiveCardAsync` | Adaptive card via `AdaptiveCardRenderer` |
| `InformativeMessage` | Status/search indicator (e.g., "Searching...") |
| `ToolCallInfo` | Collapsible tool call panel with arguments + observation |

### `ChatMessageList`

Splits messages into **previous turns** and **current turn** (last user message + assistant response). Scroll behavior:
- Forces scroll to current turn when a new user message is sent
- Does **not** auto-scroll during streaming — you control the viewport
- Uses `getBoundingClientRect()` for reliable scroll positioning regardless of adaptive card heights

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download) or later
- A [Microsoft Copilot Studio](https://copilotstudio.microsoft.com) agent with Direct Line channel configured
- Azure AD app registration for authentication

## Getting Started

1. **Clone the repository**
   ```bash
   git clone https://github.com/your-org/copilot-studio-custom-ui.git
   cd copilot-studio-custom-ui
   ```

2. **Configure settings** — update `appsettings.json` with your Copilot Studio agent connection details and Azure AD configuration:
   ```json
   {
     "AzureAd": {
       "Instance": "https://login.microsoftonline.com/",
       "TenantId": "<your-tenant-id>",
       "ClientId": "<your-client-id>"
     },
     "CopilotStudio": {
       "EnvironmentId": "<your-environment-id>",
       "AgentId": "<your-agent-id>"
     }
   }
   ```

Use standard Copilot Studio "Authenticate with Microsoft" method. 

Your application requires the following permissions to authenticate users and communicate with Copilot Studio:

| Permission | API | Type | Purpose |
|------------|-----|------|---------|
| `User.Read` | Microsoft Graph | Delegated | Sign in and read basic user profile |
| `offline_access` | Microsoft Graph | Delegated | Obtain refresh tokens for long-lived sessions |
| `CopilotStudio.Copilots.Invoke` | Power Platform API | Delegated | Send messages to Copilot Studio agents on behalf of the user |

All permissions are **delegated** and do not require admin consent, meaning users can consent to these permissions themselves when signing in for the first time.

3. **Run the application**
   ```bash
   dotnet run
   ```

## Dependencies

| Package | Purpose |
|---|---|
| `Microsoft.Agents.CopilotStudio.Client` | Copilot Studio Direct Line communication |
| `Microsoft.Extensions.AI` | `IChatClient` abstraction for chat completions |
| `Microsoft.Identity.Web` | Azure AD authentication |
| `Markdig` | Markdown to HTML rendering |
| `AdaptiveCards` (JS) | Client-side adaptive card rendering |

## License

MIT