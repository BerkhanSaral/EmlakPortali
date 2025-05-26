namespace EmlakPortali.Models
{
    public class District :BaseEntity
    {
        // İlçe adını tutar
        public string Name { get; set; } = null!;

        // İlişiği kurmak için foreign key
        public int CityId { get; set; }

        // Navigation property: her ilçe bir ile aittir
        public City City { get; set; } = null!;

       
        // Property ilişkisi
        public ICollection<Property> Properties { get; set; }
            = new List<Property>();

    }
}
