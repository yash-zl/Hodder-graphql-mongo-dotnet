using ContosoPizzaAPI.Models;
using ContosoPizzaAPI.Services;

namespace ContosoPizzaAPI.GraphQL;

// Input DTO for create/update operations
public record OrderInput(string UserName, OrderItem[] OrderItems, string OrderType, DateTime? TimeDate, int TotalPrice);

public class Mutation
{
    public async Task<Order> CreateOrder(OrderInput input, [Service] OrdersService ordersService)
    {
        var order = new Order
        {
            UserName = input.UserName,
            OrderItems = input.OrderItems.ToList(),
            OrderType = input.OrderType,
            TimeDate = new DateTime(input.TimeDate?.Ticks ?? DateTime.UtcNow.Ticks),
            TotalPrice = input.TotalPrice
        };
        Console.WriteLine("Creating order: " + order.UserName + " - " + order.OrderType);
        await ordersService.CreateAsync(order);
        return order;
    }

    // public async Task<bool> UpdateOrder(string id, OrderInput input, [Service] OrdersService ordersService)
    // {
    //     var existing = await ordersService.GetAsync(id);
    //     if (existing is null) return false;

    //     var updated = new Order
    //     {
    //         Id = existing.Id,
    //         BookName = input.BookName,
    //         Price = input.Price,
    //         Category = input.Category,
    //         Author = input.Author
    //     };

    //     await ordersService.UpdateAsync(id, updated);
    //     return true;
    // }

    // public async Task<bool> DeleteBook(string id, [Service] BooksService ordersService)
    // {
    //     var existing = await ordersService.GetAsync(id);
    //     if (existing is null) return false;

    //     await ordersService.RemoveAsync(id);
    //     return true;
    // }
}
