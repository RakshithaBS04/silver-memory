namespace SchoolFeeManagementAPI.Interfaces.Services
{
    public interface ISmsService
    {
        // General SMS methods
        Task<bool> SendSmsAsync(string phoneNumber, string message);
        Task<bool> SendBulkSmsAsync(List<string> phoneNumbers, string message);
        
        // Payment-specific methods
        Task<bool> SendPaymentConfirmationAsync(string phoneNumber, string studentName, decimal amount);
        Task<bool> SendPaymentReminderAsync(string phoneNumber, string studentName, decimal amount, DateTime dueDate);
        Task<bool> SendPaymentReminderSmsAsync(string phoneNumber, string studentName, decimal amount, DateTime dueDate);
        Task<bool> SendPaymentConfirmationSmsAsync(string phoneNumber, string studentName, decimal amount);
        
        // General notification methods
        Task<bool> SendWelcomeSmsAsync(string phoneNumber, string userName);
        Task<bool> SendApprovalNotificationAsync(string phoneNumber, string userName, bool isApproved);
        Task<bool> SendStudentApprovalNotificationAsync(string phoneNumber, string studentName, string studentUniqueId, bool isApproved);
        Task<bool> SendBusServiceNotificationAsync(string phoneNumber, string studentName, string requestType, string status);
        Task<bool> SendSupportTicketUpdateAsync(string phoneNumber, string ticketNumber, string status);
    }
}