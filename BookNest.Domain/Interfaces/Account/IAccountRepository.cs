using BookNest.Domain.Common.Helpers;
using BookNest.Domain.Model;
using BookNest.Domain.Model.DbModel;

namespace BookNest.Domain.Interfaces.Account
{
    public interface IAccountRepository
    {
        Task<DBResponseModel> LoginUser(LoginUserDTO loginUser);
        Task<UserModel> ValidatePasswordToken(ResetPasswordModel resetPassword);
        Task<DBResponseModel> ExternalLogin(string email, string name, string provider, string providerUserId);
        Task SaveRefreshToken(long userId, string refreshToken, DateTime expiry);
        Task<Users?> GetUserByRefreshToken(string refreshToken);
    }
}
