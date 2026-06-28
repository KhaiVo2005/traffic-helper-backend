using System.ComponentModel.DataAnnotations;

namespace traffic_helper_backend.DTOs.NewItem
{
    public class CreateNewItemDto
    {
        [Required]
        [StringLength(250)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Summary { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Author { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }
    }
}
