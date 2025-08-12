using ContosoPizzaAPI.Models;
using ContosoPizzaAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ContosoPizzaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrdersService _ordersService;

    public OrdersController(OrdersService ordersService) =>
        _ordersService = ordersService;

    [HttpGet]
    public async Task<List<Order>> Get(int pageNumber, int pageSize, bool asc, bool byprice) =>
        await _ordersService.GetAsync(pageNumber, pageSize, asc, byprice);

    [HttpGet("{id:length(24)}")]
    public async Task<ActionResult<Order>> Get(string id)
    {
        var order = await _ordersService.GetAsync(id);

        if (order is null)
        {
            return NotFound();
        }

        return order;
    }

    [HttpPost]
    public async Task<IActionResult> Post(Order newOrder)
    {
        await _ordersService.CreateAsync(newOrder);

        return CreatedAtAction(nameof(Get), new { id = newOrder.Id }, newOrder);
    }

    

    // [HttpPut("{id:length(24)}")]
    // public async Task<IActionResult> Update(string id, Order updatedOrder)
    // {
    //     var order = await _ordersService.GetAsync(id);

    //     if (order is null)
    //     {
    //         return NotFound();
    //     }

    //     updatedOrder.Id = order.Id;

    //     await _ordersService.UpdateAsync(id, updatedOrder);

    //     return NoContent();
    // }

    // [HttpDelete("{id:length(24)}")]
    // public async Task<IActionResult> Delete(string id)
    // {
    //     var order = await _ordersService.GetAsync(id);

    //     if (order is null)
    //     {
    //         return NotFound();
    //     }

    //     await _ordersService.RemoveAsync(id);

    //     return NoContent();
    // }
}