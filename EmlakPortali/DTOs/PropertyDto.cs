using EmlakPortali.DTOs;
using System.Text.Json.Serialization;

public class PropertyDto : BaseDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public double SquareMeter { get; set; }
    public int RoomCount { get; set; }
    public int BathroomCount { get; set; }
    public int Floor { get; set; }
    public int ConstructionYear { get; set; }
    public bool IsForSale { get; set; }

    [JsonIgnore]
    public DateTime? ListingDate { get; set; }  // Optional yapılabilir
    public string Address { get; set; }

    public List<PropertyImageDto> Images { get; set; }

    public string PropertyTypeName { get; set; }

    public string AppUserName { get; set; }
    public string DistrictName { get; set; }
}
