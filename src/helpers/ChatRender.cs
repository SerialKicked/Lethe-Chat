using LetheAISharp.Files;
using LetheAISharp.LLM;
using LetheChat.Files;
using Markdig;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LetheChat
{
    internal static class ChatRender
    {
        /// <summary>
        /// Returns a message prefix depending on the role. (generally the user/bot's name)
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        public static string GetMessagePrefix(AuthorRole role)
        {
            return role switch
            {
                AuthorRole.System => "",
                AuthorRole.Tool => "",
                AuthorRole.User => "**" + LLMEngine.User.Name + ":** ",
                AuthorRole.Assistant => "**" + LLMEngine.Bot.Name + ":** ",
                _ => "",
            };
        }

        public static string GetMessagePrefix(SingleMessage message)
        {
            return message.Role switch
            {
                AuthorRole.System => "**SYSTEM:** ",
                AuthorRole.User => "**" + message.User.Name + ":** ",
                AuthorRole.Assistant => "**" + message.Bot.Name + ":** ",
                AuthorRole.Tool => "**TOOL RESULT:** ",
                _ => "**Error:** ",
            };
        }

        #region *** WebView DTO building ***

        // The chat page renders structured rows: author and timestamp live in a header, the body is
        // Markdig-rendered markdown, tool calls are cards. These methods turn history messages into
        // the DTOs the page understands (see WebChatProtocol / data/webchat/chat.js).

        /// <summary>
        /// Builds the DTO for a single displayable message. The author name goes in the header
        /// (no longer prefixed to the markdown body).
        /// </summary>
        public static ChatMessageDto ToDto(SingleMessage msg)
        {
            var (role, icon, author) = msg.Role switch
            {
                AuthorRole.User => ("user", (msg.User as ICharacter)?.Icon ?? "gears.png", msg.User?.Name ?? "User"),
                AuthorRole.Assistant => ("assistant", (msg.Bot as ICharacter)?.Icon ?? "gears.png", msg.Bot?.Name ?? "Assistant"),
                AuthorRole.Tool => ("tool", "tools.png", "Tool result"),
                _ => ("system", "gears.png", "System"),
            };
            return new ChatMessageDto
            {
                Guid = msg.Guid.ToString(),
                Role = role,
                Icon = icon,
                Author = author,
                Time = msg.Date.ToString("HH:mm"),
                Html = Markdown.ToHtml(msg.Message ?? string.Empty, WebUI.CustomMarkDownPipeline),
                ThinkHtml = string.IsNullOrEmpty(msg.ThinkBlock) ? null : Markdown.ToHtml(msg.ThinkBlock, WebUI.CustomMarkDownPipeline),
                ThinkLabel = msg.Role == AuthorRole.Assistant ? author + "'s thinking" : null,
                ImagesHtml = ChatImageBroker.BuildThumbsHtml(msg),
            };
        }

        /// <summary>
        /// Card for a recorded tool call. History records always carry their result (and so are
        /// always <see cref="ToolCardDto.Done"/>); live "running" cards come from toolStart commands.
        /// </summary>
        public static ToolCardDto CardFromRecord(ToolCallRecord record)
        {
            return new ToolCardDto
            {
                CallId = record.CallId,
                Name = record.FunctionName,
                Args = record.GetArgumentsText(),
                Result = record.Success ? record.ResultJson : null,
                Error = record.Success ? null : (record.Error ?? "Tool call failed."),
                Done = true,
                Success = record.Success,
                DurationMs = (long)record.Duration.TotalMilliseconds,
                ImagesHtml = ChatImageBroker.BuildThumbsHtml(record.Images),
            };
        }

        /// <summary>
        /// Turns a slice of chat history into renderable rows. DeleteLastMessage and reroll must
        /// remove the complete history group behind a row, including tool-result messages folded
        /// into tool cards, so the screen and history stay synchronized.
        ///
        /// Tool activity lives in hidden messages (an assistant message holding the calls, then one
        /// Tool message per result). With <paramref name="showHidden"/> off, their cards fold into the
        /// next visible assistant message - the same layout live generation produces - and cards that
        /// never reach one (a turn cancelled mid-chain) are dropped, not rendered as synthetic rows.
        /// With <paramref name="showHidden"/> on, the assistant tool-call message gets its own row;
        /// its Tool result messages remain embedded in that row's cards instead of getting raw rows.
        /// </summary>
        public static List<ChatMessageDto> BuildView(IReadOnlyList<SingleMessage> messages, bool showHidden)
        {
            var result = new List<ChatMessageDto>(messages.Count);
            var pending = new List<ToolCardDto>();

            foreach (var msg in messages)
            {
                // Assistant tool-call-only message (hidden by design).
                // (One that also has text renders as a normal row below, cards attached.)
                if (msg.Role == AuthorRole.Assistant && msg.ToolCalls.Count > 0 && string.IsNullOrEmpty(msg.Message))
                {
                    if (showHidden)
                    {
                        // Its own row carrying its cards: a real history message with a real guid.
                        var row = ToDto(msg);
                        row.Role = "tool";
                        row.Icon = "tools.png";
                        row.Author = "Tool activity";
                        row.ToolCalls = msg.ToolCalls.Select(CardFromRecord).ToList();
                        result.Add(row);
                    }
                    else
                    {
                        foreach (var record in msg.ToolCalls)
                        {
                            if (pending.Any(c => c.CallId == record.CallId))
                                continue;
                            pending.Add(CardFromRecord(record));
                        }
                    }
                    continue;
                }

                // Tool result message: its data already rides on the assistant message's records.
                if (msg.Role == AuthorRole.Tool)
                {
                    if (!showHidden)
                    {
                        // Fold into pending only for legacy logs lacking the assistant message.
                        foreach (var record in msg.ToolCalls)
                        {
                            if (pending.Any(c => c.CallId == record.CallId))
                                continue;
                            pending.Add(CardFromRecord(record));
                        }
                    }
                    else
                    {
                        // No longer needed as tool results are embedded into the tool call message.
                        // result.Add(ToDto(msg));
                    }
                    continue;
                }

                if (msg.Hidden && !showHidden)
                    continue;

                var dto = ToDto(msg);
                if (pending.Count > 0 && msg.Role == AuthorRole.Assistant)
                {
                    dto.ToolCalls = [.. pending];
                    pending.Clear();
                }
                // A visible message carrying its own tool calls (assistant with text + calls) renders them too.
                if (msg.ToolCalls.Count > 0)
                {
                    dto.ToolCalls ??= [];
                    foreach (var record in msg.ToolCalls)
                    {
                        if (dto.ToolCalls.Any(c => c.CallId == record.CallId))
                            continue;
                        dto.ToolCalls.Add(CardFromRecord(record));
                    }
                }
                result.Add(dto);
            }
            // Cards still pending here belonged to a turn that ended without a visible answer
            // (cancelled mid-chain, for instance). They are dropped on purpose: rendering them as a
            // synthetic row would put a row on screen that no history message stands behind.
            return result;
        }

        #endregion
    }
}
