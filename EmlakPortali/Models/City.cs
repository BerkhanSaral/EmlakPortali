namespace EmlakPortali.Models
{
    public class City :BaseEntity
    {
        // İl adını tutar
        public string Name { get; set; } = null!;

        // Bir ilin birden fazla ilçesi olabilir
        public ICollection<District> Districts { get; set; } = new List<District>();
    

    }
}
