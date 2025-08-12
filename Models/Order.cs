using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ContosoPizzaAPI.Models;

public class Order
{
    [BsonId]  // Maps to MongoDB _id field
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    public int? TotalPrice { get; set; }
    public string? UserName { get; set; }
    public string? OrderType { get; set; }
    public DateTime? TimeDate { get; set; }
    public List<OrderItem> OrderItems { get; set; }

}

public class OrderItem
{
    public int PizzaId { get; set; }
    public int Quantity { get; set; }
}