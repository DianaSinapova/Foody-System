using System.Text.Json.Serialization;

namespace Foody_System.DTO
{
    internal class FoodDTO
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = null!;

        [JsonPropertyName("description")]
        public string Description { get; set; } = null!;

        [JsonPropertyName("url")]
        public string? Url { get; set; }
    }
}
