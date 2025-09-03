using System.Net.Mail;
using System.Net;
using Domain.CM.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Frastructure.CM.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private string GetBaseUrl()
        {
            // Try to get from configuration first
            var appUrl = _configuration["AppUrl"];
            if (!string.IsNullOrEmpty(appUrl))
            {
                return appUrl;
            }
            
            // Fallback to localhost
            return "https://localhost:7000";
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var smtpSettings = _configuration.GetSection("SmtpSettings");
            var smtpServer = smtpSettings["Server"];
            var smtpPort = int.Parse(smtpSettings["Port"]);
            var smtpUsername = smtpSettings["Username"];
            var smtpPassword = smtpSettings["Password"];
            var fromEmail = smtpSettings["FromEmail"];

            using var client = new SmtpClient(smtpServer, smtpPort)
            {
                Credentials = new NetworkCredential(smtpUsername, smtpPassword),
                EnableSsl = true
            };

            var message = new MailMessage
            {
                From = new MailAddress(fromEmail),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            message.To.Add(to);

            await client.SendMailAsync(message);
        }

        public async Task SendEmailConfirmationAsync(string to, string token, string userName)
        {
            var subject = "Xác nhận tài khoản - Hệ thống Quản lý Lớp học";
            var baseUrl = GetBaseUrl();
            var confirmationUrl = $"{baseUrl}/Account/ConfirmEmail?token={token}";
            
            var body = $@"
                <h2>Xin chào {userName}!</h2>
                <p>Cảm ơn bạn đã đăng ký tài khoản trong hệ thống Quản lý Lớp học.</p>
                <p>Vui lòng click vào link bên dưới để xác nhận tài khoản của bạn:</p>
                <p><a href='{confirmationUrl}' style='display: inline-block; padding: 12px 24px; background-color: #007bff; color: white; text-decoration: none; border-radius: 5px;'>Xác nhận tài khoản</a></p>
                <p>Link này sẽ hết hạn sau 12 giờ.</p>
                <p>Nếu bạn không thực hiện yêu cầu này, vui lòng bỏ qua email này.</p>
                <p>Trân trọng,<br/>Đội ngũ Quản lý Lớp học</p>";

            await SendEmailAsync(to, subject, body);
        }

        public async Task SendPasswordResetAsync(string to, string token, string userName)
        {
            var subject = "Đặt lại mật khẩu - Hệ thống Quản lý Lớp học";
            var baseUrl = GetBaseUrl();
            var resetUrl = $"{baseUrl}/Account/ResetPassword?token={token}";
            
            var body = $@"
                <h2>Xin chào {userName}!</h2>
                <p>Bạn đã yêu cầu đặt lại mật khẩu cho tài khoản của mình.</p>
                <p>Vui lòng click vào link bên dưới để đặt lại mật khẩu:</p>
                <p><a href='{resetUrl}' style='display: inline-block; padding: 12px 24px; background-color: #dc3545; color: white; text-decoration: none; border-radius: 5px;'>Đặt lại mật khẩu</a></p>
                <p>Link này sẽ hết hạn sau 1 giờ.</p>
                <p>Nếu bạn không thực hiện yêu cầu này, vui lòng bỏ qua email này.</p>
                <p>Trân trọng,<br/>Đội ngũ Quản lý Lớp học</p>";

            await SendEmailAsync(to, subject, body);
        }
    }
}
