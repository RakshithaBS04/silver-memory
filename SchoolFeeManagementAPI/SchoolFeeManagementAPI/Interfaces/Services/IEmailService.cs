namespace SchoolFeeManagementAPI.Interfaces.Services
{
    public interface IEmailService
    {
        // General email methods
        Task<bool> SendEmailAsync(string to, string subject, string body, byte[]? attachment = null, string? attachmentName = null);
        Task<bool> SendBulkEmailAsync(List<string> recipients, string subject, string body);
        
        // Payment-specific methods
        Task<bool> SendPaymentReceiptAsync(string toEmail, string studentName, string receiptNumber, byte[] receiptPdf);
        Task<bool> SendPaymentReminderAsync(string toEmail, string studentName, decimal amount, DateTime dueDate);
        Task<bool> SendPaymentReminderEmailAsync(string to, string studentName, decimal amount, DateTime dueDate);
        Task<bool> SendPaymentConfirmationEmailAsync(string to, string studentName, decimal amount, string receiptPath);
        
        // General notification methods
        Task<bool> SendWelcomeEmailAsync(string to, string userName, string temporaryPassword);
        Task<bool> SendApprovalNotificationAsync(string to, string userName, bool isApproved);
        Task<bool> SendStudentApprovalNotificationAsync(string to, string studentName, string studentUniqueId, bool isApproved);
        Task<bool> SendBusServiceNotificationAsync(string to, string studentName, string requestType, string status);
        Task<bool> SendSupportTicketUpdateAsync(string to, string ticketNumber, string status, string response);
    }
}