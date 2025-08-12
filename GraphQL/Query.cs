using ContosoPizzaAPI.Models;
using ContosoPizzaAPI.Services;
using HotChocolate;

namespace ContosoPizzaAPI.GraphQL;

public class Query
{
    public Task<List<Order>> GetOrders(int pageNumber, int pageSize, bool asc, bool byprice, [Service] OrdersService ordersService) =>
        ordersService.GetAsync(pageNumber, pageSize, asc, byprice);

    public Task<Order?> GetOrder(string id, [Service] OrdersService ordersService) =>
        ordersService.GetAsync(id);

    public Task<List<Order>> GetAllOrders([Service] OrdersService ordersService) =>
        ordersService.GetAsync();

    public Task<int> GetOrdersTotalPages(int pageSize, [Service] OrdersService ordersService) => ordersService.GetTotalPages(pageSize);
}
