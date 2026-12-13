using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTOs.Auth.Token
{
    public class RefreshTokenDTO
    {
        public int UserID { get; set; }
        public string RefreshTokenHash { get; set; }
        public DateTime ExpiresAt { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public string? RevokedByIp { get; set; }
    }
}
