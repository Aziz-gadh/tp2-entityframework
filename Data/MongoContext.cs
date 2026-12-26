using MongoDB.Driver;
using TP2.Models;

namespace TP2.Data;

public class MongoContext
{
    public IMongoCollection<Review> Reviews { get; }

    public MongoContext(IConfiguration config)
    {
        var client = new MongoClient("mongodb://localhost:27017");
        Reviews = client.GetDatabase("cinema").GetCollection<Review>("reviews");
    }
}