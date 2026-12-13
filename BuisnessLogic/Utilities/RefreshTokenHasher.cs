using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt;
namespace BuisnessLogic.Utilities
{
    public class RefreshTokenHasher
    {
        public static string HashToken(string token)
        {
            // Implement your token hashing logic here
            // For example, you can use a hashing algorithm like bcrypt or SHA256
            // This is a placeholder implementation
            return BCrypt.Net.BCrypt.HashPassword(token, workFactor : 12).ToString();
        }

        public static bool VerifyRefreshToken(string requestRefreshToken, string oldRefreshToken)
        {
            // Implement your request refresh token verification logic here
            // This is a placeholder implementation
            return BCrypt.Net.BCrypt.Verify(requestRefreshToken, oldRefreshToken );
        }
    }
}
