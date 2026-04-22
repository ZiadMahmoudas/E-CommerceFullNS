using API.Database;
using API.Entities;
using API.Entities.persons;
using API.Entities.tokens;
using API.Repo.interfaceRepo;
using Microsoft.EntityFrameworkCore;

namespace API.Repo
{
 public class AuthRepo : IAuthRepo
    {
        private readonly DataContext _context;

        public AuthRepo(DataContext context)
        {
            _context = context;
        }

        public async Task<Persons?> GetUserByEmailAsync(string email)
        {
            return await _context.Person
                .FirstOrDefaultAsync(p => p.Email.ToLower() == email.ToLower());
        }

        public async Task<Persons?> GetUserByIdAsync(int id)
        {
            return await _context.Person
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Persons?> GetUserByGoogleIdAsync(string googleId)
        {
            var googleUser = await _context.GoogleUsers
                .Include(g => g.Person)
                .FirstOrDefaultAsync(g => g.GoogleId == googleId);
            
            return googleUser?.Person;
        }

        public async Task<bool> UserExistsAsync(string email)
        {
            return await _context.Person
                .AnyAsync(p => p.Email.ToLower() == email.ToLower());
        }

        public async Task<Persons> CreateUserAsync(Persons person)
        {
            _context.Person.Add(person);
            await _context.SaveChangesAsync();
            return person;
        }

        public async Task<RefreshToken> CreateRefreshTokenAsync(RefreshToken refreshToken)
        {
            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();
            return refreshToken;
        }

        public async Task<RefreshToken?> GetRefreshTokenAsync(string token)
        {
            return await _context.RefreshTokens
                .Include(rt => rt.Persons)
                .FirstOrDefaultAsync(rt => rt.Token == token && !rt.IsRevoke && rt.Expire > DateTime.UtcNow);
        }

        public async Task RevokeRefreshTokenAsync(string token)
        {
            var refreshToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == token);
            
            if (refreshToken != null)
            {
                refreshToken.IsRevoke = true;
                await _context.SaveChangesAsync();
            }
        }

        public async Task RevokeAllUserRefreshTokensAsync(int userId)
        {
            var tokens = await _context.RefreshTokens
                .Where(rt => rt.PersonId == userId && !rt.IsRevoke)
                .ToListAsync();
            
            foreach (var token in tokens)
            {
                token.IsRevoke = true;
            }
            
            await _context.SaveChangesAsync();
        }

        public async Task<PendingPasswordChange> CreatePasswordResetRequestAsync(PendingPasswordChange request)
        {
            // Delete old requests for same email
            var oldRequests = await _context.PendingPasswordChanges
                .Where(p => p.Email.ToLower() == request.Email.ToLower())
                .ToListAsync();
            
            _context.PendingPasswordChanges.RemoveRange(oldRequests);
            
            _context.PendingPasswordChanges.Add(request);
            await _context.SaveChangesAsync();
            return request;
        }

        public async Task<PendingPasswordChange?> GetPasswordResetRequestAsync(string email, string otp)
        {
            return await _context.PendingPasswordChanges
                .FirstOrDefaultAsync(p => 
                    p.Email.ToLower() == email.ToLower() && 
                    p.Token == otp &&
                    !p.Confirmed &&
                    p.CreatedAt.AddMinutes(10) > DateTime.UtcNow);
        }

        public async Task ConfirmPasswordResetAsync(int requestId, string passwordHash, string passwordSalt)
        {
            var request = await _context.PendingPasswordChanges.FindAsync(requestId);
            if (request != null)
            {
                request.Confirmed = true;
                request.newPasswordHash = passwordHash;
                request.NewPasswordSalt = passwordSalt;
                
                var user = await GetUserByEmailAsync(request.Email);
                if (user != null)
                {
                    user.PasswordHash = passwordHash;
                    user.PasswordSalt = passwordSalt;
                }
                
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteExpiredPasswordResetsAsync()
        {
            var expiredRequests = await _context.PendingPasswordChanges
                .Where(p => p.CreatedAt.AddMinutes(10) < DateTime.UtcNow || p.Confirmed)
                .ToListAsync();
            
            _context.PendingPasswordChanges.RemoveRange(expiredRequests);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateUserPasswordAsync(int userId, string passwordHash, string passwordSalt)
        {
            var user = await _context.Person.FindAsync(userId);
            if (user != null)
            {
                user.PasswordHash = passwordHash;
                user.PasswordSalt = passwordSalt;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<GoogleUser> CreateGoogleUserAsync(GoogleUser googleUser)
        {
            _context.GoogleUsers.Add(googleUser);
            await _context.SaveChangesAsync();
            return googleUser;
        }
    }
}