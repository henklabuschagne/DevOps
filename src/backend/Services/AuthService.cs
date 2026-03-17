using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;
using DevOpsTicketSystem.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace DevOpsTicketSystem.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public AuthService(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<ApiResponse<LoginResponseDTO>> LoginAsync(LoginRequestDTO request, string? ipAddress)
        {
            try
            {
                // Find user by email or username
                User? user = null;
                
                if (request.EmailOrUsername.Contains("@"))
                {
                    user = await _userRepository.GetUserByEmailAsync(request.EmailOrUsername);
                }
                else
                {
                    user = await _userRepository.GetUserByUsernameAsync(request.EmailOrUsername);
                }

                if (user == null)
                {
                    await _userRepository.CreateAuditLogAsync(null, "LOGIN_FAILED", "User", request.EmailOrUsername, null, "User not found", ipAddress);
                    return ApiResponse<LoginResponseDTO>.ErrorResponse("Invalid credentials");
                }

                // Verify password
                if (!VerifyPassword(request.Password, user.PasswordHash))
                {
                    await _userRepository.CreateAuditLogAsync(user.UserId, "LOGIN_FAILED", "User", user.UserId.ToString(), null, "Invalid password", ipAddress);
                    return ApiResponse<LoginResponseDTO>.ErrorResponse("Invalid credentials");
                }

                // Generate tokens
                var accessToken = GenerateAccessToken(user);
                var refreshToken = GenerateRefreshToken();
                var refreshTokenExpiry = DateTime.UtcNow.AddDays(7);

                // Update refresh token in database
                await _userRepository.UpdateUserRefreshTokenAsync(user.UserId, refreshToken, refreshTokenExpiry);
                await _userRepository.UpdateUserLastLoginAsync(user.UserId);

                // Create audit log
                await _userRepository.CreateAuditLogAsync(user.UserId, "LOGIN_SUCCESS", "User", user.UserId.ToString(), null, null, ipAddress);

                var response = new LoginResponseDTO
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Role = user.Role,
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    ExpiresAt = DateTime.UtcNow.AddHours(1)
                };

                return ApiResponse<LoginResponseDTO>.SuccessResponse(response, "Login successful");
            }
            catch (Exception ex)
            {
                return ApiResponse<LoginResponseDTO>.ErrorResponse("An error occurred during login", ex.Message);
            }
        }

        public async Task<ApiResponse<LoginResponseDTO>> RefreshTokenAsync(RefreshTokenRequestDTO request)
        {
            try
            {
                var principal = GetPrincipalFromExpiredToken(request.RefreshToken);
                if (principal == null)
                {
                    return ApiResponse<LoginResponseDTO>.ErrorResponse("Invalid token");
                }

                var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    return ApiResponse<LoginResponseDTO>.ErrorResponse("Invalid token");
                }

                var user = await _userRepository.ValidateRefreshTokenAsync(userId, request.RefreshToken);
                if (user == null)
                {
                    return ApiResponse<LoginResponseDTO>.ErrorResponse("Invalid or expired refresh token");
                }

                // Generate new tokens
                var newAccessToken = GenerateAccessToken(user);
                var newRefreshToken = GenerateRefreshToken();
                var refreshTokenExpiry = DateTime.UtcNow.AddDays(7);

                await _userRepository.UpdateUserRefreshTokenAsync(user.UserId, newRefreshToken, refreshTokenExpiry);

                var response = new LoginResponseDTO
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Role = user.Role,
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshToken,
                    ExpiresAt = DateTime.UtcNow.AddHours(1)
                };

                return ApiResponse<LoginResponseDTO>.SuccessResponse(response, "Token refreshed successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<LoginResponseDTO>.ErrorResponse("An error occurred while refreshing token", ex.Message);
            }
        }

        public async Task<ApiResponse<UserResponseDTO>> RegisterAsync(RegisterRequestDTO request, string? ipAddress)
        {
            try
            {
                // Check if user already exists
                var existingUserByEmail = await _userRepository.GetUserByEmailAsync(request.Email);
                if (existingUserByEmail != null)
                {
                    return ApiResponse<UserResponseDTO>.ErrorResponse("Email already in use");
                }

                var existingUserByUsername = await _userRepository.GetUserByUsernameAsync(request.Username);
                if (existingUserByUsername != null)
                {
                    return ApiResponse<UserResponseDTO>.ErrorResponse("Username already in use");
                }

                // Hash password
                var passwordHash = HashPassword(request.Password);

                // Create user
                var user = new User
                {
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = passwordHash,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Role = request.Role,
                    IsActive = true
                };

                var createdUser = await _userRepository.CreateUserAsync(user);

                // Create audit log
                await _userRepository.CreateAuditLogAsync(null, "USER_REGISTERED", "User", createdUser.UserId.ToString(), null, $"New user: {createdUser.Username}", ipAddress);

                var response = new UserResponseDTO
                {
                    UserId = createdUser.UserId,
                    Username = createdUser.Username,
                    Email = createdUser.Email,
                    FirstName = createdUser.FirstName,
                    LastName = createdUser.LastName,
                    Role = createdUser.Role,
                    IsActive = createdUser.IsActive,
                    CreatedAt = createdUser.CreatedAt,
                    UpdatedAt = createdUser.UpdatedAt
                };

                return ApiResponse<UserResponseDTO>.SuccessResponse(response, "User registered successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<UserResponseDTO>.ErrorResponse("An error occurred during registration", ex.Message);
            }
        }

        public async Task<ApiResponse> LogoutAsync(int userId)
        {
            try
            {
                // Clear refresh token
                await _userRepository.UpdateUserRefreshTokenAsync(userId, string.Empty, DateTime.UtcNow);
                
                // Create audit log
                await _userRepository.CreateAuditLogAsync(userId, "LOGOUT", "User", userId.ToString());

                return ApiResponse.Success("Logged out successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse.ErrorResponse("An error occurred during logout", ex.Message);
            }
        }

        private string GenerateAccessToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT Secret Key not configured");
            var issuer = jwtSettings["Issuer"] ?? "DevOpsTicketSystem";
            var audience = jwtSettings["Audience"] ?? "DevOpsTicketSystem";

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("firstName", user.FirstName),
                new Claim("lastName", user.LastName)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT Secret Key not configured");

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = false, // Don't validate lifetime for refresh
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidAudience = jwtSettings["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            
            try
            {
                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);
                
                if (securityToken is not JwtSecurityToken jwtSecurityToken || 
                    !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    return null;
                }

                return principal;
            }
            catch
            {
                return null;
            }
        }

        private string HashPassword(string password)
        {
            // Using BCrypt for password hashing
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        private bool VerifyPassword(string password, string passwordHash)
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(password, passwordHash);
            }
            catch
            {
                return false;
            }
        }
    }
}
