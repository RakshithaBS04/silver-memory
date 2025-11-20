using AutoMapper;
using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Interfaces.Services;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly IMapper _mapper;

        public NotificationService(INotificationRepository notificationRepository,
                                 IStudentRepository studentRepository, IPaymentRepository paymentRepository,
                                 IUserRepository userRepository, IEmailService emailService, ISmsService smsService, IMapper mapper)
        {
            _notificationRepository = notificationRepository;
            _studentRepository = studentRepository;
            _paymentRepository = paymentRepository;
            _userRepository = userRepository;
            _emailService = emailService;
            _smsService = smsService;
            _mapper = mapper;
        }

        public async Task<ApiResponseDto<string>> CreateNotificationAsync(CreateNotificationDto request)
        {
            try
            {
                var notification = new Notification
                {
                    Subject = request.Subject,
                    Message = request.Message,
                    Type = request.Type,
                    RecipientUserId = request.RecipientUserId,
                    StudentId = request.StudentId,
                    SendEmail = request.SendEmail,
                    SendSms = request.SendSms,
                    ScheduledFor = request.ScheduledFor,
                    CreatedAt = DateTime.UtcNow,
                    EmailStatus = NotificationStatus.Pending,
                    SmsStatus = NotificationStatus.Pending
                };
                
                await _notificationRepository.AddAsync(notification);

                if (!request.ScheduledFor.HasValue || request.ScheduledFor <= DateTime.UtcNow)
                {
                    await SendNotificationAsync(notification);
                }

                return ApiResponseDto<string>.SuccessResponse("", "Notification created successfully");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<string>.ErrorResponse($"Failed to create notification: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<string>> SendBulkNotificationAsync(BulkNotificationDto request)
        {
            var notifications = new List<Notification>();

            foreach (var recipientId in request.RecipientUserIds)
            {
                var notification = new Notification
                {
                    Subject = request.Subject,
                    Message = request.Message,
                    Type = request.Type,
                    RecipientUserId = recipientId,
                    SendEmail = request.SendEmail,
                    SendSms = request.SendSms,
                    ScheduledFor = request.ScheduledFor,
                    CreatedAt = DateTime.UtcNow
                };
                notifications.Add(notification);
            }

            await _notificationRepository.AddRangeAsync(notifications);

            if (!request.ScheduledFor.HasValue || request.ScheduledFor <= DateTime.UtcNow)
            {
                foreach (var notification in notifications)
                {
                    await SendNotificationAsync(notification);
                }
            }

            return ApiResponseDto<string>.SuccessResponse("", "Bulk notifications sent successfully");
        }

        public async Task<ApiResponseDto<IEnumerable<NotificationDto>>> GetNotificationsAsync(int userId)
        {
            var notifications = await _notificationRepository.GetByRecipientUserIdAsync(userId);
            var notificationDtos = _mapper.Map<List<NotificationDto>>(notifications);
            return ApiResponseDto<IEnumerable<NotificationDto>>.SuccessResponse(notificationDtos);
        }

        public async Task<ApiResponseDto<IEnumerable<NotificationDto>>> GetUnreadNotificationsAsync(int userId)
        {
            var notifications = await _notificationRepository.GetUnreadNotificationsAsync(userId);
            var notificationDtos = _mapper.Map<List<NotificationDto>>(notifications);
            return ApiResponseDto<IEnumerable<NotificationDto>>.SuccessResponse(notificationDtos);
        }

        public async Task<ApiResponseDto<int>> GetUnreadCountAsync(int userId)
        {
            var count = await _notificationRepository.GetUnreadCountAsync(userId);
            return ApiResponseDto<int>.SuccessResponse(count);
        }

        public async Task<ApiResponseDto<string>> MarkAsReadAsync(int notificationId, int userId)
        {
            var notification = await _notificationRepository.GetByIdAsync(notificationId);
            if (notification != null && notification.RecipientUserId == userId)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
                await _notificationRepository.UpdateAsync(notification);
            }
            return ApiResponseDto<string>.SuccessResponse("", "Notification marked as read");
        }

        public async Task<ApiResponseDto<string>> MarkAllAsReadAsync(int userId)
        {
            await _notificationRepository.MarkAllAsReadAsync(userId);
            return ApiResponseDto<string>.SuccessResponse("", "All notifications marked as read");
        }

        public async Task ProcessScheduledNotificationsAsync()
        {
            var scheduledNotifications = await _notificationRepository.GetScheduledNotificationsAsync();
            foreach (var notification in scheduledNotifications)
            {
                await SendNotificationAsync(notification);
            }
        }

        public async Task SendPaymentReminderAsync(int studentId)
        {
            var student = await _studentRepository.GetByIdAsync(studentId);
            if (student?.ParentUserId == null) return;

            var overduePayments = await _paymentRepository.GetByStudentIdAsync(studentId);
            var overdue = overduePayments.Where(p => p.Status == PaymentStatus.Pending && p.DueDate < DateTime.UtcNow);

            foreach (var payment in overdue)
            {
                await CreateNotificationAsync(new CreateNotificationDto
                {
                    Subject = "Payment Reminder - Overdue",
                    Message = $"Payment of ${payment.Balance} for {student.FirstName} {student.LastName} is overdue. Due date was {payment.DueDate:yyyy-MM-dd}.",
                    Type = NotificationType.PaymentOverdue,
                    RecipientUserId = student.ParentUserId.Value,
                    StudentId = studentId,
                    SendEmail = true,
                    SendSms = true
                });
            }
        }

        public async Task SendPaymentConfirmationAsync(int paymentId)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId);
            if (payment?.Student?.ParentUserId == null) return;

            await CreateNotificationAsync(new CreateNotificationDto
            {
                Subject = "Payment Confirmation",
                Message = $"Payment of ${payment.AmountPaid} received for {payment.Student.FirstName} {payment.Student.LastName}. Thank you!",
                Type = NotificationType.PaymentConfirmation,
                RecipientUserId = payment.Student.ParentUserId.Value,
                StudentId = payment.StudentId,
                SendEmail = true,
                SendSms = false
            });
        }

        private async Task SendNotificationAsync(Notification notification)
        {
            var user = await _userRepository.GetByIdAsync(notification.RecipientUserId);
            if (user == null) 
            {
                notification.EmailError = "User not found";
                notification.SmsError = "User not found";
                notification.EmailStatus = NotificationStatus.Failed;
                notification.SmsStatus = NotificationStatus.Failed;
                await _notificationRepository.UpdateAsync(notification);
                return;
            }

            if (notification.SendEmail && !string.IsNullOrEmpty(user.Email))
            {
                try
                {
                    var emailSent = await _emailService.SendEmailAsync(
                        user.Email,
                        notification.Subject,
                        notification.Message
                    );
                    notification.EmailStatus = emailSent ? NotificationStatus.Sent : NotificationStatus.Failed;
                    notification.EmailError = emailSent ? null : "Failed to send email";
                }
                catch (Exception ex)
                {
                    notification.EmailStatus = NotificationStatus.Failed;
                    notification.EmailError = ex.Message;
                }
            }
            else if (notification.SendEmail)
            {
                notification.EmailStatus = NotificationStatus.Failed;
                notification.EmailError = "No email address provided";
            }

            if (notification.SendSms && !string.IsNullOrEmpty(user.PhoneNumber))
            {
                try
                {
                    var smsSent = await _smsService.SendSmsAsync(
                        user.PhoneNumber,
                        $"{notification.Subject}: {notification.Message}"
                    );
                    notification.SmsStatus = smsSent ? NotificationStatus.Sent : NotificationStatus.Failed;
                    notification.SmsError = smsSent ? null : "Failed to send SMS";
                }
                catch (Exception ex)
                {
                    notification.SmsStatus = NotificationStatus.Failed;
                    notification.SmsError = ex.Message;
                }
            }
            else if (notification.SendSms)
            {
                notification.SmsStatus = NotificationStatus.Failed;
                notification.SmsError = "No phone number provided";
            }

            notification.SentAt = DateTime.UtcNow;
            await _notificationRepository.UpdateAsync(notification);
        }

        public async Task<ApiResponseDto<string>> SendPaymentConfirmationAsync(PaymentConfirmationDto request)
        {
            try
            {
                var student = await _studentRepository.GetByIdAsync(request.StudentId);
                if (student?.ParentUserId == null)
                    return ApiResponseDto<string>.ErrorResponse("Student or parent not found");

                var subject = "Payment Confirmation";
                var message = $"Payment of ₹{request.PaymentAmount:N2} received for {student.FirstName} {student.LastName} via {request.PaymentMethod}. Receipt: {request.ReceiptNumber}. Thank you!";

                await CreateNotificationAsync(new CreateNotificationDto
                {
                    Subject = subject,
                    Message = message,
                    Type = NotificationType.PaymentConfirmation,
                    RecipientUserId = student.ParentUserId.Value,
                    StudentId = request.StudentId,
                    SendEmail = request.SendEmail,
                    SendSms = request.SendSms
                });

                return ApiResponseDto<string>.SuccessResponse("", "Payment confirmation sent successfully");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<string>.ErrorResponse($"Failed to send payment confirmation: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<string>> SendGeneralAnnouncementAsync(GeneralAnnouncementDto request)
        {
            var recipientUserIds = new List<int>();

            if (request.SendToParents)
            {
                var parents = await _userRepository.GetByRoleAsync(UserRole.Parent);
                recipientUserIds.AddRange(parents.Select(p => p.Id));
            }

            if (request.SendToStaff)
            {
                var staff = await _userRepository.GetByRoleAsync(UserRole.Staff);
                recipientUserIds.AddRange(staff.Select(s => s.Id));
            }

            var admins = await _userRepository.GetByRoleAsync(UserRole.Admin);
            recipientUserIds.AddRange(admins.Select(a => a.Id));

            // Remove duplicates
            recipientUserIds = recipientUserIds.Distinct().ToList();

            if (!recipientUserIds.Any())
                return ApiResponseDto<string>.ErrorResponse("No recipients found");

            // Send bulk notification
            var bulkRequest = new BulkNotificationDto
            {
                Subject = request.Subject,
                Message = request.Message,
                Type = NotificationType.GeneralAnnouncement,
                RecipientUserIds = recipientUserIds,
                SendEmail = request.SendEmail,
                SendSms = request.SendSms,
                ScheduledFor = request.ScheduledFor
            };

            await SendBulkNotificationAsync(bulkRequest);

            return ApiResponseDto<string>.SuccessResponse("", $"General announcement sent to {recipientUserIds.Count} users");
        }
    }
}