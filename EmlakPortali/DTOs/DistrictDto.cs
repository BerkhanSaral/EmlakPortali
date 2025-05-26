using System.Text.Json.Serialization;

namespace EmlakPortali.DTOs
{
    public class DistrictDto :BaseDto
    {
        public string DistrictName { get; set; }

        public int CityId { get; set; } // FK olarak gerekli

        [JsonIgnore]
        public string? CityName { get; set; }

    }
}
