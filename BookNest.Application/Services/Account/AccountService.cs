using System.IdentityModel.Tokens.Jwt;
using BookNest.Application.Interface.Account;
using BookNest.Domain.Common.Config;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using BookNest.Domain.Common.Helpers;
using BookNest.Domain.Interfaces.Account;
using BookNest.Domain.Model;
using BookNest.Domain.Model.DbModel;

namespace BookNest.Application.Services.Account
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _repository;
        private readonly GoogleAuthConfig _googleConfig;

        private static readonly ConfigurationManager<OpenIdConnectConfiguration> GoogleConfigurationManager =
            new ConfigurationManager<OpenIdConnectConfiguration>(
                "https://accounts.google.com/.well-known/openid-configuration",
                new OpenIdConnectConfigurationRetriever());

        public AccountService(IAccountRepository repository, IOptions<GoogleAuthConfig> googleConfig)
        {
            _repository = repository;
            _googleConfig = googleConfig.Value;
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
            const string GoogleProvider = "Google";

            if (externalLogin == null
                || string.IsNullOrWhiteSpace(externalLogin.IdToken)
                || !string.Equals(externalLogin.Provider, GoogleProvider, StringComparison.OrdinalIgnoreCase))
            {
                return new DBResponseModel { Success = false, Message = "Unsupported external provider or missing token" };
            }

            var clientId = _googleConfig.ClientId;
            if (string.IsNullOrWhiteSpace(clientId))
            {
                // Fail closed when the provider has not been configured.
                return new DBResponseModel { Success = false, Message = "External login is not configured" };
            }

            JwtSecurityToken? jwtToken;
            try
            {
                var oidcConfig = await GoogleConfigurationManager.GetConfigurationAsync(CancellationToken.None);

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuers = new[] { "https://accounts.google.com", "accounts.google.com" },
                    ValidateAudience = true,
                    ValidAudience = clientId,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(2),
                    RequireSignedTokens = true,
                    RequireExpirationTime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKeys = oidcConfig.SigningKeys,
                    ValidAlgorithms = new[] { SecurityAlgorithms.RsaSha256 }
                };

                var handler = new JwtSecurityTokenHandler();
                handler.ValidateToken(externalLogin.IdToken, validationParameters, out var validatedToken);
                jwtToken = validatedToken as JwtSecurityToken;
            }
            catch (Exception)
            {
                return new DBResponseModel { Success = false, Message = "Invalid external token" };
            }

            if (jwtToken == null)
            {
                return new DBResponseModel { Success = false, Message = "Invalid external token" };
            }

            var email = jwtToken.Claims.FirstOrDefault(c => c.Type == "email")?.Value;
            var emailVerified = jwtToken.Claims.FirstOrDefault(c => c.Type == "email_verified")?.Value;
            var name = jwtToken.Claims.FirstOrDefault(c => c.Type == "name")?.Value;
            var providerUserId = jwtToken.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(providerUserId))
            {
                return new DBResponseModel { Success = false, Message = "Invalid token claims" };
            }

            if (!string.Equals(emailVerified, "true", StringComparison.OrdinalIgnoreCase))
            {
                return new DBResponseModel { Success = false, Message = "External account email is not verified" };
            }

            return await _repository.ExternalLogin(email, name ?? email, GoogleProvider, providerUserId);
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
