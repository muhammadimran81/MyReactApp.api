using System.ComponentModel.DataAnnotations;

namespace MyReactApp.api.Model
{
    public class PointofInterestForCreationDto
    {
        [Required(ErrorMessage = "You must provide a name value.")]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Description { get; set; }
    }
}
