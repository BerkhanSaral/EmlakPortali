using EmlakPortali.Models;

namespace EmlakPortali.Models
{
    public class PropertyType : BaseEntity
    {
        public string Name { get; set; }           // "Konut", "İşyeri" vs.
        public ICollection<Property> Properties { get; set; }
    }


}
