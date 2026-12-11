using System.Text.Json.Serialization;

namespace Foody_System.DTO
{
    internal class AuthenticationDTO
    {
        [JsonPropertyName("accessToken")]
        public string AccessToken { get; set; } = null!;
    }
}