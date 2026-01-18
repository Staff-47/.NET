using MongoDB.Driver;
using Reviews.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var mongoConn = builder.Configuration.GetConnectionString("Mongo") ?? "mongodb://localhost:27017";
var mongoDbName = builder.Configuration["MongoDbName"] ?? "ReviewsDb";
var mongo = new MongoClient(mongoConn);
var db = mongo.GetDatabase(mongoDbName);
var reviews = db.GetCollection<Review>("Reviews");
var discussions = db.GetCollection<DiscussionThread>("Discussions");

var app = builder.Build();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }

app.MapGet("/api/reviews/{productId}", async (string productId) =>
{
    var list = await reviews.Find(r => r.ProductId == productId).ToListAsync();
    return Results.Ok(list);
});

app.MapPost("/api/reviews", async (Review review) =>
{
    review.CreatedAtUtc = DateTime.UtcNow;
    await reviews.InsertOneAsync(review);
    return Results.Created($"/api/reviews/{review.ProductId}", review);
});

app.MapPut("/api/reviews/{id}", async (string id, Review update) =>
{
    update.Id = id;
    var res = await reviews.ReplaceOneAsync(r => r.Id == id, update);
    return res.MatchedCount == 0 ? Results.NotFound() : Results.NoContent();
});

app.MapDelete("/api/reviews/{id}", async (string id) =>
{
    var res = await reviews.DeleteOneAsync(r => r.Id == id);
    return res.DeletedCount == 0 ? Results.NotFound() : Results.NoContent();
});

app.MapGet("/api/discussions/{productId}", async (string productId) =>
{
    var list = await discussions.Find(d => d.ProductId == productId).ToListAsync();
    return Results.Ok(list);
});

app.MapPost("/api/discussions", async (DiscussionThread t) =>
{
    await discussions.InsertOneAsync(t);
    return Results.Created($"/api/discussions/{t.ProductId}", t);
});

app.Run();
