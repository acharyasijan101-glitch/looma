namespace LoomaBackend.DTOs
{
    public class CreateProductDTO
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public int ArtisanId { get; set; }
        public int StockQuantity { get; set; } = 0;
        public bool InStock { get; set; } = true;
    }

    public class UpdateProductDTO
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public string? Category { get; set; }
        public string? Region { get; set; }
        public int? StockQuantity { get; set; }
        public bool? InStock { get; set; }
        public bool? Featured { get; set; }
    }
}
