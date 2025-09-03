using Microsoft.EntityFrameworkCore;
using Domain.CM.Entities;
using Domain.CM.Interfaces;
using Frastructure.CM.Data;

namespace Frastructure.CM.Repositories
{
    public class EmailTokenRepository : IEmailTokenRepository
    {
        private readonly ApplicationDbContext _context;

        public EmailTokenRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<EmailToken?> GetByIdAsync(int id)
        {
            return await _context.EmailTokens.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<EmailToken?> GetByTokenAsync(string token)
        {
            return await _context.EmailTokens.FirstOrDefaultAsync(e => e.Token == token);
        }

        public async Task<EmailToken?> GetByUserIdAsync(int userId)
        {
            return await _context.EmailTokens
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<EmailToken>> GetExpiredTokensAsync()
        {
            var now = DateTime.UtcNow;
            return await _context.EmailTokens
                .Where(e => e.ExpiresAt < now || e.Used)
                .ToListAsync();
        }

        public async Task<EmailToken> AddAsync(EmailToken emailToken)
        {
            _context.EmailTokens.Add(emailToken);
            await _context.SaveChangesAsync();
            return emailToken;
        }

        public async Task<EmailToken> UpdateAsync(EmailToken emailToken)
        {
            _context.EmailTokens.Update(emailToken);
            await _context.SaveChangesAsync();
            return emailToken;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.EmailTokens.FindAsync(id);
            if (entity != null)
            {
                _context.EmailTokens.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteExpiredTokensAsync()
        {
            var now = DateTime.UtcNow;
            var expired = await _context.EmailTokens
                .Where(e => e.ExpiresAt < now || e.Used)
                .ToListAsync();

            _context.EmailTokens.RemoveRange(expired);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(string token)
        {
            return await _context.EmailTokens.AnyAsync(e => e.Token == token);
        }
    }
}
