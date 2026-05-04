using BookNest.Domain.Common.Config;
using BookNest.Domain.Common.Helpers;

namespace BookNest.Infrastructure.CommonService.JwtService
{
    public interface IJwtTokenService
    {
        AccessTokenModel GenerateToken(TokenModel userToken, JwtConfig jWTConfig);
        TokenModel GetTokenData(string jwtToken, JwtConfig jWTConfig);
        string GenerateRefreshToken();
    }
}
