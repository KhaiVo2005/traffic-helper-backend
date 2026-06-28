namespace traffic_helper_backend.DTOs.NewItem
{
    public class NewItemDto
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string CreatedAt { get; set; } = string.Empty;
    }
}
