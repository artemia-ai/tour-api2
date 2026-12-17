using PracticeApi.Contracts;

namespace PracticeApi.Services;

public class ProductService : IProductService
{
    private readonly List<ProductDto> _products = new();
    private int _nextId = 1;

    public IEnumerable<ProductDto> GetAll() => _products;

    public ProductDto? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public ProductDto Create(CreateProductRequest req)
    {
        var product = new ProductDto(_nextId++, req.Name.Trim(), req.Price, req.Stock);
        _products.Add(product);
        return product;
    }

    public ProductDto? Update(int id, UpdateProductRequest req)
    {
        var existing = _products.FirstOrDefault(p => p.Id == id);
        if (existing is null) return null;

        var updated = existing with { Name = req.Name.Trim(), Price = req.Price, Stock = req.Stock };
        var index = _products.IndexOf(existing);
        _products[index] = updated;
        return updated;
    }

    public bool Delete(int id)
    {
        var existing = _products.FirstOrDefault(p => p.Id == id);
        if (existing is null) return false;
        _products.Remove(existing);
        return true;
    }

    public (ProductDto? product, string? error, int status) Buy(int id, int quantity)
    {
        if (quantity <= 0)
            return (null, "Количество должно быть больше 0", 400);

        var existing = _products.FirstOrDefault(p => p.Id == id);
        if (existing is null)
            return (null, "Товар не найден", 404);

        if (quantity > existing.Stock)
            return (null, "Недостаточно товара на складе", 409);

        var updated = existing with { Stock = existing.Stock - quantity };
        var index = _products.IndexOf(existing);
        _products[index] = updated;
        return (updated, null, 200);
    }

    public ProductStats GetStats()
    {
        if (_products.Count == 0)
            return new ProductStats(0, 0, 0, 0);

        return new ProductStats(
            _products.Count,
            _products.Sum(p => p.Stock),
            _products.Average(p => p.Price),
            _products.Max(p => p.Price));
    }
}