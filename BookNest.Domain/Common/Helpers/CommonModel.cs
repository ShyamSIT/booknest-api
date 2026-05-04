using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookNest.Domain.Common.Helpers
{
    public class CommonModel
    {

    }

    public class AccessTokenModel
    {
        public string Token { get; set; } = string.Empty;
        public int ExpiryTime { get; set; }
    }

    public class TokenModel
    {
        public long UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
    }

    public class ResponseModel
    {
        public int ErrorCode { get; set; }
        public string ErrorMsg { get; set; } = string.Empty;
    }

    public class DBResponseModel
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public long? Id { get; set; }
        public string? strId { get; set; }
    }

}
