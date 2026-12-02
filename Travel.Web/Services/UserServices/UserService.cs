using AutoMapper;
using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;
using System.Reflection;
using Travel.Web.DTOs.UserDtos;
using Travel.Web.Entities;
using Travel.Web.Settings;


namespace Travel.Web.Services.UserServices
{
    public class UserService : IUserService
    {
        private readonly IMongoCollection<AppUser> _users;
        private readonly IPasswordHasher<AppUser> _hasher;
        private readonly IMapper _mapper;

        public UserService(IMongoDatabase database, IDatabaseSettings databaseSettings,
                   IPasswordHasher<AppUser> hasher, IMapper mapper)
        {
            _users = database.GetCollection<AppUser>(databaseSettings.UserCollectionName);
            _hasher = hasher;
            _mapper = mapper;
        }
        public async Task<AppUser?> GetByIdAsync(string id)
        {
            return await _users.Find(u => u.Id == id).FirstOrDefaultAsync();
        }

        public async Task<AppUser?> RegisterAsync(RegisterDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            if (await _users.Find(u => u.Email == email).AnyAsync()) return null;

            var user = _mapper.Map<AppUser>(dto);
            user.Email = email;
            user.Role = "User";
            user.PasswordHash = _hasher.HashPassword(user, dto.Password);

            await _users.InsertOneAsync(user);
            return user;
        }

        public async Task<AppUser?> ValidateLoginAsync(LoginDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            var user = await _users.Find(u => u.Email == email).FirstOrDefaultAsync();
            if (user == null) return null;

            var result = _hasher.VerifyHashedPassword(user,user.PasswordHash, dto.Password);
            return result  == PasswordVerificationResult.Failed ? null : user;

        }
    }
}
