// using ContosoPizzaAPI.Models;
// using Microsoft.Extensions.Options;
// using MongoDB.Driver;

// namespace ContosoPizzaAPI.Services;

// public class OrdersService
// {
//     private readonly IMongoCollection<Order> _ordersCollection;

//     public OrdersService(
//         IOptions<OrderStoreDatabaseSettings> orderStoreDatabaseSettings)
//     {
//         Console.WriteLine("Initializing OrdersService with settings:" + orderStoreDatabaseSettings.Value);
//         Console.WriteLine("ConnectionString: " + orderStoreDatabaseSettings.Value.ConnectionString);
//         Console.WriteLine("DatabaseName: " + orderStoreDatabaseSettings.Value.DatabaseName);
//         Console.WriteLine("OrdersCollectionName: " + orderStoreDatabaseSettings.Value.OrdersCollectionName);

//         var mongoClient = new MongoClient(
//             orderStoreDatabaseSettings.Value.ConnectionString);

//         var mongoDatabase = mongoClient.GetDatabase(
//             orderStoreDatabaseSettings.Value.DatabaseName);

//         _ordersCollection = mongoDatabase.GetCollection<Order>(
//             orderStoreDatabaseSettings.Value.OrdersCollectionName);
//     }

//     public async Task<List<Order>> GetAsync() =>
//         await _ordersCollection.Find(_ => true).ToListAsync();

//     public async Task<Order?> GetAsync(string id) =>
//         await _ordersCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

//     public async Task CreateAsync(Order newOrder) =>
//         await _ordersCollection.InsertOneAsync(newOrder);

//     public async Task UpdateAsync(string id, Order updatedOrder) =>
//         await _ordersCollection.ReplaceOneAsync(x => x.Id == id, updatedOrder);

//     public async Task RemoveAsync(string id) =>
//         await _ordersCollection.DeleteOneAsync(x => x.Id == id);
// }

using ContosoPizzaAPI.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ContosoPizzaAPI.Services;

public class OrdersService
{


    private readonly IMongoCollection<Order> _ordersCollection;

    // Inject IMongoClient (singleton) and the typed settings
    public OrdersService(IMongoClient mongoClient, IOptions<OrdersDatabaseSettings> orderStoreDatabaseSettings)
    {
        var settings = orderStoreDatabaseSettings?.Value ?? throw new ArgumentNullException(nameof(orderStoreDatabaseSettings));

        Console.WriteLine("OrdersService using DB: " + settings.DatabaseName);
        Console.WriteLine("Collection: " + settings.OrdersCollectionName);

        var mongoDatabase = mongoClient.GetDatabase(settings.DatabaseName);
        _ordersCollection = mongoDatabase.GetCollection<Order>(settings.OrdersCollectionName);
    }

    public async Task<List<Order>> GetAsync(int pageNumber, int pageSize, bool asc, bool byprice) =>
        asc ? await _ordersCollection.Find(_ => true).Skip((pageNumber - 1) * pageSize).Limit(pageSize).SortBy(b => byprice ? b.TotalPrice : b.TimeDate).ToListAsync() :
        await _ordersCollection.Find(_ => true).Skip((pageNumber - 1) * pageSize).Limit(pageSize).SortByDescending(b => byprice ? b.TotalPrice : b.TimeDate).ToListAsync();

    public async Task<List<Order>> GetAsync() =>
        await _ordersCollection.Find(_ => true).ToListAsync();

    public async Task<Order?> GetAsync(string id) =>
        await _ordersCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Order newOrder) =>
        await _ordersCollection.InsertOneAsync(newOrder);

    public async Task<int> GetTotalPages(int pageSize) =>
        (int)Math.Ceiling((decimal)this.GetAsync().Result.Count / pageSize);
}

