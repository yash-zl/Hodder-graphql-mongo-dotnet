// using ContosoPizzaAPI.Models;
// using ContosoPizzaAPI.Services;

// var builder = WebApplication.CreateBuilder(args);

// // Add services to the container.
// builder.Services.Configure<BookStoreDatabaseSettings>(
//     builder.Configuration.GetSection("MongoDatabase"));

// builder.Services.AddSingleton<BooksService>();
// builder.Services.AddControllers().AddJsonOptions(
//         options => options.JsonSerializerOptions.PropertyNamingPolicy = null);
// // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen();

// var app = builder.Build();

// // Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();
//     app.UseSwaggerUI();
// }

// app.UseHttpsRedirection();

// app.UseAuthorization();

// app.MapControllers();

// app.Run();


using ContosoPizzaAPI.Models;
using ContosoPizzaAPI.Services;
using ContosoPizzaAPI.GraphQL;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000") // Your React app URL
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Bind MongoDB settings (you already had this)
builder.Services.Configure<OrdersDatabaseSettings>(
    builder.Configuration.GetSection("MongoDatabase"));

// Register a single IMongoClient for the whole app (connection pooling & reuse)
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<OrdersDatabaseSettings>>().Value;
    return new MongoClient(settings.ConnectionString);
});

// Register your BooksService which now consumes IMongoClient
builder.Services.AddSingleton<OrdersService>();

builder.Services.AddControllers().AddJsonOptions(
    options => options.JsonSerializerOptions.PropertyNamingPolicy = null);

// GraphQL: register Hot Chocolate and the schema types
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddFiltering()
    .AddSorting()
    .AddType<DecimalType>(); // makes decimal -> Decimal scalar in GraphQL

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowFrontend");

app.UseHttpsRedirection();

// NO authorization middleware or [Authorize] usage — per your request

// Map GraphQL endpoint (POST /graphql) and built-in UI for dev
app.MapGraphQL();

// Keep your existing controllers
app.MapControllers();

app.Run();
