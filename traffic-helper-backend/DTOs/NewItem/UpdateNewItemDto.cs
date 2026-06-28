using System.ComponentModel.DataAnnotations;

namespace traffic_helper_backend.DTOs.NewItem
{
    public class UpdateNewItemDto
    {
        [StringLength(250)]
        public string? Title { get; set; }

        [StringLength(500)]
        public string? Summary { get; set; }

        public string? Content { get; set; }

        [StringLength(100)]
        public string? Author { get; set; }

        public string? ImageUrl { get; set; }
    }
}
