using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DevOpsTicketSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserManagementRepository _userManagementRepository;

        public UsersController(
            IUserRepository userRepository,
            IUserManagementRepository userManagementRepository)
        {
            _userRepository = userRepository;
            _userManagementRepository = userManagementRepository;
        }

        // GET: api/users
        [HttpGet]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetUsers([FromQuery] GetUsersRequestDTO request)
        {
            try
            {
                var (users, totalCount) = await _userManagementRepository.GetAllUsersAsync(request);

                var userDTOs = users.Select(u => new UserResponseDTO
                {
                    UserId = u.UserId,
                    Username = u.Username,
                    Email = u.Email,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt,
                    LastLoginAt = u.LastLoginAt
                }).ToList();

                var response = new PaginatedUsersResponseDTO
                {
                    Users = userDTOs,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };

                return Ok(ApiResponse<PaginatedUsersResponseDTO>.SuccessResponse(response));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving users", ex.Message));
            }
        }

        // GET: api/users/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

                // Users can only view their own profile unless they're admin
                if (currentUserRole != "admin" && currentUserId != id)
                {
                    return Forbid();
                }

                var user = await _userRepository.GetUserByIdAsync(id);
                if (user == null)
                {
                    return NotFound(ApiResponse.ErrorResponse("User not found"));
                }

                var userDTO = new UserResponseDTO
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Role = user.Role,
                    IsActive = user.IsActive,
                    CreatedAt = user.CreatedAt,
                    UpdatedAt = user.UpdatedAt,
                    LastLoginAt = user.LastLoginAt
                };

                return Ok(ApiResponse<UserResponseDTO>.SuccessResponse(userDTO));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving user", ex.Message));
            }
        }

        // PUT: api/users/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            try
            {
                // Check if email/username already exists (excluding current user)
                if (!string.IsNullOrEmpty(request.Email))
                {
                    var emailExists = await _userManagementRepository.CheckEmailExistsAsync(request.Email, id);
                    if (emailExists)
                    {
                        return BadRequest(ApiResponse.ErrorResponse("Email already in use"));
                    }
                }

                if (!string.IsNullOrEmpty(request.Username))
                {
                    var usernameExists = await _userManagementRepository.CheckUsernameExistsAsync(request.Username, id);
                    if (usernameExists)
                    {
                        return BadRequest(ApiResponse.ErrorResponse("Username already in use"));
                    }
                }

                var updatedUser = await _userManagementRepository.UpdateUserAsync(id, request);

                // Create audit log
                var currentUserId = GetCurrentUserId();
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "USER_UPDATED",
                    "User",
                    id.ToString(),
                    null,
                    System.Text.Json.JsonSerializer.Serialize(request),
                    ipAddress
                );

                var userDTO = new UserResponseDTO
                {
                    UserId = updatedUser.UserId,
                    Username = updatedUser.Username,
                    Email = updatedUser.Email,
                    FirstName = updatedUser.FirstName,
                    LastName = updatedUser.LastName,
                    Role = updatedUser.Role,
                    IsActive = updatedUser.IsActive,
                    CreatedAt = updatedUser.CreatedAt,
                    UpdatedAt = updatedUser.UpdatedAt,
                    LastLoginAt = updatedUser.LastLoginAt
                };

                return Ok(ApiResponse<UserResponseDTO>.SuccessResponse(userDTO, "User updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error updating user", ex.Message));
            }
        }

        // DELETE: api/users/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                
                // Prevent self-deletion
                if (currentUserId == id)
                {
                    return BadRequest(ApiResponse.ErrorResponse("Cannot delete your own account"));
                }

                await _userManagementRepository.DeleteUserAsync(id);

                // Create audit log
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "USER_DELETED",
                    "User",
                    id.ToString(),
                    null,
                    null,
                    ipAddress
                );

                return Ok(ApiResponse.Success("User deleted successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error deleting user", ex.Message));
            }
        }

        // POST: api/users/{id}/restore
        [HttpPost("{id}/restore")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> RestoreUser(int id)
        {
            try
            {
                await _userManagementRepository.RestoreUserAsync(id);

                var currentUserId = GetCurrentUserId();
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "USER_RESTORED",
                    "User",
                    id.ToString(),
                    null,
                    null,
                    ipAddress
                );

                return Ok(ApiResponse.Success("User restored successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error restoring user", ex.Message));
            }
        }

        // PUT: api/users/{id}/password
        [HttpPut("{id}/password")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> ChangeUserPassword(int id, [FromBody] AdminChangePasswordRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
                await _userManagementRepository.UpdateUserPasswordAsync(id, passwordHash);

                var currentUserId = GetCurrentUserId();
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "USER_PASSWORD_RESET",
                    "User",
                    id.ToString(),
                    null,
                    "Password reset by admin",
                    ipAddress
                );

                return Ok(ApiResponse.Success("Password updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error updating password", ex.Message));
            }
        }

        // GET: api/users/role/{role}
        [HttpGet("role/{role}")]
        public async Task<IActionResult> GetUsersByRole(string role)
        {
            try
            {
                if (!new[] { "admin", "delivery", "devops" }.Contains(role.ToLower()))
                {
                    return BadRequest(ApiResponse.ErrorResponse("Invalid role"));
                }

                var users = await _userManagementRepository.GetUsersByRoleAsync(role);

                var userDTOs = users.Select(u => new UserResponseDTO
                {
                    UserId = u.UserId,
                    Username = u.Username,
                    Email = u.Email,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt,
                    LastLoginAt = u.LastLoginAt
                }).ToList();

                return Ok(ApiResponse<List<UserResponseDTO>>.SuccessResponse(userDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving users", ex.Message));
            }
        }

        // GET: api/users/statistics
        [HttpGet("statistics")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetUserStatistics()
        {
            try
            {
                var stats = await _userManagementRepository.GetUserStatisticsAsync();
                return Ok(ApiResponse<UserStatisticsDTO>.SuccessResponse(stats));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving statistics", ex.Message));
            }
        }

        // POST: api/users/bulk-status
        [HttpPost("bulk-status")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> BulkUpdateStatus([FromBody] BulkUpdateUserStatusRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                
                // Prevent self-deactivation
                if (!request.IsActive && request.UserIds.Contains(currentUserId))
                {
                    return BadRequest(ApiResponse.ErrorResponse("Cannot deactivate your own account"));
                }

                var updatedCount = await _userManagementRepository.BulkUpdateUserStatusAsync(request.UserIds, request.IsActive);

                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "BULK_USER_STATUS_UPDATE",
                    "User",
                    string.Join(",", request.UserIds),
                    null,
                    $"Set IsActive to {request.IsActive}",
                    ipAddress
                );

                return Ok(ApiResponse<object>.SuccessResponse(
                    new { UpdatedCount = updatedCount },
                    $"{updatedCount} users updated successfully"
                ));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error updating users", ex.Message));
            }
        }

        // GET: api/users/check-availability
        [HttpGet("check-availability")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> CheckAvailability([FromQuery] CheckAvailabilityRequestDTO request)
        {
            try
            {
                if (!string.IsNullOrEmpty(request.Email))
                {
                    var emailExists = await _userManagementRepository.CheckEmailExistsAsync(request.Email, request.ExcludeUserId);
                    var response = new CheckAvailabilityResponseDTO
                    {
                        IsAvailable = !emailExists,
                        Message = emailExists ? "Email already in use" : "Email available"
                    };
                    return Ok(ApiResponse<CheckAvailabilityResponseDTO>.SuccessResponse(response));
                }

                if (!string.IsNullOrEmpty(request.Username))
                {
                    var usernameExists = await _userManagementRepository.CheckUsernameExistsAsync(request.Username, request.ExcludeUserId);
                    var response = new CheckAvailabilityResponseDTO
                    {
                        IsAvailable = !usernameExists,
                        Message = usernameExists ? "Username already in use" : "Username available"
                    };
                    return Ok(ApiResponse<CheckAvailabilityResponseDTO>.SuccessResponse(response));
                }

                return BadRequest(ApiResponse.ErrorResponse("Either email or username must be provided"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error checking availability", ex.Message));
            }
        }

        // PUT: api/users/profile
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var currentUserId = GetCurrentUserId();

                var updateRequest = new UpdateUserRequestDTO
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Email = request.Email
                };

                // Check email availability if changing
                if (!string.IsNullOrEmpty(request.Email))
                {
                    var emailExists = await _userManagementRepository.CheckEmailExistsAsync(request.Email, currentUserId);
                    if (emailExists)
                    {
                        return BadRequest(ApiResponse.ErrorResponse("Email already in use"));
                    }
                }

                var updatedUser = await _userManagementRepository.UpdateUserAsync(currentUserId, updateRequest);

                var userDTO = new UserResponseDTO
                {
                    UserId = updatedUser.UserId,
                    Username = updatedUser.Username,
                    Email = updatedUser.Email,
                    FirstName = updatedUser.FirstName,
                    LastName = updatedUser.LastName,
                    Role = updatedUser.Role,
                    IsActive = updatedUser.IsActive,
                    CreatedAt = updatedUser.CreatedAt,
                    UpdatedAt = updatedUser.UpdatedAt,
                    LastLoginAt = updatedUser.LastLoginAt
                };

                return Ok(ApiResponse<UserResponseDTO>.SuccessResponse(userDTO, "Profile updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error updating profile", ex.Message));
            }
        }

        // PUT: api/users/change-password
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var user = await _userRepository.GetUserByIdAsync(currentUserId);

                if (user == null)
                {
                    return NotFound(ApiResponse.ErrorResponse("User not found"));
                }

                // Verify current password
                if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
                {
                    return BadRequest(ApiResponse.ErrorResponse("Current password is incorrect"));
                }

                // Update password
                var newPasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
                await _userManagementRepository.UpdateUserPasswordAsync(currentUserId, newPasswordHash);

                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "PASSWORD_CHANGED",
                    "User",
                    currentUserId.ToString(),
                    null,
                    "User changed own password",
                    ipAddress
                );

                return Ok(ApiResponse.Success("Password changed successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error changing password", ex.Message));
            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }
    }
}
