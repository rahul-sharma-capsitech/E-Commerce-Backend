using Microsoft.Extensions.Options;
using MongoDB.Driver;
using test_app.Models;

namespace test_app.Services
{
    public class SubCategoryService
    {
        private readonly IMongoCollection<SubCategory> _sub_categories;

        public SubCategoryService(IOptions<MongoDbSettings> settings)
        {
            var mongoClient = new MongoClient(settings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(settings.Value.DatabaseName);

            _sub_categories = mongoDatabase.GetCollection<SubCategory>("SubCategories");
        }

        public async Task<List<SubCategory>> GetAsync() =>
            await _sub_categories.Find(_ => true).ToListAsync();

        public async Task<SubCategory?> GetAsync(string id) =>
            await _sub_categories.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(SubCategory subCategory)
        {
            subCategory.CreatedAt = DateTime.UtcNow;
            subCategory.UpdatedAt = DateTime.UtcNow;
            await _sub_categories.InsertOneAsync(subCategory);
        }

        public async Task<bool> UpdateAsync(string id, SubCategory updatedSubCategory)
        {
            var existing = await _sub_categories.Find(x => x.Id == id).FirstOrDefaultAsync();

            if (existing == null) return false;

            updatedSubCategory.Id = id;
            updatedSubCategory.CreatedAt = existing.CreatedAt;
            updatedSubCategory.UpdatedAt = DateTime.UtcNow;

            var result = await _sub_categories.ReplaceOneAsync(x => x.Id == id, updatedSubCategory);

            return result.ModifiedCount > 0;
        }

        public async Task RemoveAsync(string id)
        {
            await _sub_categories.DeleteOneAsync(x => x.Id == id);
        }
    }
}
