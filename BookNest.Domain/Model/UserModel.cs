using BookNest.Domain.Common.Helpers;

namespace BookNest.Domain.Model
{
    public class UserModel
    {
        public long UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? AuthProvider { get; set; }
        public string? ProviderUserId { get; set; }
    }
}
