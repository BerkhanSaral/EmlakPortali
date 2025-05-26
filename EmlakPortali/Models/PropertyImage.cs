namespace EmlakPortali.Models
{
    public class PropertyImage : BaseEntity
    {
        public string Url { get; set; }
        public bool IsMain { get; set; }
        public int PropertyId { get; set; }
        public Property Property { get; set; }

    }
}
