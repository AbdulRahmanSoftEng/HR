using BuisnessLogic;
using BuisnessLogic.Utilities;
using DataAccess.DTOs.Auth;
using DataAccess.DTOs.Auth.Token;
using DataAccess.DTOs.User;
using HRSystemApi.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace HRMSystem.Controllers.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly int Day = 7; // expiration of refresh token
        private readonly int Mins = 50; // expiration of Access token
        private readonly ILogger<AuthController> _logger;
        private readonly IConfiguration _configuration;

        public AuthController(ILogger<AuthController> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }


        // GET: api/User/Login
        [HttpPost("login")]
        [EnableRateLimiting("AuthLimiter")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult LoginUser([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username)
                || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest("Data is invalid");
            }

            try
            {
                // Attempt to retrieve the user from the database based on the provided username
                clsUser? user = BuisnessLogic.clsUser.LoginUser(request.Username);

                // If the user is not found or the password does not match, return Unauthorized
                if (user == null)
                    return Unauthorized("Invalid Credentials");

                // Verify the provided password against the stored password hash
                if (!user.VerifyPassword(request.Password))
                {
                    return Unauthorized("Invalid Credentials");
                }

                // If the user is found and the password matches, create claims for the user
                var claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                    new Claim(CustomClaimTypes.EmployeeId, user.EmployeeID.ToString()),
                    new Claim(ClaimTypes.Email, user.Username),
                    new Claim(ClaimTypes.Role, user.RoleName)
                };

                // Generate the JWT token using the claims and configuration settings
                var secretKey = _configuration["JwtSettings:SecretKey"];

                // Check if the secret key is null or empty and throw an exception if it is
                if (string.IsNullOrEmpty(secretKey))
                {
                    throw new InvalidOperationException(
                        "JwtSettings:SecretKey is not configured. ");
                }

                // Create a symmetric security key using the secret key
                var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey));

                // Create signing credentials using the security key and HMAC SHA256 algorithm
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                // Create the JWT token with the specified issuer, audience, claims, expiration, and signing credentials
                var token = new JwtSecurityToken(
                    issuer: "HRSystemApi",
                    audience: "HRSystemApiUsers",
                    claims: claims,
                    expires: DateTime.UtcNow.AddSeconds(Mins),
                    signingCredentials: creds
                );

                // Generate the access token and refresh token
                var accessToken = new JwtSecurityTokenHandler().WriteToken(token);
                var refreshToken = GenerateRefreshToken();

                // replace the refresh token in the database for the user before real-deploying the application
                user.RefreshToken = new RefreshToken(
                    new RefreshTokenDTO
                    {
                        UserID = user.UserID,
                        RefreshTokenHash = RefreshTokenHasher.HashToken(refreshToken),
                        ExpiresAt = DateTime.UtcNow.AddDays(Day)
                    }
                );

                if(!user.RefreshToken.Save())
                {
                    // Save the updated user with the new refresh token in the database
                    return StatusCode(
                       StatusCodes.Status500InternalServerError,
                       "An unexpected error occurred."
                   );
                }
               

                // return the access token and refresh token in the response
                return Ok(new DataAccess.DTOs.Auth.TokenResponse
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken
                });

            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred." + ex.Message
                    );
            }
        }


        // GET: api/User/Login
        [HttpPost("refresh")]
        [EnableRateLimiting("AuthLimiter")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Refresh([FromBody] RefreshRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username)
                || string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return BadRequest("Data is invalid");
            }

            try
            {
                // Attempt to retrieve the user from the database based on the provided username
                RefreshToken? refreshToken = BuisnessLogic.RefreshToken.GetRefreshTokenByUsername(request.Username);

                // If the user is not found or the password does not match, return Unauthorized
                if (refreshToken == null)
                {
                    return Unauthorized("Invalid refresh request");
                }

                if(refreshToken.RevokedAt != null)
                {
                    return Unauthorized("Refresh token is revoked");
                }

                //_logger.LogInformation("Refresh token {RefreshTokenHash}", user.RefreshTokenHash);
                //_logger.LogInformation("Date token {RefreshTokenExpiresAt}", user.RefreshTokenExpiresAt);
                if(refreshToken.ExpiresAt == null || refreshToken.ExpiresAt <= DateTime.UtcNow)
                {
                    return Unauthorized("Refresh token expired");
                }

                // Verify the provided password against the stored password hash
                if (!refreshToken.VerifyRefreshToken(request.RefreshToken))
                {
                    return Unauthorized("Invalid Credentials");
                }

                clsUser? user = BuisnessLogic.clsUser.LoginUser(request.Username);

                // If the user is found and the password matches, create claims for the user
                var claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                    new Claim(CustomClaimTypes.EmployeeId, user.EmployeeID.ToString()),
                    new Claim(ClaimTypes.Email, user.Username),
                    new Claim(ClaimTypes.Role, user.RoleName)
                };

                // Generate the JWT token using the claims and configuration settings
                var secretKey = _configuration["JwtSettings:SecretKey"];

                // Check if the secret key is null or empty and throw an exception if it is
                if (string.IsNullOrEmpty(secretKey))
                {
                    throw new InvalidOperationException(
                        "JwtSettings:SecretKey is not configured. ");
                }

                // Create a symmetric security key using the secret key
                var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey));

                // Create signing credentials using the security key and HMAC SHA256 algorithm
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                // Create the JWT token with the specified issuer, audience, claims, expiration, and signing credentials
                var token = new JwtSecurityToken(
                    issuer: "HRSystemApi",
                    audience: "HRSystemApiUsers",
                    claims: claims,
                    expires: DateTime.UtcNow.AddSeconds(Mins),
                    signingCredentials: creds
                );

                // Generate the access token and refresh token
                var _accessToken = new JwtSecurityTokenHandler().WriteToken(token);
                var _refreshToken = GenerateRefreshToken();

                // replace the refresh token in the database for the user before real-deploying the application
                user.RefreshToken = new RefreshToken(
                     new RefreshTokenDTO
                     {
                         UserID = user.UserID,
                         RefreshTokenHash = RefreshTokenHasher.HashToken(_refreshToken),
                         ExpiresAt = DateTime.UtcNow.AddDays(Day),
                         CreatedAt = DateTime.UtcNow
                     }
                 );

                if (!user.RefreshToken.Save())
                {
                    // Save the updated user with the new refresh token in the database
                    return StatusCode(
                       StatusCodes.Status500InternalServerError,
                       "An unexpected error occurred."
                   );
                }

                // return the access token and refresh token in the response
                return Ok(new DataAccess.DTOs.Auth.TokenResponse
                {
                    AccessToken = _accessToken,
                    RefreshToken = _refreshToken
                });

            }
            catch (Exception ex)
            {
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred." + ex.Message
                    );
            }
        }

        [HttpPost("logout")]
        [EnableRateLimiting("AuthLimiter")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Logout([FromBody] LogoutRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username)
               || string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return BadRequest("Data is invalid");
            }

            try
            {
                // Attempt to retrieve the user from the database based on the provided username
                RefreshToken? refreshToken = BuisnessLogic.RefreshToken.GetRefreshTokenByUsername(request.Username);

                if(refreshToken == null)
                {
                    return Ok();
                }

                if (!refreshToken.VerifyRefreshToken(request.RefreshToken))
                {
                    return Ok();
                }

                if(refreshToken.RefreshTokenRevoke(ip: HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown IP"))
                {
                    return Ok("Logged out successfully");
                }
                else
                {
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred."
                    );
                }

            }
            catch(Exception ex)
            {
                
                return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred." + ex.Message
                    );
            }
        }

        // This endpoint handles Refresh token generation every rotation.
        private static string GenerateRefreshToken()
        {
            var bytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
    }
}
