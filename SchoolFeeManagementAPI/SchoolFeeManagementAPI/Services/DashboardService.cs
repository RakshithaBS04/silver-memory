using AutoMapper;
using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.DTOs.Support;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Interfaces.Services;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUserRepository _userRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IBusServiceRequestRepository _busServiceRequestRepository;
        private readonly ISupportTicketRepository _supportTicketRepository;
        private readonly INotificationRepository _notificationRepository;
        private readonly IMapper _mapper;

        public DashboardService(IUserRepository userRepository, IStudentRepository studentRepository,
                              IPaymentRepository paymentRepository, IBusServiceRequestRepository busServiceRequestRepository,
                              ISupportTicketRepository supportTicketRepository, INotificationRepository notificationRepository,
                              IMapper mapper)
        {
            _userRepository = userRepository;
            _studentRepository = studentRepository;
            _paymentRepository = paymentRepository;
            _busServiceRequestRepository = busServiceRequestRepository;
            _supportTicketRepository = supportTicketRepository;
            _notificationRepository = notificationRepository;
            _mapper = mapper;
        }

        public async Task<ApiResponseDto<AdminDashboardDto>> GetAdminDashboardAsync()
        {
            var totalStudents = await _studentRepository.CountAsync(s => s.Status == StudentStatus.Approved);
            var pendingStudentApprovals = await _studentRepository.CountAsync(s => s.Status == StudentStatus.Pending);
            var pendingUserApprovals = await _userRepository.CountAsync(u => !u.IsApproved && u.Role != UserRole.Admin);
            var totalStaff = await _userRepository.CountAsync(u => u.Role == UserRole.Staff);
            var totalParents = await _userRepository.CountAsync(u => u.Role == UserRole.Parent);
            
            var allPayments = await _paymentRepository.GetAllAsync();
            var totalFeesCollected = allPayments.Where(p => p.Status == PaymentStatus.Paid).Sum(p => p.AmountPaid);
            var pendingPaymentsCount = allPayments.Count(p => p.Status == PaymentStatus.Pending);
            var pendingFeesAmount = allPayments.Where(p => p.Status == PaymentStatus.Pending).Sum(p => p.Balance);
            var overduePayments = allPayments.Count(p => p.Status == PaymentStatus.Pending && p.DueDate < DateTime.UtcNow);
            var overdueAmount = allPayments.Where(p => p.Status == PaymentStatus.Pending && p.DueDate < DateTime.UtcNow).Sum(p => p.Balance);
            
            var pendingBusRequests = await _busServiceRequestRepository.CountAsync(br => br.Status == BusServiceRequestStatus.Pending);
            var openSupportTickets = await _supportTicketRepository.CountAsync(st => st.Status == TicketStatus.Open || st.Status == TicketStatus.InProgress);

            var dashboard = new AdminDashboardDto
            {
                TotalStudents = totalStudents,
                PendingStudentApprovals = pendingStudentApprovals,
                PendingUserApprovals = pendingUserApprovals,
                PendingApprovals = pendingStudentApprovals + pendingUserApprovals,
                TotalStaff = totalStaff,
                TotalParents = totalParents,
                TotalFeesCollected = totalFeesCollected,
                PendingFeesAmount = pendingFeesAmount,
                PendingPaymentsCount = pendingPaymentsCount,
                OverdueAmount = overdueAmount,
                OverduePayments = overduePayments,
                PendingBusRequests = pendingBusRequests,
                OpenSupportTickets = openSupportTickets,
                RecentActivities = new List<RecentActivityDto>
                {
                    new RecentActivityDto { Activity = "Student Registration", Description = $"{pendingStudentApprovals} pending approvals", Timestamp = DateTime.UtcNow, Type = "Student" },
                    new RecentActivityDto { Activity = "Payment Collection", Description = $"₹{totalFeesCollected:N0} collected total", Timestamp = DateTime.UtcNow, Type = "Payment" },
                    new RecentActivityDto { Activity = "Pending Fees", Description = $"₹{pendingFeesAmount:N0} pending collection", Timestamp = DateTime.UtcNow, Type = "Payment" },
                    new RecentActivityDto { Activity = "Support Tickets", Description = $"{openSupportTickets} open tickets", Timestamp = DateTime.UtcNow, Type = "Support" }
                }
            };

            return ApiResponseDto<AdminDashboardDto>.SuccessResponse(dashboard);
        }

        public async Task<ApiResponseDto<ParentDashboardDto>> GetParentDashboardAsync(int parentUserId)
        {
            var children = await _studentRepository.GetByParentUserIdAsync(parentUserId);
            var childrenSummary = new List<StudentSummaryDto>();
            decimal totalPendingFees = 0;
            decimal totalPaidAmount = 0;
            int overduePayments = 0;
            int pendingPaymentsCount = 0;
            DateTime? nextDueDate = null;

            foreach (var child in children)
            {
                var payments = await _paymentRepository.GetByStudentIdAsync(child.Id);
                
                // Calculate pending fees (unpaid balance)
                var pendingFees = payments.Where(p => p.Status == PaymentStatus.Pending).Sum(p => p.Balance);
                
                // Calculate paid amount
                var paidAmount = payments.Where(p => p.Status == PaymentStatus.Paid).Sum(p => p.AmountPaid);
                
                // Check for overdue payments
                var hasOverdue = payments.Any(p => p.Status == PaymentStatus.Pending && p.DueDate < DateTime.UtcNow);
                
                // Get next due date
                var pendingPaymentsList = payments.Where(p => p.Status == PaymentStatus.Pending && p.Balance > 0).ToList();
                var nextDue = pendingPaymentsList.Any() ? pendingPaymentsList.Min(p => p.DueDate) : (DateTime?)null;
                
                // Count pending payments for this child
                var childPendingCount = pendingPaymentsList.Count();

                childrenSummary.Add(new StudentSummaryDto
                {
                    Id = child.Id,
                    StudentId = child.StudentId,
                    Name = $"{child.FirstName} {child.LastName}",
                    Class = $"Class {child.ClassSection?.Class.ToString() ?? "N/A"} - Section {child.ClassSection?.Section ?? "N/A"}",
                    PendingFees = pendingFees,
                    PaidAmount = paidAmount,
                    HasOverdueFees = hasOverdue,
                    NextDueDate = nextDue,
                    PendingPaymentsCount = childPendingCount
                });

                totalPendingFees += pendingFees;
                totalPaidAmount += paidAmount;
                pendingPaymentsCount += childPendingCount;
                if (hasOverdue) overduePayments++;
                if (nextDueDate == null || (nextDue.HasValue && nextDue < nextDueDate))
                    nextDueDate = nextDue;
            }

            var recentNotifications = await _notificationRepository.GetByRecipientUserIdAsync(parentUserId);
            var openTickets = await _supportTicketRepository.GetByCreatedUserIdAsync(parentUserId);

            var dashboard = new ParentDashboardDto
            {
                Children = childrenSummary,
                TotalPendingFees = totalPendingFees,
                TotalPaidAmount = totalPaidAmount,
                PendingPaymentsCount = pendingPaymentsCount,
                OverduePayments = overduePayments,
                NextDueDate = nextDueDate,
                RecentNotifications = _mapper.Map<List<NotificationDto>>(recentNotifications.Take(5)),
                OpenTickets = _mapper.Map<List<SupportTicketDto>>(openTickets.Where(t => t.Status == TicketStatus.Open || t.Status == TicketStatus.InProgress))
            };

            return ApiResponseDto<ParentDashboardDto>.SuccessResponse(dashboard);
        }

        public async Task<ApiResponseDto<StaffDashboardDto>> GetStaffDashboardAsync(int staffUserId)
        {
            try
            {
                var staff = await _userRepository.GetByIdAsync(staffUserId);
                if (staff == null)
                    return ApiResponseDto<StaffDashboardDto>.ErrorResponse("Staff member not found");

                var dashboard = new StaffDashboardDto();

                if (staff.ClassSectionId.HasValue && staff.ClassSection != null)
                {
                    // Staff sees only their assigned class students
                    dashboard.ClassSection = $"Class {staff.ClassSection.Class} - Section {staff.ClassSection.Section}";
                    
                    var students = await _studentRepository.GetByClassSectionAsync(staff.ClassSectionId.Value);
                    dashboard.TotalStudents = students.Count();
                    
                    // Calculate real fee data for assigned class students only
                    decimal totalPendingFees = 0;
                    decimal totalCollectedFees = 0;
                    int studentsWithPendingFees = 0;
                    int overduePayments = 0;
                    
                    foreach (var student in students)
                    {
                        var payments = await _paymentRepository.GetByStudentIdAsync(student.Id);
                        var pendingAmount = payments.Where(p => p.Status == PaymentStatus.Pending).Sum(p => p.Balance);
                        var paidAmount = payments.Where(p => p.Status == PaymentStatus.Paid).Sum(p => p.AmountPaid);
                        var hasOverdue = payments.Any(p => p.Status == PaymentStatus.Pending && p.DueDate < DateTime.UtcNow);
                        
                        if (pendingAmount > 0) studentsWithPendingFees++;
                        if (hasOverdue) overduePayments++;
                        
                        totalPendingFees += pendingAmount;
                        totalCollectedFees += paidAmount;
                    }
                    
                    dashboard.StudentsWithPendingFees = studentsWithPendingFees;
                    dashboard.TotalPendingFees = totalPendingFees;
                    dashboard.TotalCollectedFees = totalCollectedFees;
                    dashboard.OverduePayments = overduePayments;
                }
                else
                {
                    dashboard.ClassSection = "Not Assigned";
                    dashboard.TotalStudents = 0;
                    dashboard.StudentsWithPendingFees = 0;
                    dashboard.TotalPendingFees = 0;
                    dashboard.TotalCollectedFees = 0;
                    dashboard.OverduePayments = 0;
                }

                // Get assigned support tickets
                var assignedTickets = await _supportTicketRepository.GetByAssignedUserIdAsync(staffUserId);
                dashboard.AssignedTickets = assignedTickets.Count();
                
                // Get recent tickets (last 7 days)
                var recentTickets = assignedTickets
                    .Where(t => t.CreatedAt >= DateTime.UtcNow.AddDays(-7))
                    .Take(5)
                    .ToList();
                
                dashboard.RecentTickets = _mapper.Map<List<SupportTicketDto>>(recentTickets);

                return ApiResponseDto<StaffDashboardDto>.SuccessResponse(dashboard);
            }
            catch (Exception ex)
            {
                return ApiResponseDto<StaffDashboardDto>.ErrorResponse($"Error loading dashboard: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<ConsolidatedDashboardDto>> GetConsolidatedDashboardAsync(int userId)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                    return ApiResponseDto<ConsolidatedDashboardDto>.ErrorResponse("User not found");

                var consolidatedData = new ConsolidatedDashboardDto();

                // Get all payments
                var payments = await _paymentRepository.GetAllAsync();
                consolidatedData.Payments = payments.Select(p => new
                {
                    p.Id,
                    p.StudentId,
                    p.FeeType,
                    p.TotalAmount,
                    p.AmountPaid,
                    p.Balance,
                    p.Status,
                    p.DueDate,
                    p.PaidDate,
                    p.PaymentMethod,
                    StudentName = $"{p.Student.FirstName} {p.Student.LastName}",
                    ClassName = $"Class {p.Student.ClassSection?.Class.ToString() ?? "N/A"} - Section {p.Student.ClassSection?.Section ?? "N/A"}"
                }).Cast<object>().ToList();

                // Get all students
                var students = await _studentRepository.GetAllAsync();
                consolidatedData.Students = students.Select(s => new
                {
                    s.Id,
                    s.StudentId,
                    s.FirstName,
                    s.LastName,
                    s.ParentEmail,
                    s.ParentContact,
                    s.Status,
                    s.ClassSectionId,
                    ClassName = $"Class {s.ClassSection?.Class.ToString() ?? "N/A"} - Section {s.ClassSection?.Section ?? "N/A"}",
                    s.CreatedAt
                }).Cast<object>().ToList();

                // Get all users
                var users = await _userRepository.GetAllAsync();
                consolidatedData.Users = users.Select(u => new
                {
                    u.Id,
                    u.FirstName,
                    u.LastName,
                    u.Email,
                    u.Role,
                    u.IsApproved,
                    u.CreatedAt
                }).Cast<object>().ToList();

                // Get unread notifications count
                var unreadNotifications = await _notificationRepository.GetUnreadCountAsync(userId);
                consolidatedData.UnreadCount = unreadNotifications;

                // Get pending approvals
                var pendingStudents = await _studentRepository.CountAsync(s => s.Status == StudentStatus.Pending);
                var pendingUsers = await _userRepository.CountAsync(u => !u.IsApproved && u.Role != UserRole.Admin);
                consolidatedData.PendingApprovals = pendingStudents + pendingUsers;

                // Get role-specific dashboard data
                switch (user.Role)
                {
                    case UserRole.Admin:
                        var adminDashboard = await GetAdminDashboardAsync();
                        consolidatedData.AdminData = adminDashboard.Data;
                        break;
                    case UserRole.Parent:
                        var parentDashboard = await GetParentDashboardAsync(userId);
                        consolidatedData.ParentData = parentDashboard.Data;
                        break;
                    case UserRole.Staff:
                        var staffDashboard = await GetStaffDashboardAsync(userId);
                        consolidatedData.StaffData = staffDashboard.Data;
                        break;
                }

                return ApiResponseDto<ConsolidatedDashboardDto>.SuccessResponse(consolidatedData);
            }
            catch (Exception ex)
            {
                return ApiResponseDto<ConsolidatedDashboardDto>.ErrorResponse($"Error loading consolidated dashboard: {ex.Message}");
            }
        }
    }
}