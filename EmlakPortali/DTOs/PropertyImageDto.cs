using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.DTOs
{
    public class PropertyImageDto : BaseDto
    {
        public string Url { get; set; }
        public bool IsMain { get; set; }
    }
}
