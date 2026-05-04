using BookNest.Application.Interface.User;
using BookNest.Domain.Common.Helpers;
using BookNest.Domain.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using static BookNest.Infrastructure.CommonService.EmailService.EmailService;
namespace BookNest.API.Controllers
{
    [Route("api/user")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly BookNest.Domain.Common.Config.SmtpSetting _smtpSettings;

        public UserController(IUserService userService, Microsoft.Extensions.Options.IOptions<BookNest.Domain.Common.Config.SmtpSetting> smtpSetting)
        {
            _userService = userService;
            _smtpSettings = smtpSetting.Value;
        }

        [HttpPost("create-user")]
        public async Task<BaseApiResponse> CreateUser(RegisterUserDTO registerUser)
        {
            BaseApiResponse res = new();
            var result = await _userService.CreateUser(registerUser);
            res.Success = result.Success;
            res.Message = result.Message;
            
            if (result.Success)
            {
                // Send verification OTP after successful registration
                var otp = await _userService.SendVerificationOtp(registerUser.Email);
                if (!string.IsNullOrEmpty(otp))
                {
                    await SendOtpEmail(registerUser.Email, otp);
                }
            }
            
            return res;
        }

        [HttpPost("verify-email")]
        public async Task<BaseApiResponse> VerifyEmail(string email, string otp)
        {
            BaseApiResponse res = new();
            var result = await _userService.VerifyEmail(email, otp);
            res.Success = result.Success;
            res.Message = result.Message;
            return res;
        }

        [EnableRateLimiting("OtpPolicy")]
        [HttpPost("resend-otp")]
        public async Task<BaseApiResponse> ResendVerificationOtp(string email)
        {
            BaseApiResponse res = new();
            var otp = await _userService.SendVerificationOtp(email);
            
            if (!string.IsNullOrEmpty(otp))
            {
                await SendOtpEmail(email, otp);
                res.Success = true;
                res.Message = "A new verification OTP has been sent to your email.";
            }
            else
            {
                res.Success = false;
                res.Message = "User not found or unable to send OTP.";
            }
            
            return res;
        }

        private async Task SendOtpEmail(string email, string otp)
        {
            var setting = new EmailSetting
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

            string body = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset='utf-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                </head>
                <body style='font-family: ""Segoe UI"", Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8fafc;'>
                    <table width='100%' cellpadding='0' cellspacing='0' style='background-color: #f8fafc; padding: 40px 20px;'>
                        <tr>
                            <td align='center'>
                                <table width='100%' cellpadding='0' cellspacing='0' style='max-width: 600px; background-color: #ffffff; border-radius: 12px; box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1), 0 2px 4px -1px rgba(0, 0, 0, 0.06); overflow: hidden;'>
                                    <!-- Header -->
                                    <tr>
                                        <td style='background-color: #2563eb; padding: 30px; text-align: center;'>
                                            <h1 style='color: #ffffff; margin: 0; font-size: 28px; font-weight: 700; letter-spacing: 1px;'>BookNest</h1>
                                        </td>
                                    </tr>
                                    
                                    <!-- Body -->
                                    <tr>
                                        <td style='padding: 40px 30px;'>
                                            <h2 style='color: #1e293b; margin-top: 0; font-size: 24px; font-weight: 600;'>Verify your email address</h2>
                                            <p style='color: #475569; font-size: 16px; line-height: 1.6; margin-bottom: 25px;'>
                                                Welcome to BookNest! We're excited to have you on board. Please enter the following 6-digit verification code to complete your registration.
                                            </p>
                                            
                                            <!-- OTP Box -->
                                            <div style='background-color: #f1f5f9; border-radius: 8px; padding: 20px; text-align: center; margin-bottom: 25px;'>
                                                <span style='font-family: monospace; font-size: 36px; font-weight: 700; letter-spacing: 8px; color: #0f172a;'>
                                                    {otp}
                                                </span>
                                            </div>
                                            
                                            <p style='color: #64748b; font-size: 14px; line-height: 1.5; margin-bottom: 0;'>
                                                This code will expire in <strong>10 minutes</strong>. If you did not request this verification, please ignore this email.
                                            </p>
                                        </td>
                                    </tr>
                                    
                                    <!-- Footer -->
                                    <tr>
                                        <td style='background-color: #f8fafc; padding: 20px; text-align: center; border-top: 1px solid #e2e8f0;'>
                                            <p style='color: #94a3b8; font-size: 13px; margin: 0;'>
                                                &copy; {DateTime.UtcNow.Year} BookNest. All rights reserved.
                                            </p>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </body>
                </html>";

            _ = await SendAsyncEmail(email, "", "", "Email Verification - BookNest", body, setting, "");
        }

        [HttpGet("get-user-by-email")]
        public async Task<ApiPostResponse<UserModel>> GetUserDataByEmail(string email)
        {
            ApiPostResponse<UserModel> res = new();
            var result = await _userService.GetUserByEmail(email);
            res.Success = true;
            res.Message = "data get successfully";
            res.Data = result;
            return res;
        }

        [HttpGet("GetUsers")]
        public async Task<ApiResponse<UserModel>> List()
        {
            ApiResponse<UserModel> res = new ApiResponse<UserModel>();
            var result = await _userService.GetUsers();
            res.Success = true;
            res.Data = result;
            return res;
        }
    }
}
