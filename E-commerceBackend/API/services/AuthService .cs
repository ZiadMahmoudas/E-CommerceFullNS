using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using API.DTOS;
using API.Entities;
using API.Entities.persons;
using API.Entities.tokens;
using API.Repo.interfaceRepo;
using API.services.interfaceService;
using Google.Apis.Auth;
using Microsoft.IdentityModel.Tokens;

namespace API.services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepo _authRepo;
        private readonly IEmailOTPService _emailService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IAuthRepo authRepo,
            IEmailOTPService emailService,
            IConfiguration configuration,
            ILogger<AuthService> logger)
        {
            _authRepo = authRepo;
            _emailService = emailService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<(bool success, string message, AuthResponseDto? data)> RegisterAsync(RegisterDto dto)
        {
            try
            {
                if (await _authRepo.UserExistsAsync(dto.Email))
                {
                    return (false, "Email already registered", null);
                }

                var person = new Persons
                {
                    UserName = dto.UserName.Trim(),
                    Email = dto.Email.Trim().ToLower(),
                    PasswordHash = HashPasswordWithPepper(dto.Password),
                    PasswordSalt = string.Empty,
                    Role = "User"
                };

                var createdUser = await _authRepo.CreateUserAsync(person);

                _ = Task.Run(() => _emailService.SendWelcomeEmailAsync(createdUser.Email, createdUser.UserName));

                var authResponse = await GenerateAuthResponse(createdUser);
                return (true, "Registration successful", authResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Registration error: {ex.Message}");
                return (false, "An error occurred during registration", null);
            }
        }

        public async Task<(bool success, string message, AuthResponseDto? data)> LoginAsync(LoginDto dto)
        {
            try
            {
                var user = await _authRepo.GetUserByEmailAsync(dto.Email);

                if (user == null)
                {
                    return (false, "Invalid email or password", null);
                }

                if (!VerifyPasswordWithPepper(dto.Password, user.PasswordHash))
                {
                    return (false, "Invalid email or password", null);
                }

                var authResponse = await GenerateAuthResponse(user);
                return (true, "Login successful", authResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Login error: {ex.Message}");
                return (false, "An error occurred during login", null);
            }
        }

        public async Task<(bool success, string message, AuthResponseDto? data)> GoogleLoginAsync(GoogleLoginDto dto)
        {
            try
            {
                var payload = await GoogleJsonWebSignature.ValidateAsync(dto.GoogleToken, new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { _configuration["Google:ClientId"]! }
                });

                if (payload == null)
                {
                    return (false, "Invalid Google token", null);
                }

                var existingUser = await _authRepo.GetUserByGoogleIdAsync(payload.Subject);

                if (existingUser != null)
                {
                    var authResponse = await GenerateAuthResponse(existingUser);
                    return (true, "Login successful", authResponse);
                }

                var userByEmail = await _authRepo.GetUserByEmailAsync(payload.Email);

                if (userByEmail != null)
                {
                    await _authRepo.CreateGoogleUserAsync(new GoogleUser
                    {
                        PersonId = userByEmail.Id,
                        GoogleId = payload.Subject,
                        GoogleEmail = payload.Email
                    });

                    var authResponse = await GenerateAuthResponse(userByEmail);
                    return (true, "Google account linked successfully", authResponse);
                }

                var newUser = new Persons
                {
                    UserName = payload.Name ?? payload.Email.Split('@')[0],
                    Email = payload.Email.ToLower(),
                    PasswordHash = string.Empty,
                    PasswordSalt = string.Empty,
                    Role = "User",
                    ProfileImageUrl = payload.Picture ?? "https://res.cloudinary.com/dsqtrbbmw/image/upload/v1760612462/user_ei8llz.jpg"
                };

                var createdUser = await _authRepo.CreateUserAsync(newUser);

                await _authRepo.CreateGoogleUserAsync(new GoogleUser
                {
                    PersonId = createdUser.Id,
                    GoogleId = payload.Subject,
                    GoogleEmail = payload.Email
                });

                _ = Task.Run(() => _emailService.SendWelcomeEmailAsync(createdUser.Email, createdUser.UserName));

                var response = await GenerateAuthResponse(createdUser);
                return (true, "Registration successful", response);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Google login error: {ex.Message}");
                return (false, "An error occurred during Google login", null);
            }
        }

        public async Task<(bool success, string message)> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            try
            {
                var user = await _authRepo.GetUserByEmailAsync(dto.Email);

                if (user == null)
                {
                    return (true, "If the email exists, an OTP has been sent");
                }

                var otp = GenerateOtp();

                var passwordReset = new PendingPasswordChange
                {
                    Email = dto.Email.ToLower(),
                    Token = otp,
                    CreatedAt = DateTime.UtcNow,
                    Confirmed = false
                };

                await _authRepo.CreatePasswordResetRequestAsync(passwordReset);

                var emailSent = await _emailService.SendOtpEmailAsync(user.Email, user.UserName, otp);

                if (!emailSent)
                {
                    return (false, "Failed to send OTP email");
                }

                _ = Task.Run(() => _authRepo.DeleteExpiredPasswordResetsAsync());

                return (true, "OTP has been sent to your email");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Forgot password error: {ex.Message}");
                return (false, "An error occurred while processing your request");
            }
        }

        public async Task<(bool success, string message)> VerifyOtpAsync(VerifyOtpDto dto)
        {
            try
            {
                var request = await _authRepo.GetPasswordResetRequestAsync(dto.Email, dto.Otp);

                if (request == null)
                {
                    return (false, "Invalid or expired OTP");
                }

                return (true, "OTP verified successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Verify OTP error: {ex.Message}");
                return (false, "An error occurred while verifying OTP");
            }
        }

        public async Task<(bool success, string message)> ResetPasswordAsync(ResetPasswordDto dto)
        {
            try
            {
                var request = await _authRepo.GetPasswordResetRequestAsync(dto.Email, dto.Otp);

                if (request == null)
                {
                    return (false, "Invalid or expired OTP");
                }

                var user = await _authRepo.GetUserByEmailAsync(dto.Email);

                if (user == null)
                {
                    return (false, "User not found");
                }

                var newHash = HashPasswordWithPepper(dto.NewPassword);
                await _authRepo.ConfirmPasswordResetAsync(request.Id, newHash, string.Empty);

                await _authRepo.RevokeAllUserRefreshTokensAsync(user.Id);

                return (true, "Password reset successful");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Reset password error: {ex.Message}");
                return (false, "An error occurred while resetting password");
            }
        }

        public async Task<(bool success, string message)> ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            try
            {
                var user = await _authRepo.GetUserByIdAsync(userId);

                if (user == null)
                {
                    return (false, "User not found");
                }

                if (!VerifyPasswordWithPepper(dto.CurrentPassword, user.PasswordHash))
                {
                    return (false, "Current password is incorrect");
                }

                var newHash = HashPasswordWithPepper(dto.NewPassword);
                await _authRepo.UpdateUserPasswordAsync(userId, newHash, string.Empty);

                await _authRepo.RevokeAllUserRefreshTokensAsync(userId);

                return (true, "Password changed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Change password error: {ex.Message}");
                return (false, "An error occurred while changing password");
            }
        }

        public async Task<(bool success, string message, AuthResponseDto? data)> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                var token = await _authRepo.GetRefreshTokenAsync(refreshToken);

                if (token == null)
                {
                    return (false, "Invalid or expired refresh token", null);
                }

                var user = token.Persons;

                await _authRepo.RevokeRefreshTokenAsync(refreshToken);

                var authResponse = await GenerateAuthResponse(user);
                return (true, "Token refreshed successfully", authResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Refresh token error: {ex.Message}");
                return (false, "An error occurred while refreshing token", null);
            }
        }

        public async Task<(bool success, string message)> LogoutAsync(string refreshToken)
        {
            try
            {
                await _authRepo.RevokeRefreshTokenAsync(refreshToken);
                return (true, "Logged out successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Logout error: {ex.Message}");
                return (false, "An error occurred during logout");
            }
        }

        // ─── Helper Methods ───────────────────────────────────────────────

        private async Task<AuthResponseDto> GenerateAuthResponse(Persons user)
        {
            var accessToken = GenerateAccessToken(user);
            var refreshToken = await GenerateRefreshToken(user.Id);

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                User = new UserDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    Role = user.Role,
                    ProfileImageUrl = user.ProfileImageUrl
                }
            };
        }

        private string GenerateAccessToken(Persons user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<string> GenerateRefreshToken(int userId)
        {
            var randomBytes = new byte[32];
            RandomNumberGenerator.Fill(randomBytes);

            var token = Convert.ToBase64String(randomBytes);

            var refreshToken = new RefreshToken
            {
                Token = token,
                PersonId = userId,
                Created = DateTime.UtcNow,
                Expire = DateTime.UtcNow.AddDays(7),
                IsRevoke = false
            };

            await _authRepo.CreateRefreshTokenAsync(refreshToken);

            return token;
        }

        private string HashPasswordWithPepper(string password)
        {
            var pepper = _configuration["Security:Pepper"]!;
            var pepperedPassword = password + pepper;

            byte[] saltBytes = new byte[16];
            RandomNumberGenerator.Fill(saltBytes);

            using var pbkdf2 = new Rfc2898DeriveBytes(pepperedPassword, saltBytes, 100_000, HashAlgorithmName.SHA256);
            byte[] hashBytes = pbkdf2.GetBytes(32);

            byte[] result = new byte[48];
            Buffer.BlockCopy(saltBytes, 0, result, 0, 16);
            Buffer.BlockCopy(hashBytes, 0, result, 16, 32);

            return Convert.ToBase64String(result);
        }

        private bool VerifyPasswordWithPepper(string password, string storedHash)
        {
            var pepper = _configuration["Security:Pepper"]!;
            var pepperedPassword = password + pepper;

            byte[] storedBytes = Convert.FromBase64String(storedHash);

            byte[] saltBytes = new byte[16];
            Buffer.BlockCopy(storedBytes, 0, saltBytes, 0, 16);

            using var pbkdf2 = new Rfc2898DeriveBytes(pepperedPassword, saltBytes, 100_000, HashAlgorithmName.SHA256);
            byte[] hashBytes = pbkdf2.GetBytes(32);

            byte[] storedHashBytes = new byte[32];
            Buffer.BlockCopy(storedBytes, 16, storedHashBytes, 0, 32);

            return CryptographicOperations.FixedTimeEquals(hashBytes, storedHashBytes);
        }

        private static string GenerateOtp()
        {
            byte[] randomBytes = new byte[4];
            RandomNumberGenerator.Fill(randomBytes);
            int randomNumber = Math.Abs(BitConverter.ToInt32(randomBytes, 0));
            return (randomNumber % 1000000).ToString("D6");
        }
    }
}