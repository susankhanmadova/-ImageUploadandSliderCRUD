using System.ComponentModel.DataAnnotations.Schema;
using WebApplication9.Models.Base;

namespace WebApplication9.Models
{
    public class Slider: BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string? ImageUrl { get; set; }
        [NotMapped]
        public IFormFile ImageFile { get; set; }
    }
}
