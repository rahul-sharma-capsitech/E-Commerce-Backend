using Microsoft.Extensions.Options;
using MongoDB.Driver;
using test_app.Models;

namespace test_app.Services
{
    public class ProductService
    {
        private readonly IMongoCollection<Product> _products;
        public ProductService(IOptions<MongoDbSettings> settings)
        {
            var mongoClient = new MongoClient(settings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(settings.Value.DatabaseName);

            _products = mongoDatabase.GetCollection<Product>("Products");
        }

        public async Task<List<Product>> GetAsync() =>
            await _products.Find(_ => true).ToListAsync();

        public async Task<Product?> GetAsync(string id) =>
            await _products.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(Product product){
            product.CreatedAt = DateTime.UtcNow;
            product.UpdatedAt = DateTime.UtcNow;
            await _products.InsertOneAsync(product);
        }

        public async Task<bool> UpdateAsync(string id, string userId, Product updatedProduct)
        {
            var existing = await _products.Find(x => x.Id == id && x.UserId == userId)
                                  .FirstOrDefaultAsync();

            if (existing == null) return false;

            if (string.IsNullOrEmpty(existing.UserId))
            {
                existing.UserId = userId;
            }
            if (existing.UserId != userId) return false;

            updatedProduct.Id = id;
            updatedProduct.UserId = existing.UserId;
            updatedProduct.CreatedAt = existing.CreatedAt;
            updatedProduct.UpdatedAt = DateTime.UtcNow;

            var result = await _products.ReplaceOneAsync(x => x.Id == id, updatedProduct);

            return result.ModifiedCount > 0;
        }

        public async Task RemoveAsync(string id, string userId)
        {
            await _products.DeleteOneAsync(x => x.Id == id && x.UserId == userId);
        }

        public async Task<List<Product>> GetByUserIdAsync(string userId) =>
            await _products.Find(x => x.UserId == userId).ToListAsync();
     
    }
}
