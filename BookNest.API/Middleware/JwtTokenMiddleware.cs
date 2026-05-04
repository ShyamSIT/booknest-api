using BookNest.Domain.Common.Config;
using BookNest.Domain.Common.Helpers;
using BookNest.Infrastructure.CommonService.JwtService;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BookNest.API.Middleware
{
    public class JwtTokenMiddleware : IMiddleware
    {

        private readonly IJwtTokenService _jwtTokenService;
        private readonly JwtConfig _jwtConfig;

        public JwtTokenMiddleware(IJwtTokenService jwtTokenService,IOptions<JwtConfig> jwtConfig)
        {
            _jwtConfig = jwtConfig.Value;
            _jwtTokenService = jwtTokenService;
        }
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            string jwtToken = string.Empty;

            // Extract JWT token from Authorization header
            string authorizationHeader = context.Request.Headers[HeaderNames.Authorization].ToString();

            if (!string.IsNullOrEmpty(authorizationHeader) &&
                authorizationHeader.StartsWith(JwtBearerDefaults.AuthenticationScheme, StringComparison.OrdinalIgnoreCase))
            {
                jwtToken = authorizationHeader.Replace(JwtBearerDefaults.AuthenticationScheme + " ", "", StringComparison.OrdinalIgnoreCase);
            }

            // Validate JWT and populate context items
            if (!string.IsNullOrEmpty(jwtToken))
            {
                try
                {
                    TokenModel userTokenData = _jwtTokenService.GetTokenData(jwtToken, _jwtConfig);

                    // Store user info in HttpContext.Items for later usage in controllers/services
                    context.Items["UserId"] = userTokenData.UserId;
                    context.Items["Email"] = userTokenData.Email;
                    context.Items["UserName"] = userTokenData.UserName;
                }
                catch
                {
                    // If token extraction fails, we just continue. 
                    // [Authorize] attribute on controllers will handle unauthorized access.
                }
            }

            await next(context);
        }
    }
}

