using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TP2.Models;

public class Review
{
    [BsonId] public ObjectId Id { get; set; }
    public Guid MovieId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public List<string> Tags { get; set; } = new();
    public bool Spoiler { get; set; }
    public DateTime CreatedAt { get; set; }
}