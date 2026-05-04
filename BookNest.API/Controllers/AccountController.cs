using BookNest.Application.Interface.Account;
using BookNest.Application.Interface.User;
using BookNest.Domain.Common.Config;
using BookNest.Domain.Common.Helpers;
using BookNest.Domain.Model;
using BookNest.Infrastructure.CommonService.JwtService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using static BookNest.Infrastructure.CommonService.EmailService.EmailService;

namespace BookNest.API.Controllers
{
    [Route("api/account")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        #region variables
        private readonly IAccountService _accountService;
        private readonly IUserService _userService;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly JwtConfig _jwtConfig;
        private readonly SmtpSetting _smtpSettings;
        #endregion

        #region constructor
        public AccountController(IAccountService accountService, IUserService userService, IJwtTokenService jwtTokenService, IOptions<JwtConfig> jwtConfig,IOptions<SmtpSetting> smtpSetting)
        {
            _accountService = accountService;
            _userService = userService;
            _jwtTokenService = jwtTokenService;
            _jwtConfig = jwtConfig.Value;
            _smtpSettings = smtpSetting.Value;
        }
        #endregion

            #region login
            [HttpPost("login")]
            public async Task<ApiPostResponse<AuthResponseModel>> LoginUser(LoginUserDTO loginUser)
            {
                ApiPostResponse<AuthResponseModel> res = new();
                AuthResponseModel responseModel = new();
                var result = await _accountService.LoginUser(loginUser);
                if (result != null && result.Success)
                {
                    UserModel user = await _userService.GetUserByEmail(loginUser.Email);
                    AccessTokenModel accessToken = new();
                    if (user != null)
                    {
                        TokenModel token = new()
                        {
                            UserId = user.UserId,
                            UserName = user.UserName,
                            Email = user.Email
                        };

                        accessToken = _jwtTokenService.GenerateToken(token, _jwtConfig);
                    }

                    responseModel.AccessToken = accessToken.Token;
                    responseModel.User = user;

                    // Generate and save Refresh Token
                    var refreshToken = _jwtTokenService.GenerateRefreshToken();
                    await _accountService.SaveRefreshToken(user.UserId, refreshToken, DateTime.UtcNow.AddDays(7));
                
                    // Set refresh token in HttpOnly cookie
                    // DEV: Secure=false + SameSite=Lax for HTTP localhost.
                    // PROD: Change to Secure=true + SameSite=Strict.
                    Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.None,
                        Expires = DateTime.UtcNow.AddDays(7)
                    });
                }
                res.Data = responseModel;
                res.Success = result.Success;
                res.Message = result.Message;
                return res;
            }
            #endregion

        #region forget-password
        [HttpGet("forgot-password")]
        public async Task<DBResponseModel> ForgotPassword(string email)
        {
            DBResponseModel res = new();
            // verify the email 
            UserModel user = await _userService.GetUserByEmail(email);
            if (user != null)
            {
                //generate the token
                string token = _jwtTokenService.GenerateRefreshToken();
                var expiry = DateTime.UtcNow.AddMinutes(10);
                //save the token
                await _userService.SetPasswordResetToken(user.UserId, token, expiry);
                    
                //send reset password email link
                string resetLink = $"http://localhost:4200/auth/reset-password?Token={token}";
                EmailSetting setting = new()
                {
                    EmailEnableSsl = Convert.ToBoolean(_smtpSettings.EmailEnableSsl),
                    EmailHostName = _smtpSettings.EmailHostName ?? "",
                    EmailPassword = _smtpSettings.EmailPassword ?? "",
                    EmailAppPassword = _smtpSettings.EmailAppPassword ?? "",
                    EmailPort = Convert.ToInt32(_smtpSettings.EmailPort),
                    FromEmail = _smtpSettings.FromEmail ?? "",
                    FromName = _smtpSettings.FromName ?? "",
                    EmailUsername = _smtpSettings.EmailUsername ?? "",
                };

                await SendAsyncEmail(email,"","","Reset Password",resetLink,setting,"");
            }
            res.Success = true;
            res.Message = "done";
            return res;
        }
        #endregion

        #region reset-password
        [HttpPost("reset-password")] 
        public async Task<DBResponseModel> ResetPassword(ResetPasswordModel resetPasswordModel)
        {
            UserModel user = await _accountService.ValidatePasswordToken(resetPasswordModel);
            if (user == null)
            {
                return new DBResponseModel() { Success = false, Message = "token expiry" };
            }
           
            bool result = await _userService.UpdatePassword(user.UserId,resetPasswordModel.NewPassword);
            if (result == true)
            {
                return new DBResponseModel() { Success = true, Message = "Password has been reset" };
            }
            else
            {
                return new DBResponseModel() { Success = false, Message = "something went wrong"  };
            }
        }
        #endregion 

        #region external-login
        [HttpPost("external-login")]
        public async Task<ApiPostResponse<AuthResponseModel>> ExternalLogin(ExternalLoginDTO externalLogin)
        {
            ApiPostResponse<AuthResponseModel> res = new();
            AuthResponseModel responseModel = new();

            var externalResult = await _accountService.ExternalLogin(externalLogin);

            if (externalResult != null && externalResult.Success)
            {
                var user = await _userService.GetUserById(externalResult.Id ?? 0);
                if (user != null)
                {
                    TokenModel token = new()
                    {
                        UserId = user.UserId,
                        UserName = user.UserName,
                        Email = user.Email
                    };

                    var accessToken = _jwtTokenService.GenerateToken(token, _jwtConfig);

                    responseModel.AccessToken = accessToken.Token;
                    responseModel.User = user;

                    // Generate and save Refresh Token
                    var refreshToken = _jwtTokenService.GenerateRefreshToken();
                    await _accountService.SaveRefreshToken(user.UserId, refreshToken, DateTime.UtcNow.AddDays(7));

                    // Set refresh token in HttpOnly cookie
                    // DEV: Secure=false + SameSite=Lax for HTTP localhost.
                    // PROD: Change to Secure=true + SameSite=Strict.
                    Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.None,
                        Expires = DateTime.UtcNow.AddDays(7)
                    });

                    res.Success = true;
                    res.Message = externalResult.Message;
                }
                else
                {
                    res.Success = false;
                    res.Message = "User not found after external login";
                }
            }
            else
            {
                res.Success = false;
                res.Message = externalResult?.Message ?? "External login failed";
            }

            res.Data = responseModel;
            return res;
        }
        #endregion

        #region refresh-token
        [HttpPost("refresh-token")]
        public async Task<ApiPostResponse<AuthResponseModel>> RefreshToken()
        {
            ApiPostResponse<AuthResponseModel> res = new();
            AuthResponseModel responseModel = new();

            var refreshToken = Request.Cookies["refreshToken"];
            if (string.IsNullOrEmpty(refreshToken))
            {
                res.Success = false;
                res.Message = "Refresh token missing";
                return res;
            }

            var userEntity = await _accountService.GetUserByRefreshToken(refreshToken);
            if (userEntity == null)
            {
                res.Success = false;
                res.Message = "Invalid or expired refresh token";
                return res;
            }

            TokenModel token = new()
            {
                UserId = userEntity.Userid,
                UserName = userEntity.Username ?? "",
                Email = userEntity.Email ?? ""
            };

            var accessToken = _jwtTokenService.GenerateToken(token, _jwtConfig);

            // Rotate Refresh Token
            var newRefreshToken = _jwtTokenService.GenerateRefreshToken();
            await _accountService.SaveRefreshToken(userEntity.Userid, newRefreshToken, DateTime.UtcNow.AddDays(7));

            // DEV: Secure=false + SameSite=Lax for HTTP localhost.
            // PROD: Change to Secure=true + SameSite=Strict.
            Response.Cookies.Append("refreshToken", newRefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddDays(7)
            });

            responseModel.AccessToken = accessToken.Token;
            responseModel.User = new UserModel { 
                UserId = userEntity.Userid, 
                UserName = userEntity.Username ?? "", 
                Email = userEntity.Email ?? "" 
            };

            res.Success = true;
            res.Data = responseModel;
            return res;
        }
        #endregion
    }
}
