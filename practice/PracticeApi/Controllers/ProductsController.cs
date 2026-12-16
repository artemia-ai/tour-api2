using Microsoft.AspNetCore.Mvc;
using PracticeApi.Contracts;
using PracticeApi.Services;

namespace PracticeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service) => _service = service;

    [HttpGet]
    public ActionResult<IEnumerable<ProductDto>> GetAll() => Ok(_service.GetAll());

    [HttpGet("{id:int}")]
    public ActionResult<ProductDto> GetById(int id)
    {
        var product = _service.GetById(id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public ActionResult<ProductDto> Create([FromBody] CreateProductRequest req)
    {
        var product = _service.Create(req);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:int}")]
    public ActionResult<ProductDto> Update(int id, [FromBody] UpdateProductRequest req)
    {
        var product = _service.Update(id, req);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        return _service.Delete(id) ? NoContent() : NotFound();
    }

    [HttpPost("{id:int}/buy")]
    public ActionResult<ProductDto> Buy(int id, [FromBody] BuyRequest req)
    {
        var (product, error, status) = _service.Buy(id, req.Quantity);

        return status switch
        {
            200 => Ok(product),
            400 => BadRequest(error),
            404 => NotFound(error),
            409 => Conflict(error),
            _ => StatusCode(status)
        };
    }

    [HttpGet("stats")]
    public ActionResult<ProductStats> GetStats() => Ok(_service.GetStats());
}