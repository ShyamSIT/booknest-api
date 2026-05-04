using System.IdentityModel.Tokens.Jwt;
using BookNest.Application.Interface.Account;
using BookNest.Domain.Common.Helpers;
using BookNest.Domain.Interfaces.Account;
using BookNest.Domain.Model;
using BookNest.Domain.Model.DbModel;

namespace BookNest.Application.Services.Account
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _repository;

        public AccountService(IAccountRepository repository)
        {
            _repository = repository;
        }

        public Task<DBResponseModel> LoginUser(LoginUserDTO loginUser)
        {
           return _repository.LoginUser(loginUser);
        }

        public Task<UserModel> ValidatePasswordToken(ResetPasswordModel resetPassword)
        {
           return _repository.ValidatePasswordToken(resetPassword);
        }

        public async Task<DBResponseModel> ExternalLogin(ExternalLoginDTO externalLogin)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(externalLogin.IdToken);

            var email = jwtToken.Claims.FirstOrDefault(c => c.Type == "email")?.Value;
            var name = jwtToken.Claims.FirstOrDefault(c => c.Type == "name")?.Value;
            var providerUserId = jwtToken.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(providerUserId))
            {
                return new DBResponseModel { Success = false, Message = "Invalid token claims" };
            }

            return await _repository.ExternalLogin(email, name ?? email, externalLogin.Provider, providerUserId);
        }

        public Task SaveRefreshToken(long userId, string refreshToken, DateTime expiry)
        {
            return _repository.SaveRefreshToken(userId, refreshToken, expiry);
        }

        public Task<Users?> GetUserByRefreshToken(string refreshToken)
        {
            return _repository.GetUserByRefreshToken(refreshToken);
        }
    }
}
