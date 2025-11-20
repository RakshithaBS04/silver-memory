using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using SchoolFeeManagementAPI.Interfaces.Services;

namespace SchoolFeeManagementAPI.Services
{
    public class EmailSettings
    {
        public string SmtpServer { get; set; } = string.Empty;
        public int SmtpPort { get; set; }
        public string SmtpUsername { get; set; } = string.Empty;
        public string SmtpPassword { get; set; } = string.Empty;
        public string FromEmail { get; set; } = string.Empty;
        public string FromName { get; set; } = string.Empty;
        public bool EnableSsl { get; set; } = true;
    }

    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger)
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
        }

        public async Task<bool> SendPaymentReceiptAsync(string toEmail, string studentName, string receiptNumber, byte[] receiptPdf)
        {
            try
            {
                using var client = CreateSmtpClient();
                using var message = new MailMessage();

                message.From = new MailAddress(_emailSettings.FromEmail, _emailSettings.FromName);
                message.To.Add(toEmail);
                message.Subject = $"Payment Successful – {studentName}";
                message.Body = $"Dear Parent, payment receipt for {studentName} is attached. Receipt Number: {receiptNumber}";
                message.IsBodyHtml = false;

                using var attachment = new Attachment(new MemoryStream(receiptPdf), $"Receipt_{receiptNumber}.pdf", "application/pdf");
                message.Attachments.Add(attachment);

                await client.SendMailAsync(message);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send payment receipt email to {Email}", toEmail);
                return false;
            }
        }

        public async Task<bool> SendPaymentReminderAsync(string toEmail, string studentName, decimal amount, DateTime dueDate)
        {
            return await SendPaymentReminderEmailAsync(toEmail, studentName, amount, dueDate);
        }

        public async Task<bool> SendEmailAsync(string to, string subject, string body, byte[]? attachment = null, string? attachmentName = null)
        {
            try
            {
                _logger.LogInformation($"Attempting to send email to {to} with subject: {subject}");
                
                using var client = CreateSmtpClient();
                using var message = new MailMessage();

                message.From = new MailAddress(_emailSettings.FromEmail, _emailSettings.FromName);
                message.To.Add(to);
                message.Subject = subject;
                message.Body = body;
                message.IsBodyHtml = false;

                if (attachment != null && !string.IsNullOrEmpty(attachmentName))
                {
                    _logger.LogInformation($"Adding attachment: {attachmentName} ({attachment.Length} bytes)");
                    using var att = new Attachment(new MemoryStream(attachment), attachmentName);
                    message.Attachments.Add(att);
                    
                    _logger.LogInformation($"Sending email with attachment to {to}");
                    await client.SendMailAsync(message);
                }
                else
                {
                    _logger.LogInformation($"Sending email without attachment to {to}");
                    await client.SendMailAsync(message);
                }
                
                _logger.LogInformation($"✅ Email sent successfully to {to}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to send email to {Email}: {Error}", to, ex.Message);
                return false;
            }
        }

        public async Task<bool> SendBulkEmailAsync(List<string> recipients, string subject, string body)
        {
            var tasks = recipients.Select(email => SendEmailAsync(email, subject, body));
            var results = await Task.WhenAll(tasks);
            return results.All(r => r);
        }

        public async Task<bool> SendPaymentReminderEmailAsync(string to, string studentName, decimal amount, DateTime dueDate)
        {
            var subject = $"Payment Reminder – {studentName}";
            var body = $"Dear Parent, payment of ₹{amount:N2} is due for {studentName} on {dueDate:dd/MM/yyyy}. Please pay to avoid late fees.";
            return await SendEmailAsync(to, subject, body);
        }

        public async Task<bool> SendPaymentConfirmationEmailAsync(string to, string studentName, decimal amount, string receiptPath)
        {
            var subject = $"Payment Confirmation – {studentName}";
            var body = $"Dear Parent, payment of ₹{amount:N2} for {studentName} has been processed successfully.";
            return await SendEmailAsync(to, subject, body);
        }

        public async Task<bool> SendWelcomeEmailAsync(string to, string userName, string temporaryPassword)
        {
            var subject = "Welcome to School Fee Management System";
            var body = $"Dear {userName}, your account has been created. Temporary Password: {temporaryPassword}. Please login and change your password.";
            return await SendEmailAsync(to, subject, body);
        }

        public async Task<bool> SendApprovalNotificationAsync(string to, string userName, bool isApproved)
        {
            var subject = isApproved ? "Account Approved" : "Account Rejected";
            var status = isApproved ? "approved" : "rejected";
            var body = $"Dear {userName}, your account has been {status}.";
            return await SendEmailAsync(to, subject, body);
        }

        public async Task<bool> SendStudentApprovalNotificationAsync(string to, string studentName, string studentUniqueId, bool isApproved)
        {
            if (isApproved)
            {
                var subject = $"Student Admission Approved - {studentName}";
                var body = $"Dear Parent, {studentName} has been approved for admission. Student ID: {studentUniqueId}. Use this ID to register as parent.";
                return await SendEmailAsync(to, subject, body);
            }
            else
            {
                var subject = $"Student Application Status - {studentName}";
                var body = $"Dear Parent, the application for {studentName} has not been approved. Please contact administration.";
                return await SendEmailAsync(to, subject, body);
            }
        }

        public async Task<bool> SendBusServiceNotificationAsync(string to, string studentName, string requestType, string status)
        {
            var subject = $"Bus Service Request Update – {studentName}";
            var body = $"Dear Parent, bus service request for {studentName} ({requestType}) has been {status}.";
            return await SendEmailAsync(to, subject, body);
        }

        public async Task<bool> SendSupportTicketUpdateAsync(string to, string ticketNumber, string status, string response)
        {
            var subject = $"Support Ticket Update – #{ticketNumber}";
            var body = $"Dear User, your support ticket #{ticketNumber} status: {status}. Response: {response}";
            return await SendEmailAsync(to, subject, body);
        }

        private SmtpClient CreateSmtpClient()
        {
            _logger.LogInformation($"Creating SMTP client - Server: {_emailSettings.SmtpServer}, Port: {_emailSettings.SmtpPort}, SSL: {_emailSettings.EnableSsl}");
            var client = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.SmtpPort)
            {
                Credentials = new NetworkCredential(_emailSettings.SmtpUsername, _emailSettings.SmtpPassword),
                EnableSsl = _emailSettings.EnableSsl,
                Timeout = 30000 // 30 seconds timeout
            };
            return client;
        }
    }
}