using BookNest.Domain.Common.Config;
using BookNest.Domain.Common.Helpers;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;


namespace BookNest.Infrastructure.CommonService.JwtService
{
    public class JwtTokenService : IJwtTokenService
    {
        public AccessTokenModel GenerateToken(TokenModel userToken, JwtConfig jWTConfig)
        {
            string serializeToken = JsonConvert.SerializeObject(userToken, Newtonsoft.Json.Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Name , serializeToken),
                new Claim(JwtRegisteredClaimNames.Sub , jWTConfig?.Subject ?? "")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jWTConfig?.Key ?? "")); 
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);

            var token = new JwtSecurityToken
                (
                    claims: claims,
                    expires: DateTime.Now.AddSeconds(60),
                    signingCredentials: creds
                );

            var accessToken = new AccessTokenModel
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiryTime = jWTConfig.ExpiryTime
            };
            
            return accessToken;

        }

        public TokenModel GetTokenData(string jwtToken, JwtConfig jWTConfig)
        {
            TokenModel? tokenModel = null;

            var tokenHandler = new JwtSecurityTokenHandler();
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jWTConfig?.Key ?? ""))
            };  

            var claimsPrincipal = tokenHandler.ValidateToken(jwtToken, validationParameters, out SecurityToken validatedToken);
            var data = claimsPrincipal.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Name)?.Value;
            if (data != null)
            {
                tokenModel = JsonConvert.DeserializeObject<TokenModel>(data);
            }

            return tokenModel!;
        }

        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
    }
}
