using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClaw.Channels.Models.Teams
{
    public sealed class TeamsConversationReference
    {
        public required string ServiceUrl { get; init; }
        public required string ConversationId { get; init; }
        public string UserId { get; init; }
        public string TenantId { get; init; }
        public string ConversationType { get; init; }
    }
}
