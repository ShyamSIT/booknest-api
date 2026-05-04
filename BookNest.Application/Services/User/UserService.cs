using BookNest.Application.Interface.User;
using BookNest.Domain.Common.Helpers;
using BookNest.Domain.Interfaces.User;
using BookNest.Domain.Model;
using BookNest.Domain.Common.Config;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookNest.Application.Services.User
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public Task<List<UserModel>> GetUsers()
        {
            return _repository.GetUsers();
        }

        public Task<DBResponseModel> CreateUser(RegisterUserDTO registerUser)
        {
            return _repository.CreateUser(registerUser);
        }

        public Task<UserModel> GetUserByEmail(string email)
        {
            return _repository.GetUserByEmail(email);
        }

        public Task<UserModel> GetUserById(long UserId)
        {
            return _repository.GetUserById(UserId);
        }
        public Task<bool> SetEmailVerifyToken(long UserId, string token, DateTime? Expiry)
        { 
            return _repository.SetEmailVerifyToken(UserId, token, Expiry);
        }

        public Task<DBResponseModel> VerifyEmail(string email, string otp)
        {
            return _repository.VerifyEmail(email, otp);
        }

        public async Task<string?> SendVerificationOtp(string email)
        {
            var user = await _repository.GetUserByEmail(email);
            if (user == null) return null;

            // Generate 6 digit OTP
            string otp = new Random().Next(100000, 999999).ToString();
            var expiry = DateTime.Now.AddMinutes(10);

            // Save OTP to DB
            await _repository.SetEmailVerifyToken(user.UserId, otp, expiry);

            return otp;
        }

        public Task<bool> SetPasswordResetToken(long UserId, string token, DateTime? Expiry)
        {
            return _repository.SetPasswordResetToken(UserId, token, Expiry);
        }

        public Task<bool> UpdatePassword(long UserId, string password)
        {
            return _repository.UpdatePassword(UserId, password);
        }
    }
}
