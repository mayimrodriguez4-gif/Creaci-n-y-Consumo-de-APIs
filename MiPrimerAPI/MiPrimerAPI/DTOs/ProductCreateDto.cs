namespace MiPrimerAPI.DTOs
{
    public class ProductCreateDto
    {
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
    }
}
