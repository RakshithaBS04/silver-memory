using AutoMapper;
using SchoolFeeManagementAPI.Models;
using SchoolFeeManagementAPI.DTOs.Auth;
using SchoolFeeManagementAPI.DTOs.Student;
using SchoolFeeManagementAPI.DTOs.Payment;
using SchoolFeeManagementAPI.DTOs.BusService;
using SchoolFeeManagementAPI.DTOs.Support;
using SchoolFeeManagementAPI.DTOs.Common;

namespace SchoolFeeManagementAPI.Utilities
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // User mappings
            CreateMap<User, UserDto>();
            CreateMap<RegisterRequestDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => src.Role == UserRole.Admin))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            // Student mappings
            CreateMap<StudentRegistrationDto, Student>()
                .ForMember(dest => dest.StudentId, opt => opt.Ignore())
                .ForMember(dest => dest.ClassSectionId, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => StudentStatus.Pending))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<Student, StudentDto>()
                .ForMember(dest => dest.Class, opt => opt.MapFrom(src => src.ClassSection != null ? src.ClassSection.Class : 0))
                .ForMember(dest => dest.Section, opt => opt.MapFrom(src => src.ClassSection != null ? src.ClassSection.Section : string.Empty));

            // ClassSection mappings
            CreateMap<ClassSection, ClassSectionDto>()
                .ForMember(dest => dest.ClassTeacher, opt => opt.MapFrom(src => 
                    src.Staff.Any() ? $"{src.Staff.First().FirstName} {src.Staff.First().LastName}" : "Not Assigned"));

            // FeeStructure mappings
            CreateMap<FeeStructure, FeeStructureDto>()
                .ForMember(dest => dest.Class, opt => opt.MapFrom(src => src.ClassSection.Class))
                .ForMember(dest => dest.Section, opt => opt.MapFrom(src => src.ClassSection.Section));

            CreateMap<CreateFeeStructureDto, FeeStructure>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            // Payment mappings
            CreateMap<Payment, PaymentDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => $"{src.Student.FirstName} {src.Student.LastName}"))
                .ForMember(dest => dest.StudentId_Display, opt => opt.MapFrom(src => src.Student.StudentId));

            CreateMap<Payment, PaymentResponseDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => $"{src.Student.FirstName} {src.Student.LastName}"))
                .ForMember(dest => dest.StudentIdDisplay, opt => opt.MapFrom(src => src.Student.StudentId))
                .ForMember(dest => dest.ClassName, opt => opt.MapFrom(src => $"Class {src.Student.ClassSection.Class}-{src.Student.ClassSection.Section}"))
                .ForMember(dest => dest.FeeTypeName, opt => opt.MapFrom(src => src.FeeType ?? "School Fee"))
                .ForMember(dest => dest.PaymentFrequencyName, opt => opt.MapFrom(src => src.PaymentFrequency ?? "Monthly"))
                .ForMember(dest => dest.BaseAmount, opt => opt.MapFrom(src => src.TuitionFee + src.LibraryFee + src.BusFee))
                .ForMember(dest => dest.FineAmount, opt => opt.MapFrom(src => src.LateFee))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.PaymentMethodName, opt => opt.MapFrom(src => src.PaymentMethod.HasValue ? src.PaymentMethod.ToString() : "-"))
                .ForMember(dest => dest.ReceiptNumber, opt => opt.MapFrom(src => src.TransactionId ?? $"RCP{src.Id:D6}"))
                .ForMember(dest => dest.MonthYearDisplay, opt => opt.MapFrom(src => src.PaymentMonth.HasValue && src.PaymentYear.HasValue ? $"{GetMonthName(src.PaymentMonth.Value)} {src.PaymentYear}" : "Full Year"))
                .ForMember(dest => dest.HasReceipt, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.ReceiptPath)));

            CreateMap<CreatePaymentDto, Payment>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => PaymentStatus.Pending))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            // BusServiceRequest mappings
            CreateMap<CreateBusServiceRequestDto, BusServiceRequest>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => BusServiceRequestStatus.Pending))
                .ForMember(dest => dest.RequestDate, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<BusServiceRequest, BusServiceRequestDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => $"{src.Student.FirstName} {src.Student.LastName}"))
                .ForMember(dest => dest.StudentId_Display, opt => opt.MapFrom(src => src.Student.StudentId))
                .ForMember(dest => dest.ProcessedByUser, opt => opt.MapFrom(src => src.ProcessedByUser != null ? $"{src.ProcessedByUser.FirstName} {src.ProcessedByUser.LastName}" : null));

            // SupportTicket mappings
            CreateMap<CreateSupportTicketDto, SupportTicket>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => TicketStatus.Open))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<SupportTicket, SupportTicketDto>()
                .ForMember(dest => dest.CreatedByUser, opt => opt.MapFrom(src => $"{src.CreatedByUser.FirstName} {src.CreatedByUser.LastName}"))
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student != null ? $"{src.Student.FirstName} {src.Student.LastName}" : null))
                .ForMember(dest => dest.AssignedToUser, opt => opt.MapFrom(src => src.AssignedToUser != null ? $"{src.AssignedToUser.FirstName} {src.AssignedToUser.LastName}" : null));

            // Document mappings
            CreateMap<Document, DocumentDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student != null ? $"{src.Student.FirstName} {src.Student.LastName}" : null))
                .ForMember(dest => dest.UploadedByUser, opt => opt.MapFrom(src => $"{src.UploadedByUser.FirstName} {src.UploadedByUser.LastName}"));

            // Notification mappings
            CreateMap<CreateNotificationDto, Notification>()
                .ForMember(dest => dest.EmailStatus, opt => opt.MapFrom(src => NotificationStatus.Pending))
                .ForMember(dest => dest.SmsStatus, opt => opt.MapFrom(src => NotificationStatus.Pending))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<Notification, NotificationDto>()
                .ForMember(dest => dest.RecipientName, opt => opt.MapFrom(src => $"{src.RecipientUser.FirstName} {src.RecipientUser.LastName}"))
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student != null ? $"{src.Student.FirstName} {src.Student.LastName}" : null));

            // Additional mappings for new DTOs
            CreateMap<User, PendingUserDto>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()))
                .ForMember(dest => dest.ClassSection, opt => opt.MapFrom(src => src.ClassSection != null ? $"{src.ClassSection.Class}{src.ClassSection.Section}" : null));

            CreateMap<Student, StudentSummaryDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
                .ForMember(dest => dest.Class, opt => opt.MapFrom(src => $"{src.ClassSection.Class}{src.ClassSection.Section}"));

            // Reverse mappings where needed
            CreateMap<UserDto, User>();
            CreateMap<StudentDto, Student>();
        }
        
        private static string GetMonthName(int month)
        {
            return month switch
            {
                1 => "January", 2 => "February", 3 => "March", 4 => "April",
                5 => "May", 6 => "June", 7 => "July", 8 => "August",
                9 => "September", 10 => "October", 11 => "November", 12 => "December",
                _ => "Unknown"
            };
        }
    }
}