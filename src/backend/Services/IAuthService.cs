using DevOpsTicketSystem.DTOs;

namespace DevOpsTicketSystem.Services
{
    public interface IAuthService
    {
        Task<ApiResponse<LoginResponseDTO>> LoginAsync(LoginRequestDTO request, string? ipAddress);
        Task<ApiResponse<LoginResponseDTO>> RefreshTokenAsync(RefreshTokenRequestDTO request);
        Task<ApiResponse<UserResponseDTO>> RegisterAsync(RegisterRequestDTO request, string? ipAddress);
        Task<ApiResponse> LogoutAsync(int userId);
    }
}
