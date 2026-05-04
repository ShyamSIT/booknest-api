using BookNest.Domain.Common.Helpers;
using BookNest.Domain.Data;
using BookNest.Domain.Interfaces.User;
using BookNest.Domain.Model;
using BookNest.Domain.Model.DbModel;
using BookNest.Infrastructure.CommonService.BaseRepository;
using BookNest.Infrastructure.CommonService.Dapper;
using Dapper;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace BookNest.Infrastructure.Repository.User
{
    public class UserRepository : BaseRepository, IUserRepository
    {
        private readonly AppDbContext _appDbContext;
        public UserRepository(DBContext dBContext, AppDbContext appDbContext) : base(dBContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<List<UserModel>> GetUsers()
        {
            //var query = @"SELECT * FROM users";  // If table is "Users"
            //var users = await QueryAsync<UserModel>(query, commandType: CommandType.Text);
            //return users.ToList();

            List<Users> users = await _appDbContext.Users.ToListAsync();
            List<UserModel> list = users.Select(x => new UserModel { 
                UserId = x.Userid,
                UserName = x.Username  ?? "",
                Email = x.Email ?? ""
            }).ToList();

            return list;
        }

        public async Task<DBResponseModel> CreateUser(RegisterUserDTO registerUser)
        {
            var response = new DBResponseModel();
            try
            {
                // 1. Check if user already exists
                var user = await _appDbContext.Users.FirstOrDefaultAsync(x => x.Email == registerUser.Email);

                if (user == null)
                {
                    // SCENARIO A: Brand New User - Create record
                    user = new Users
                    {
                        Username = registerUser.UserName,
                        Email = registerUser.Email,
                        Passwordhash = PasswordHasher.HashPassword(registerUser.Password),
                        Authprovider = "Local"
                    };
                    await _appDbContext.Users.AddAsync(user);
                    await _appDbContext.SaveChangesAsync();

                    response.Id = user.Userid;
                    response.Success = true;
                    response.Message = "User registered successfully";
                }
                else
                {
                    // SCENARIO B: User exists (e.g. via OAuth) - Add password to account
                    if (string.IsNullOrEmpty(user.Passwordhash))
                    {
                        user.Passwordhash = PasswordHasher.HashPassword(registerUser.Password);
                        // We keep the existing Authprovider but allow local login now
                        await _appDbContext.SaveChangesAsync();

                        response.Id = user.Userid;
                        response.Success = true;
                        response.Message = "Password added to your existing account successfully";
                    }
                    else
                    {
                        // SCENARIO C: User already has a password
                        response.Success = false;
                        response.Message = "Email is already registered";
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Registration failed: " + ex.Message;
            }
            return response;
        }

        public async Task<UserModel> GetUserByEmail(string email)
        {
            var user = await _appDbContext.Users.FirstOrDefaultAsync(x => x.Email == email);
            if (user == null) return null;

            return new UserModel
            {
                UserId = user.Userid,
                UserName = user.Username ?? "",
                Email = user.Email ?? ""
            };
        }

        public async Task<UserModel> GetUserById(long UserId)
        {
            var user = await _appDbContext.Users.FirstOrDefaultAsync(x => x.Userid == UserId);
            if (user == null) return null;

            return new UserModel
            {
                UserId = user.Userid,
                UserName = user.Username ?? "",
                Email = user.Email ?? ""
            };
        }

        public async Task<bool> SetEmailVerifyToken(long UserId, string token, DateTime? Expiry)
        {
            var user = await _appDbContext.Users.FirstOrDefaultAsync(x => x.Userid == UserId);
            if (user != null)
            {
                user.Emailverificationotp = token;
                user.Emailverificationotpexpiry = Expiry;
                await _appDbContext.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<DBResponseModel> VerifyEmail(string email, string otp)
        {
            var response = new DBResponseModel();
            var user = await _appDbContext.Users.FirstOrDefaultAsync(x => x.Email == email);

            if (user == null)
            {
                response.Success = false;
                response.Message = "User not found";
                return response;
            }

            if (user.Isemailverified)
            {
                response.Success = true;
                response.Message = "Email is already verified";
                return response;
            }

            if (user.Emailverificationotp == otp && user.Emailverificationotpexpiry > DateTime.Now)
            {
                user.Isemailverified = true;
                user.Emailverificationotp = null; // Clear OTP after success
                user.Emailverificationotpexpiry = null;
                await _appDbContext.SaveChangesAsync();

                response.Success = true;
                response.Message = "Email verified successfully";
            }
            else
            {
                response.Success = false;
                response.Message = "Invalid or expired OTP";
            }

            return response;
        }

        public async Task<bool> SetPasswordResetToken(long UserId, string token, DateTime? Expiry)  
        {
            var user = await _appDbContext.Users.FirstOrDefaultAsync(x => x.Userid == UserId);
            if (user != null)
            {
                user.Passwordresettoken = token;
                user.Passwordresettokenexpiry = Expiry;
                await _appDbContext.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> UpdatePassword(long UserId, string password)
        {
            var user = await _appDbContext.Users.FirstOrDefaultAsync(x => x.Userid == UserId);
            if (user != null)
            {
                user.Passwordhash = PasswordHasher.HashPassword(password);
                // Clear the reset token so it can't be used again
                user.Passwordresettoken = null;
                user.Passwordresettokenexpiry = null;
                
                await _appDbContext.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
