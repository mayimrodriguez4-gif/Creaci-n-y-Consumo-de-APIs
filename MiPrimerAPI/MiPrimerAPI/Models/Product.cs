namespace MiPrimerAPI.Models
{
    public class Product
    {
        public int Id { get; set; }          // Identificador único
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
    }
}
