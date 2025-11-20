using SchoolFeeManagementAPI.DTOs.Support;

namespace SchoolFeeManagementAPI.DTOs.Common
{
    public class AdminDashboardDto
    {
        public int TotalStudents { get; set; }
        public int PendingStudentApprovals { get; set; }
        public int PendingUserApprovals { get; set; }
        public int PendingApprovals { get; set; }
        public int TotalStaff { get; set; }
        public int TotalParents { get; set; }
        public decimal TotalFeesCollected { get; set; }
        public int PendingFees { get; set; }
        public int OverdueAmount { get; set; }
        public int OverduePayments { get; set; }
        public int PendingBusRequests { get; set; }
        public int OpenSupportTickets { get; set; }
        public List<RecentActivityDto> RecentActivities { get; set; } = new List<RecentActivityDto>();
    }

    public class ParentDashboardDto
    {
        public List<StudentSummaryDto> Children { get; set; } = new List<StudentSummaryDto>();
        public decimal TotalPendingFees { get; set; }
        public int OverduePayments { get; set; }
        public DateTime? NextDueDate { get; set; }
        public List<NotificationDto> RecentNotifications { get; set; } = new List<NotificationDto>();
        public List<SupportTicketDto> OpenTickets { get; set; } = new List<SupportTicketDto>();
    }

    public class StaffDashboardDto
    {
        public string ClassSection { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public int StudentsWithPendingFees { get; set; }
        public int AssignedTickets { get; set; }
        public List<SupportTicketDto> RecentTickets { get; set; } = new List<SupportTicketDto>();
    }

    public class StudentSummaryDto
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Class { get; set; } = string.Empty;
        public decimal PendingFees { get; set; }
        public bool HasOverdueFees { get; set; }
        public DateTime? NextDueDate { get; set; }
    }

    public class RecentActivityDto
    {
        public string Activity { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string Type { get; set; } = string.Empty;
    }
}