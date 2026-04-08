using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClaw.Channels.Models.Teams
{
    public sealed class TeamsConversationAccount
    {
        [JsonPropertyName("id")]
        public required string Id { get; set; }
    }



}
