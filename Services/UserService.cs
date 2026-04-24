using Microsoft.Extensions.Options;
using MongoDB.Driver;
using test_app.DTOs.User;
using test_app.Models;

namespace test_app.Services
{
    public class UserService
    {
        private readonly IMongoCollection<User> _users;
        public UserService(IOptions<MongoDbSettings> settings)
        {
            var mongoClient = new MongoClient(settings.Value.ConnectionString);
            var database = mongoClient.GetDatabase(settings.Value.DatabaseName);

            _users = database.GetCollection<User>(settings.Value.UsersCollectionName);
        }

        public async Task<User?> GetByEmailAsync(string email) =>
        await _users.Find(x => x.Email == email).FirstOrDefaultAsync();

        public async Task CreateAsync(User user) =>
            await _users.InsertOneAsync(user);

        public async Task<User?> GetByIdAsync(string id)
        {
            return await _users.Find(x => x.Id == id).FirstOrDefaultAsync();
        }

        public async Task<User?> UpdateAsync(string id, UpdateProfileDto dto)
        {
            var updates = new List<UpdateDefinition<User>>();

            if (!string.IsNullOrEmpty(dto.Name))
                updates.Add(Builders<User>.Update.Set(x => x.Name, dto.Name));

            if (!string.IsNullOrEmpty(dto.Email))
                updates.Add(Builders<User>.Update.Set(x => x.Email, dto.Email));

            if (dto.TwoFactorEnabled.HasValue)
                updates.Add(Builders<User>.Update.Set(x => x.TwoFactorEnabled, dto.TwoFactorEnabled.Value));

            if (!updates.Any())
                return await _users.Find(x => x.Id == id).FirstOrDefaultAsync();

            var updateDef = Builders<User>.Update.Combine(updates);

            var result = await _users.FindOneAndUpdateAsync<User>(
                x => x.Id == id,
                updateDef,
                new FindOneAndUpdateOptions<User>
                {
                    ReturnDocument = ReturnDocument.After
                }
            );

            return result;
        }

        public async Task UpdateOtpAsync(string id, string otp)
        {
            var update = Builders<User>.Update
                .Set(x => x.OtpCode, otp)
                .Set(x => x.UpdatedAt, DateTime.UtcNow);

            await _users.UpdateOneAsync(x => x.Id == id, update);
        }

        public async Task ClearOtpAsync(string id)
        {
            var update = Builders<User>.Update
                .Set(x => x.OtpCode, null);

            await _users.UpdateOneAsync(x => x.Id == id, update);
        }
    }
}
