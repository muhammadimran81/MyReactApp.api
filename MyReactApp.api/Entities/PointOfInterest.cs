using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;

namespace MyReactApp.api.Entities
{
    public class PointOfInterest(string name)
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = name;
        [MaxLength(200)]
        public string? Description { get; set; }

        [ForeignKey("CityId")]
        public City? city { get; set; }

        
        public int CityId { get; set; }
        
    }
}
