using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClaw.Channels.Models.Teams
{
    public sealed class TeamsActivityEntity
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("mentioned")]
        public TeamsActivityMentioned Mentioned { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; }
    }
}
