// using ContosoPizzaAPI.Models;
// using Microsoft.Extensions.Options;
// using MongoDB.Driver;

// namespace ContosoPizzaAPI.Services;

// public class BooksService
// {
//     private readonly IMongoCollection<Book> _booksCollection;

//     public BooksService(
//         IOptions<BookStoreDatabaseSettings> bookStoreDatabaseSettings)
//     {
//         Console.WriteLine("Initializing BooksService with settings:" + bookStoreDatabaseSettings.Value);
//         Console.WriteLine("ConnectionString: " + bookStoreDatabaseSettings.Value.ConnectionString);
//         Console.WriteLine("DatabaseName: " + bookStoreDatabaseSettings.Value.DatabaseName);
//         Console.WriteLine("BooksCollectionName: " + bookStoreDatabaseSettings.Value.BooksCollectionName);

//         var mongoClient = new MongoClient(
//             bookStoreDatabaseSettings.Value.ConnectionString);

//         var mongoDatabase = mongoClient.GetDatabase(
//             bookStoreDatabaseSettings.Value.DatabaseName);

//         _booksCollection = mongoDatabase.GetCollection<Book>(
//             bookStoreDatabaseSettings.Value.BooksCollectionName);
//     }

//     public async Task<List<Book>> GetAsync() =>
//         await _booksCollection.Find(_ => true).ToListAsync();

//     public async Task<Book?> GetAsync(string id) =>
//         await _booksCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

//     public async Task CreateAsync(Book newBook) =>
//         await _booksCollection.InsertOneAsync(newBook);

//     public async Task UpdateAsync(string id, Book updatedBook) =>
//         await _booksCollection.ReplaceOneAsync(x => x.Id == id, updatedBook);

//     public async Task RemoveAsync(string id) =>
//         await _booksCollection.DeleteOneAsync(x => x.Id == id);
// }

using ContosoPizzaAPI.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ContosoPizzaAPI.Services;

public class BooksService
{
    private readonly IMongoCollection<Book> _booksCollection;

    // Inject IMongoClient (singleton) and the typed settings
    public BooksService(IMongoClient mongoClient, IOptions<BookStoreDatabaseSettings> bookStoreDatabaseSettings)
    {
        var settings = bookStoreDatabaseSettings?.Value ?? throw new ArgumentNullException(nameof(bookStoreDatabaseSettings));

        Console.WriteLine("BooksService using DB: " + settings.DatabaseName);
        Console.WriteLine("Collection: " + settings.BooksCollectionName);

        var mongoDatabase = mongoClient.GetDatabase(settings.DatabaseName);
        _booksCollection = mongoDatabase.GetCollection<Book>(settings.BooksCollectionName);
    }

    public async Task<List<Book>> GetAsync() =>
        await _booksCollection.Find(_ => true).ToListAsync();

    public async Task<Book?> GetAsync(string id) =>
        await _booksCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Book newBook) =>
        await _booksCollection.InsertOneAsync(newBook);

    public async Task UpdateAsync(string id, Book updatedBook) =>
        await _booksCollection.ReplaceOneAsync(x => x.Id == id, updatedBook);

    public async Task RemoveAsync(string id) =>
        await _booksCollection.DeleteOneAsync(x => x.Id == id);
}
