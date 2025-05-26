using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Models
{
    public class Property : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }

        [Precision(18, 2)]
        public decimal Price { get; set; }
        public double SquareMeter { get; set; }
        public int RoomCount { get; set; }
        public int BathroomCount { get; set; }
        public int Floor { get; set; }
        public int ConstructionYear { get; set; }
        public bool IsForSale { get; set; }
        public DateTime ListingDate { get; set; }
        public string Address { get; set; }

        // İlişkiler
        public int PropertyTypeId { get; set; }
        public PropertyType PropertyType { get; set; }

        public string AppUserId { get; set; }
        public ApplicationUser AppUser { get; set; }

        public ICollection<PropertyImage> Images { get; set; }

        public int DistrictId { get; set; }
        public District District { get; set; }
    }

}
