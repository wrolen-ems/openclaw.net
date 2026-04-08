using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClaw.Channels.Models.Teams
{
    public sealed class TeamsActivityConversation
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("conversationType")]
        public string ConversationType { get; set; }

        [JsonPropertyName("tenantId")]
        public string TenantId { get; set; }

        [JsonPropertyName("isGroup")]
        public bool IsGroup { get; set; }
    }
}
