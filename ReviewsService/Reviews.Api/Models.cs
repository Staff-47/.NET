using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Reviews.Api;

public class Review
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    public string ProductId { get; set; } = "";
    public string UserName { get; set; } = "";
    public int Stars { get; set; }
    public string Text { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public List<Comment> Comments { get; set; } = new();
}

public class Comment
{
    public string UserName { get; set; } = "";
    public string Text { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class DiscussionThread
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    public string ProductId { get; set; } = "";
    public string Topic { get; set; } = "";
    public BsonDocument Extra { get; set; } = new();
    public List<Message> Messages { get; set; } = new();
}

public class Message
{
    public string Author { get; set; } = "";
    public string Text { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
