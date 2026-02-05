using DockerWebApiMongoDemo_Test.Entities;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace DockerWebApiMongoDemo_Test.Data
{
    public class MongoDbService
    {
        private readonly IConfiguration _configuration;
        private readonly IMongoDatabase _database;
        public MongoDbService(IConfiguration configuration)
        {
            _configuration = configuration;
            //var connectionString = _configuration.GetConnectionString("DbConnection");
            //var mongoUrl = MongoUrl.Create(connectionString);
            //var mongoClient = new MongoClient(mongoUrl);
            //_database = mongoClient.GetDatabase(mongoUrl.DatabaseName);

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            string databaseName = _configuration.GetSection("MongoDB:DatabaseName").Value!;
            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);

        }

        public IMongoDatabase? Database => _database;
        public IMongoCollection<Customer> Customers =>
            _database.GetCollection<Customer>(_configuration.GetSection("MongoDB:CollectionName").Value!);
    }
}
