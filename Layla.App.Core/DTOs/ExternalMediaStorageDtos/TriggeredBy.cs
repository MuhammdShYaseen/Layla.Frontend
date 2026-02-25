using System.Text.Json.Serialization;

namespace Layla.App.Core.DTOs.ExternalMediaStorageDtos
{
    public class TriggeredBy
    {
        [JsonPropertyName("source")]
        public string? Source { get; set; }

        [JsonPropertyName("id")]
        public string? Id { get; set; }
    }
}
