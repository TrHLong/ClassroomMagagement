using Domain.CM.Entities;

namespace Domain.CM.Interfaces
{
    public interface IEmailTokenRepository
    {
        Task<EmailToken?> GetByIdAsync(int id);
        Task<EmailToken?> GetByTokenAsync(string token);
        Task<EmailToken?> GetByUserIdAsync(int userId);
        Task<IEnumerable<EmailToken>> GetExpiredTokensAsync();
        Task<EmailToken> AddAsync(EmailToken emailToken);
        Task<EmailToken> UpdateAsync(EmailToken emailToken);
        Task DeleteAsync(int id);
        Task DeleteExpiredTokensAsync();
        Task<bool> ExistsAsync(string token);
    }
}
