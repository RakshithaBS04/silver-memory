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
            var pendingPayments = allPayments.Count(p => p.Status == PaymentStatus.Pending);
            var overduePayments = allPayments.Count(p => p.Status == PaymentStatus.Overdue || 
                                                        (p.Status == PaymentStatus.Pending && p.DueDate < DateTime.UtcNow));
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
                PendingFees = pendingPayments,
                OverdueAmount = overduePayments,
                OverduePayments = overduePayments,
                PendingBusRequests = pendingBusRequests,
                OpenSupportTickets = openSupportTickets,
                RecentActivities = new List<RecentActivityDto>
                {
                    new RecentActivityDto { Activity = "Student Registration", Description = $"{pendingStudentApprovals} pending approvals", Timestamp = DateTime.UtcNow, Type = "Student" },
                    new RecentActivityDto { Activity = "Payment Collection", Description = $"₹{totalFeesCollected:N0} collected total", Timestamp = DateTime.UtcNow, Type = "Payment" },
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
            int overduePayments = 0;
            DateTime? nextDueDate = null;

            foreach (var child in children)
            {
                var payments = await _paymentRepository.GetByStudentIdAsync(child.Id);
                var pendingFees = payments.Where(p => p.Status == PaymentStatus.Pending).Sum(p => p.Balance);
                var hasOverdue = payments.Any(p => p.Status == PaymentStatus.Pending && p.DueDate < DateTime.UtcNow);
                var nextDue = payments.Where(p => p.Status == PaymentStatus.Pending).Min(p => p.DueDate);

                childrenSummary.Add(new StudentSummaryDto
                {
                    Id = child.Id,
                    StudentId = child.StudentId,
                    Name = $"{child.FirstName} {child.LastName}",
                    Class = $"{child.ClassSection.Class}{child.ClassSection.Section}",
                    PendingFees = pendingFees,
                    HasOverdueFees = hasOverdue,
                    NextDueDate = nextDue
                });

                totalPendingFees += pendingFees;
                if (hasOverdue) overduePayments++;
                if (nextDueDate == null || (nextDue != default && nextDue < nextDueDate))
                    nextDueDate = nextDue;
            }

            var recentNotifications = await _notificationRepository.GetByRecipientUserIdAsync(parentUserId);
            var openTickets = await _supportTicketRepository.GetByCreatedUserIdAsync(parentUserId);

            var dashboard = new ParentDashboardDto
            {
                Children = childrenSummary,
                TotalPendingFees = totalPendingFees,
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
                    // Staff has assigned class
                    dashboard.ClassSection = $"Class {staff.ClassSection.Class}-{staff.ClassSection.Section}";
                    
                    var students = await _studentRepository.GetByClassSectionAsync(staff.ClassSectionId.Value);
                    dashboard.TotalStudents = students.Count();
                    
                    // Count students with actual pending fees
                    var studentsWithPendingFees = 0;
                    foreach (var student in students)
                    {
                        var payments = await _paymentRepository.GetByStudentIdAsync(student.Id);
                        if (payments.Any(p => p.Status == PaymentStatus.Pending && p.Balance > 0))
                            studentsWithPendingFees++;
                    }
                    dashboard.StudentsWithPendingFees = studentsWithPendingFees;
                }
                else
                {
                    dashboard.ClassSection = "Not Assigned";
                    dashboard.TotalStudents = 0;
                    dashboard.StudentsWithPendingFees = 0;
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
    }
}