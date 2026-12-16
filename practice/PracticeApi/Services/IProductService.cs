using PracticeApi.Contracts;

namespace PracticeApi.Services;

public interface IProductService
{
    IEnumerable<ProductDto> GetAll();
    ProductDto? GetById(int id);
    ProductDto Create(CreateProductRequest req);
    ProductDto? Update(int id, UpdateProductRequest req);
    bool Delete(int id);
    (ProductDto? product, string? error, int status) Buy(int id, int quantity);
    ProductStats GetStats();
}