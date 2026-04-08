using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClaw.Channels.Models.Teams
{
    public sealed class TeamsActivityFrom
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("aadObjectId")]
        public string AadObjectId { get; set; }
    }



}
