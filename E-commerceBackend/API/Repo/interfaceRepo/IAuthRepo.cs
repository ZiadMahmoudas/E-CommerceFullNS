using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Entities;
using API.Entities.persons;
using API.Entities.tokens;

namespace API.Repo.interfaceRepo
{
    public interface IAuthRepo
    {
         Task<Persons?> GetUserByEmailAsync(string email);
        Task<Persons?> GetUserByIdAsync(int id);
        Task<Persons?> GetUserByGoogleIdAsync(string googleId);
        Task<bool> UserExistsAsync(string email);
        Task<Persons> CreateUserAsync(Persons person);
        Task<RefreshToken> CreateRefreshTokenAsync(RefreshToken refreshToken);
        Task<RefreshToken?> GetRefreshTokenAsync(string token);
        Task RevokeRefreshTokenAsync(string token);
        Task RevokeAllUserRefreshTokensAsync(int userId);
        Task<PendingPasswordChange> CreatePasswordResetRequestAsync(PendingPasswordChange request);
        Task<PendingPasswordChange?> GetPasswordResetRequestAsync(string email, string otp);
        Task ConfirmPasswordResetAsync(int requestId, string passwordHash, string passwordSalt);
        Task DeleteExpiredPasswordResetsAsync();
        Task UpdateUserPasswordAsync(int userId, string passwordHash, string passwordSalt);
        Task<GoogleUser> CreateGoogleUserAsync(GoogleUser googleUser);
    }
}