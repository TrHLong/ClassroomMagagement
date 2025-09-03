namespace Domain.CM.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
        Task SendEmailConfirmationAsync(string to, string token, string userName);
        Task SendPasswordResetAsync(string to, string token, string userName);
    }
}
