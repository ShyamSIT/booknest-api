using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookNest.Domain.Model
{
    public  class AuthModel
    {
        
    }
    public class RegisterUserDTO
    {
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

    }

    public class LoginUserDTO
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class AuthResponseModel
    {
        public UserModel? User { get; set; }
        public string? AccessToken { get; set; }
    }

    public class ResetPasswordModel
    {
        public UserModel? User { get; set; }
        public string? Token { get; set; }
        public string? NewPassword { get; set; }
    }

    public class ExternalLoginDTO
    {
        public string Provider { get; set; } = string.Empty;
        public string IdToken { get; set; } = string.Empty;
    }
}
