
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class AdminSeedService
    {
        private readonly IMongoCollection<Admin> _adminCollection;
        private readonly IPasswordHasher<Admin> _passwordHasher;
        private readonly IConfiguration _configuration;

        public AdminSeedService(
            IOptions<MongoDbSettings> mongoDbSettings,
            IPasswordHasher<Admin> passwordHasher,
            IConfiguration configuration)
        {
            var settings = mongoDbSettings.Value;
            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);

            _adminCollection = database.GetCollection<Admin>(
                settings.AdminCollectionName);

            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        public async Task SeedAsync()
        {
            var email = _configuration["AdminSeed:Email"]?
                .Trim().ToLowerInvariant();

            var password = _configuration["AdminSeed:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "AdminSeed bilgileri User Secrets içerisinde bulunamadı.");
            }

            var existingAdmin = await _adminCollection
                .Find(x => x.Email == email)
                .FirstOrDefaultAsync();

            if (existingAdmin != null)
                return;

            var admin = new Admin
            {
                FirstName = _configuration["AdminSeed:FirstName"] ?? "Stayora",
                LastName = _configuration["AdminSeed:LastName"] ?? "Admin",
                Email = email,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            admin.PasswordHash = _passwordHasher.HashPassword(
                admin, password);

            await _adminCollection.InsertOneAsync(admin);
        }
    }
}
