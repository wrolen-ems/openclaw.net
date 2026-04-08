using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClaw.Channels.Models.Teams
{
    public sealed class TeamsInboundActivity
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonPropertyName("from")]
        public TeamsActivityFrom From { get; set; }

        [JsonPropertyName("conversation")]
        public TeamsActivityConversation Conversation { get; set; }

        [JsonPropertyName("channelId")]
        public string ActivityChannelId { get; set; }

        [JsonPropertyName("serviceUrl")]
        public string ServiceUrl { get; set; }

        [JsonPropertyName("entities")]
        public TeamsActivityEntity[] Entities { get; set; }

        [JsonPropertyName("channelData")]
        public JsonElement ChannelData { get; set; }

        [JsonPropertyName("replyToId")]
        public string ReplyToId { get; set; }
    }

}
