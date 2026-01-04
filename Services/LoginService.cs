using Microsoft.Extensions.Options;
using MongoDB.Driver;
using ProjectMongoDB.Models;
using ProjectMongoDB.Settings;

namespace ProjectMongoDB.Services
{
    public class LoginService
    {
        private readonly IMongoCollection<LoginUser> _userCollection;

        public LoginService(IOptions<MongoDBSettings> mongoDBSettings)
        {
            var client = new MongoClient(mongoDBSettings.Value.ConnectionURI);
            var database = client.GetDatabase("wpu");
            _userCollection = database.GetCollection<LoginUser>("user");
        }

        // AUTHENTICATE USER
        public async Task<LoginUser?> Authenticate(string username, string password)
        {
            return await _userCollection
                .Find(u => u.Username == username && u.Password == password)
                .FirstOrDefaultAsync();
        }

        // Get User by Username
        public async Task<LoginUser?> GetByUsernameAsync(string username)
        {
            return await _userCollection
                .Find(u => u.Username == username)
                .FirstOrDefaultAsync();
        }

        // Get User by ID
        public async Task<LoginUser?> GetByIdAsync(string id)
        {
            return await _userCollection
                .Find(u => u.Id == id)
                .FirstOrDefaultAsync();
        }

        // Check if username exists
        public async Task<bool> UsernameExistsAsync(string username)
        {
            var user = await _userCollection.Find(u => u.Username == username).FirstOrDefaultAsync();
            return user != null;
        }

        // Register new user
        public async Task<(bool Success, string Message)> RegisterAsync(LoginUser newUser)
        {
            // Check if username already exists
            if (await UsernameExistsAsync(newUser.Username))
            {
                return (false, "Username sudah digunakan!");
            }

            newUser.Role = "user"; // Force role to user
            newUser.CreatedAt = DateTime.Now;

            await _userCollection.InsertOneAsync(newUser);
            return (true, "Registrasi berhasil! Silakan login.");
        }

        // Update Profile
        public async Task<bool> UpdateProfileAsync(string username, string fullName, string phone, string address)
        {
            var filter = Builders<LoginUser>.Filter.Eq(u => u.Username, username);
            var update = Builders<LoginUser>.Update
                .Set(u => u.FullName, fullName)
                .Set(u => u.Phone, phone)
                .Set(u => u.Address, address);

            var result = await _userCollection.UpdateOneAsync(filter, update);
            return result.ModifiedCount > 0;
        }

        // Update Profile Picture
        public async Task<bool> UpdateProfilePictureAsync(string username, string pictureUrl)
        {
            var filter = Builders<LoginUser>.Filter.Eq(u => u.Username, username);
            var update = Builders<LoginUser>.Update.Set(u => u.ProfilePicture, pictureUrl);

            var result = await _userCollection.UpdateOneAsync(filter, update);
            return result.ModifiedCount > 0;
        }

        // Change Password
        public async Task<(bool Success, string Message)> ChangePasswordAsync(string username, string oldPassword, string newPassword)
        {
            var user = await Authenticate(username, oldPassword);
            if (user == null)
            {
                return (false, "Password lama salah!");
            }

            var filter = Builders<LoginUser>.Filter.Eq(u => u.Username, username);
            var update = Builders<LoginUser>.Update.Set(u => u.Password, newPassword);

            var result = await _userCollection.UpdateOneAsync(filter, update);
            if (result.ModifiedCount > 0)
            {
                return (true, "Password berhasil diubah!");
            }
            return (false, "Gagal mengubah password");
        }

        // Get All Users (Admin)
        public async Task<List<LoginUser>> GetAllUsersAsync()
        {
            return await _userCollection.Find(_ => true).ToListAsync();
        }

        // Get Users by Role
        public async Task<List<LoginUser>> GetUsersByRole(string role)
        {
            return await _userCollection
                .Find(u => u.Role == role)
                .ToListAsync();
        }
    }
}
