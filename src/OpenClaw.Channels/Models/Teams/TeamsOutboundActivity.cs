using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClaw.Channels.Models.Teams
{
    public sealed class TeamsOutboundActivity
    {
        [JsonPropertyName("type")]
        public required string Type { get; set; }

        [JsonPropertyName("text")]
        public required string Text { get; set; }

        [JsonPropertyName("from")]
        public TeamsAccount From { get; set; }

        [JsonPropertyName("conversation")]
        public TeamsConversationAccount Conversation { get; set; }

        [JsonPropertyName("recipient")]
        public TeamsAccount Recipient { get; set; }

        [JsonPropertyName("replyToId")]
        public string ReplyToId { get; set; }
    }
}
