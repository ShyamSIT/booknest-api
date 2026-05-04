using BookNest.Domain.Common.Helpers;
using BookNest.Domain.Model;

namespace BookNest.Domain.Interfaces.User
{
    public interface IUserRepository
    {
        Task<List<UserModel>> GetUsers();
        Task<DBResponseModel> CreateUser(RegisterUserDTO registerUser);
        Task<UserModel> GetUserByEmail(string email);
        Task<UserModel> GetUserById(long UserId);
        Task<bool> SetEmailVerifyToken(long UserId, string token, DateTime? Expiry);
        Task<DBResponseModel> VerifyEmail(string email, string otp);
        Task<bool> SetPasswordResetToken(long UserId, string token, DateTime? Expiry);
        Task<bool> UpdatePassword(long UserId, string password);
    }
}
