using System.Threading.Tasks;
using GeekShopping.ProductAPI.Data.DTOs;
using GeekShopping.ProductAPI.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GeekShopping.ProductAPI.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private IProductRepository _repository;

    public ProductController(IProductRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDTO>>> FindAll()
    {
        var products = await _repository.FindAll();

        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDTO>> FindById(int id)
    {
        var product = await _repository.FindById(id);

        if (product == null) return NotFound();

        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDTO>> Create(ProductDTO dto)
    {
        if (dto == null) return BadRequest();

        var product = await _repository.Create(dto);

        return Ok(product);
    }

    [HttpPut]
    public async Task<ActionResult<ProductDTO>> Update(ProductDTO dto)
    {
        if (dto == null) return BadRequest();

        var product = await _repository.Update(dto);

        return Ok(product);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ProductDTO>> Delete(int id)
    {
        var result = await _repository.Delete(id);

        if (!result) return BadRequest();

        return Ok(result);
    }
}
