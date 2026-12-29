
using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;
using Microsoft.Extensions.Options;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class AdminService : IAdminService
    {
        private readonly IMongoCollection<Admin> _adminCollection;
        private readonly IPasswordHasher<Admin> _passwordHasher;

        public AdminService(
            IOptions<MongoDbSettings> mongoDbSettings,
            IPasswordHasher<Admin> passwordHasher)
        {
            var settings = mongoDbSettings.Value;

            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);

            _adminCollection = database.GetCollection<Admin>(
                settings.AdminCollectionName);

            _passwordHasher = passwordHasher;
        }

        public async Task<Admin?> LoginAsync(
            string email,
            string password)
        {
            email = email.Trim().ToLowerInvariant();

            var admin = await _adminCollection
                .Find(x => x.Email.ToLower() == email && x.IsActive)
                .FirstOrDefaultAsync();

            if (admin == null)
                return null;

            var verification = _passwordHasher.VerifyHashedPassword(
                admin,
                admin.PasswordHash,
                password);

            if (verification == PasswordVerificationResult.Failed)
                return null;

            return admin;
        }
    }
}
