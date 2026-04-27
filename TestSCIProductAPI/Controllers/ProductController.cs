using Microsoft.AspNetCore.Mvc;
using TestSCIProductAPI.Models;
using TestSCIProductAPI.Repositories;
using TestSCIProductAPI.Services;

namespace TestSCIProductAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repository;

    public ProductsController(IProductRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _repository.GetAllAsync();
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        
        if (product == null)
            return NotFound($"Product with Id {id} not found.");

        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Product product)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var newId = await _repository.AddAsync(product);
        product.Id = newId;

        return CreatedAtAction(nameof(GetById), new { id = newId }, product);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Product product)
    {
        if (id != product.Id)
            return BadRequest("ID in URL does not match ID in the body.");

        var existingProduct = await _repository.GetByIdAsync(id);
        if (existingProduct == null)
            return NotFound($"Product with Id {id} not found.");

        await _repository.UpdateAsync(product);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existingProduct = await _repository.GetByIdAsync(id);
        if (existingProduct == null)
            return NotFound($"Product with Id {id} not found.");

        await _repository.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("{id}/price/{currency}")]
    public async Task<IActionResult> GetProductPriceInCurrency(int id, string currency, [FromServices] IExchangeRateService exchangeRateService)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product == null)
            return NotFound($"Product with Id {id} not found.");

        try
        {
            var rate = await exchangeRateService.GetExchangeRateAsync("USD", currency.ToUpper());            
            var convertedPrice = product.Price * rate;

            return Ok(new 
            { 
                product.Id,
                product.Name,
                OriginalPriceUSD = product.Price,
                TargetCurrency = currency.ToUpper(),
                ExchangeRate = rate,
                ConvertedPrice = Math.Round(convertedPrice, 2)
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error communicating with external API: {ex.Message}");
        }
    }
}