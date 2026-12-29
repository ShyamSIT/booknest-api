using BookNest.Domain.Common.Helpers;
using BookNest.Domain.Interfaces.Account;
using BookNest.Domain.Model;
using BookNest.Domain.Data;
using BookNest.Domain.Model.DbModel;
using BookNest.Infrastructure.CommonService.BaseRepository;
using BookNest.Infrastructure.CommonService.Dapper;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System.Data;

namespace BookNest.Infrastructure.Repository.Account
{
    public class AccountRepository : BaseRepository, IAccountRepository
    {
        private readonly AppDbContext _appDbContext;
        public AccountRepository(DBContext dBContext, AppDbContext appDbContext) : base(dBContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<DBResponseModel> LoginUser(LoginUserDTO loginUser)
        {
            // Using EF Core for local login verification
            var user = await _appDbContext.Users.FirstOrDefaultAsync(x => x.Email == loginUser.Email);

            if (user != null && !string.IsNullOrEmpty(user.Passwordhash) && PasswordHasher.VerifyPassword(loginUser.Password, user.Passwordhash))
            {
                if (!user.Isemailverified)
                {
                    return new DBResponseModel
                    {
                        Success = false,
                        Message = "Please verify your email before logging in"
                    };
                }

                return new DBResponseModel
                {
                    Success = true,
                    Message = "Login successful",
                    Id = user.Userid
                };
            }

            return new DBResponseModel
            {
                Success = false,
                Message = "Invalid email or password"
            };
        }

        public async Task<UserModel> ValidatePasswordToken(ResetPasswordModel resetPassword)
        {
            // Find user with matching token and valid expiry
            var user = await _appDbContext.Users.FirstOrDefaultAsync(x => 
                x.Passwordresettoken == resetPassword.Token && 
                x.Passwordresettokenexpiry > DateTime.UtcNow);

            if (user == null) return null;

            return new UserModel
            {
                UserId = user.Userid,
                UserName = user.Username ?? "",
                Email = user.Email ?? ""
            };
        }

        public async Task<DBResponseModel> ExternalLogin(string email, string name, string provider, string providerUserId)
        {
            var response = new DBResponseModel();

            // 1. Check if user exists
            var user = await _appDbContext.Users.FirstOrDefaultAsync(x => x.Email == email);

            if (user == null)
            {
                // 2. Create new OAuth user
                user = new Users
                {
                    Username = name,
                    Email = email,
                    Authprovider = provider,
                    Provideruserid = providerUserId,
                    Isemailverified = true // OAuth emails are already verified
                };

                await _appDbContext.Users.AddAsync(user);
                await _appDbContext.SaveChangesAsync();

                response.Id = user.Userid;
                response.Success = true;
                response.Message = "New user account created successfully";
            }
            else
            {
                // 3. Link provider if not already linked (and it's a local user).
                // An account already bound to a provider identity must match the immutable provider subject.
                bool needsSave = false;

                if (string.IsNullOrEmpty(user.Authprovider) || user.Authprovider == "Local")
                {
                    user.Authprovider = provider;
                    user.Provideruserid = providerUserId;
                    needsSave = true;
                }
                else if (!string.Equals(user.Authprovider, provider, StringComparison.OrdinalIgnoreCase)
                    || (!string.IsNullOrEmpty(user.Provideruserid) && user.Provideruserid != providerUserId))
                {
                    response.Success = false;
                    response.Message = "External identity does not match the linked account";
                    return response;
                }
                else if (string.IsNullOrEmpty(user.Provideruserid))
                {
                    user.Provideruserid = providerUserId;
                    needsSave = true;
                }

                response.Id = user.Userid;
                
                if (!user.Isemailverified)
                {
                    user.Isemailverified = true; // Auto-verify if they login with OAuth
                    needsSave = true;
                }

                if (needsSave)
                {
                    await _appDbContext.SaveChangesAsync();
                }

                response.Success = true;
                response.Message = "User logged in successfully";
            }

            return response;
        }

        public async Task SaveRefreshToken(long userId, string refreshToken, DateTime expiry)
        {
            var user = await _appDbContext.Users.FirstOrDefaultAsync(x => x.Userid == userId);
            if (user != null)
            {
                user.Refreshtoken = refreshToken;
                user.Refreshtokenexpiry = expiry;
                await _appDbContext.SaveChangesAsync();
            }
        }

        public async Task<Users?> GetUserByRefreshToken(string refreshToken)
        {
            return await _appDbContext.Users.FirstOrDefaultAsync(x => x.Refreshtoken == refreshToken && x.Refreshtokenexpiry > DateTime.UtcNow);
        }
    }
}
