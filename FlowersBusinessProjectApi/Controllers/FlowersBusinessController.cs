using Microsoft.AspNetCore.Mvc;
using FlowersBusinessProjectApi.DTOs;
using FlowersBusinessProjectApi.Services;
using System.Threading.Tasks;
using FlowersBusinessProjectApi.DTOs.Assortment;
using FlowersBusinessProjectApi.DTOs.ClientList;
using FlowersBusinessProjectApi.DTOs.OrderList;

namespace FlowersBusinessProjectApi.Controller;

[ApiController]

[Route("api/[controller]")]

public class FlowersBusinessController : ControllerBase
{
    private readonly IFlowersService _service;

    public FlowersBusinessController(IFlowersService service)
    {
        _service = service;
    }
    
    // HttpGet, HttpPost, HttpPut, HttpDelete
    [HttpGet("get/product={id:int}")]
    public async Task<IActionResult> GetProductById(int id)
    {
        var product = await _service.GetProductByIdAsync(id);

        if (product is null)
            return NotFound(new { message = $"Продукт за таким ID не знайдено." });

        return Ok(product);
    }
    
    [HttpGet("get/client={id:int}")]
    public async Task<IActionResult> GetClientById(int id)
    {
        var client = await _service.GetClientByIdAsync(id);

        if (client is null)
            return NotFound(new { message = $"Клієнта за таким ID не знайдено." });

        return Ok(client);
    }
    
    [HttpGet("get/order={id:int}")]
    public async Task<IActionResult> GetOrderById(int id)
    {
        var order = await _service.GetOrderByIdAsync(id);

        if (order is null)
            return NotFound(new { message = $"Замовлення за таким ID не знайдено." });

        return Ok(order);
    }
    
    [HttpGet("get/products")]
    public async Task<IActionResult> GetAllProducts()
    {
        var products = await _service.GetAllProductsAsync();
        return Ok(products);
        
    }
    
    [HttpGet("get/clients")]
    public async Task<IActionResult> GetAllClients()
    {
        var clients = await _service.GetAllClientsAsync();
        return Ok(clients);
        
    }
    
    [HttpGet("get/orders")]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await _service.GetAllOrdersAsync();
        return Ok(orders);
        
    }

    [HttpPost("create/product/")]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
    {
        var product = await _service.CreateProductAsync(dto);

        if (product is null) return Conflict(new { message = "" });
        return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
    }
    
    [HttpPost("create/client/")]
    public async Task<IActionResult> AddClient([FromBody] AddClientDto dto)
    {
        var client = await _service.AddClientAsync(dto);

        if (client is null) return Conflict(new { message = "" });
        return CreatedAtAction(nameof(GetClientById), new { id = client.Id }, client);
    }
    
    [HttpPost("create/order/")]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
    {
        var order = await _service.CreateOrderAsync(dto);

        if (order is null) return Conflict(new { message = "" });
        return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
    }
    
    [HttpDelete("delete/product={id:int}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var success = await _service.DeleteProductAsync(id);
        return success ? NoContent() : NotFound();
    }
    
    [HttpDelete("delete/client={id:int}")]
    public async Task<IActionResult> BlockClient(int id)
    {
        var success = await _service.BlockClientAsync(id);
        return success ? NoContent() : NotFound();
    }
    
    [HttpDelete("delete/order={id:int}")]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var success = await _service.DeleteOrderAsync(id);
        return success ? NoContent() : NotFound();
    }
    
    
    // get/ - getById, showAll
    // create/
    // delete/
    // update/
    // main/ 
}
