using Microsoft.Extensions.Options;
using MongoDB.Driver;
using test_app.Models;

namespace test_app.Services
{
    public class CategoryService
    {
        private readonly IMongoCollection<Category> _categories;

        public CategoryService(IOptions<MongoDbSettings> settings)
        {
            var mongoClient = new MongoClient(settings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(settings.Value.DatabaseName);

            _categories = mongoDatabase.GetCollection<Category>("Categories");
        }

        public async Task<List<Category>> GetAsync() =>
            await _categories.Find(_ => true).ToListAsync();

        public async Task<Category?> GetAsync(string id) =>
            await _categories.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(Category category)
        {
            category.CreatedAt = DateTime.UtcNow;
            category.UpdatedAt = DateTime.UtcNow;
            await _categories.InsertOneAsync(category);
        }

        public async Task<bool> UpdateAsync(string id, Category updatedCategory)
        {
            var existing = await _categories.Find(x => x.Id == id)
                                  .FirstOrDefaultAsync();

            if (existing == null) return false;

            updatedCategory.Id = id;
            updatedCategory.CreatedAt = existing.CreatedAt;
            updatedCategory.UpdatedAt = DateTime.UtcNow;

            var result = await _categories.ReplaceOneAsync(x => x.Id == id, updatedCategory);

            return result.ModifiedCount > 0;
        }

        public async Task RemoveAsync(string id)
        {
            await _categories.DeleteOneAsync(x => x.Id == id);
        }
    }
}
