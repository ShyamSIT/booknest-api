using BookNest.Domain.Common.Helpers;
using BookNest.Domain.Model;
using BookNest.Domain.Common.Config;
using BookNest.Domain.Model.DbModel;

namespace BookNest.Application.Interface.Account
{
    public interface IAccountService
    {
        Task<DBResponseModel> LoginUser(LoginUserDTO loginUser);
        Task<UserModel> ValidatePasswordToken(ResetPasswordModel resetPassword);
        Task<DBResponseModel> ExternalLogin(ExternalLoginDTO externalLogin);
        Task SaveRefreshToken(long userId, string refreshToken, DateTime expiry);
        Task<Users?> GetUserByRefreshToken(string refreshToken);
    }
}
