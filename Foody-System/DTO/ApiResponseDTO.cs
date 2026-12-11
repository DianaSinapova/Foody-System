using System.Text.Json.Serialization;

namespace Foody_System.DTO
{
    internal class ApiResponseDTO
    {
        [JsonPropertyName("msg")]
        public string Msg { get; set; } = null!;

        [JsonPropertyName("foodId")]
        public string? FoodId { get; set; }
    }
}