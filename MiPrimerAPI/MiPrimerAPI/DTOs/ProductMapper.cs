using MiPrimerAPI.DTOs;
using MiPrimerAPI.Models;

namespace MiPrimerAPI.DTOs
{
    public static class ProductMapper
    {
        public static ProductDto ToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price
            };
        }

        public static Product ToEntity(ProductCreateDto dto)
        {
            return new Product
            {
                Name = dto.Name,
                Price = dto.Price
            };
        }

        public static void UpdateEntity(Product product, ProductUpdateDto dto)
        {
            product.Name = dto.Name;
            product.Price = dto.Price;
        }
    }
}
