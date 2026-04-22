
using API.DTOS;

namespace API.services
{
  public interface IAuthService
    {
        Task<(bool success, string message, AuthResponseDto? data)> RegisterAsync(RegisterDto dto);
        Task<(bool success, string message, AuthResponseDto? data)> LoginAsync(LoginDto dto);
        Task<(bool success, string message, AuthResponseDto? data)> GoogleLoginAsync(GoogleLoginDto dto);
        Task<(bool success, string message)> ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<(bool success, string message)> VerifyOtpAsync(VerifyOtpDto dto);
        Task<(bool success, string message)> ResetPasswordAsync(ResetPasswordDto dto);
        Task<(bool success, string message)> ChangePasswordAsync(int userId, ChangePasswordDto dto);
        Task<(bool success, string message, AuthResponseDto? data)> RefreshTokenAsync(string refreshToken);
        Task<(bool success, string message)> LogoutAsync(string refreshToken);
    }
}