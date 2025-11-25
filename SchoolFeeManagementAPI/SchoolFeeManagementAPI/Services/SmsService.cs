using Microsoft.Extensions.Options;
using SchoolFeeManagementAPI.Interfaces.Services;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace SchoolFeeManagementAPI.Services
{
    public class SmsSettings
    {
        public string TwilioAccountSid { get; set; } = string.Empty;
        public string TwilioAuthToken { get; set; } = string.Empty;
        public string TwilioPhoneNumber { get; set; } = string.Empty;
    }

    public class SmsService : ISmsService
    {
        private readonly SmsSettings _smsSettings;
        private readonly ILogger<SmsService> _logger;

        public SmsService(IOptions<SmsSettings> smsSettings, ILogger<SmsService> logger)
        {
            _smsSettings = smsSettings.Value;
            _logger = logger;
        }

        public async Task<bool> SendPaymentConfirmationAsync(string phoneNumber, string studentName, decimal amount)
        {
            var message = $"Your payment of ₹{amount:N0} for {studentName} has been successfully received. Receipt sent to your registered email.";
            return await SendSmsAsync(phoneNumber, message);
        }

        public async Task<bool> SendPaymentReminderAsync(string phoneNumber, string studentName, decimal amount, DateTime dueDate)
        {
            var message = $"Payment reminder: ₹{amount:N0} due for {studentName} on {dueDate:dd/MM/yyyy}. Please pay to avoid late fees.";
            return await SendSmsAsync(phoneNumber, message);
        }

        public async Task<bool> SendSmsAsync(string phoneNumber, string message)
        {
            try
            {
                _logger.LogInformation("Attempting to send SMS to {PhoneNumber}: {Message}", phoneNumber, message);
              
                TwilioClient.Init(_smsSettings.TwilioAccountSid, _smsSettings.TwilioAuthToken);
               
                string targetPhoneNumber = "+918217000620"; // Twilio trial verified number
                
                _logger.LogInformation("Using verified number for Twilio trial. Original: {Original}, Sending to: {Target}", phoneNumber, targetPhoneNumber);
      
                var messageResource = await MessageResource.CreateAsync(
                    body: message,
                    from: new Twilio.Types.PhoneNumber(_smsSettings.TwilioPhoneNumber),
                    to: new Twilio.Types.PhoneNumber(targetPhoneNumber)
                );
                
                _logger.LogInformation("✅ SMS sent successfully. SID: {MessageSid}, Status: {Status}", messageResource.Sid, messageResource.Status);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to send SMS to {PhoneNumber}: {Error}", phoneNumber, ex.Message);
                return false;
            }
        }

        public async Task<bool> SendBulkSmsAsync(List<string> phoneNumbers, string message)
        {
            var tasks = phoneNumbers.Select(phone => SendSmsAsync(phone, message));
            var results = await Task.WhenAll(tasks);
            return results.All(r => r);
        }

        public async Task<bool> SendWelcomeSmsAsync(string phoneNumber, string userName)
        {
            var message = $"Welcome {userName}! Your account has been created. Please check your email for login details.";
            return await SendSmsAsync(phoneNumber, message);
        }

        public async Task<bool> SendApprovalNotificationAsync(string phoneNumber, string userName, bool isApproved)
        {
            var status = isApproved ? "approved" : "rejected";
            var message = $"Hi {userName}, your account has been {status}. {(isApproved ? "You can now login." : "Contact admin for details.")}";
            return await SendSmsAsync(phoneNumber, message);
        }

        public async Task<bool> SendStudentApprovalNotificationAsync(string phoneNumber, string studentName, string studentUniqueId, bool isApproved)
        {
            if (isApproved)
            {
                var message = $"Student {studentName} has been approved! Student ID: {studentUniqueId}. Use this ID to register as parent at our portal.";
                return await SendSmsAsync(phoneNumber, message);
            }
            else
            {
                var message = $"Student {studentName} application has been rejected. Please contact school administration for details.";
                return await SendSmsAsync(phoneNumber, message);
            }
        }

        public async Task<bool> SendBusServiceNotificationAsync(string phoneNumber, string studentName, string requestType, string status)
        {
            var message = $"Bus service request for {studentName} ({requestType}) has been {status}.";
            return await SendSmsAsync(phoneNumber, message);
        }

        public async Task<bool> SendSupportTicketUpdateAsync(string phoneNumber, string ticketNumber, string status)
        {
            var message = $"Support ticket #{ticketNumber} status updated to: {status}";
            return await SendSmsAsync(phoneNumber, message);
        }

        // Legacy method names for backward compatibility
        public async Task<bool> SendPaymentReminderSmsAsync(string phoneNumber, string studentName, decimal amount, DateTime dueDate)
        {
            return await SendPaymentReminderAsync(phoneNumber, studentName, amount, dueDate);
        }

        public async Task<bool> SendPaymentConfirmationSmsAsync(string phoneNumber, string studentName, decimal amount)
        {
            return await SendPaymentConfirmationAsync(phoneNumber, studentName, amount);
        }
    }
}