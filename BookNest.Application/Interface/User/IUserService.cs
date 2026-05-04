using BookNest.Domain.Common.Helpers;
using BookNest.Domain.Model;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookNest.Application.Interface.User
{
    public interface IUserService
    {
        Task<List<UserModel>> GetUsers();
        Task<DBResponseModel> CreateUser(RegisterUserDTO registerUser);
        Task<UserModel> GetUserByEmail(string email);
        Task<UserModel> GetUserById(long UserId);
        Task<bool> SetEmailVerifyToken(long UserId, string token, DateTime? Expiry);
        Task<DBResponseModel> VerifyEmail(string email, string otp);
        Task<string?> SendVerificationOtp(string email);
        Task<bool> SetPasswordResetToken(long UserId, string token, DateTime? Expiry);
        Task<bool> UpdatePassword(long UserId, string password);
    }
}
