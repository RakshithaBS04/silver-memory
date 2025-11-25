using AutoMapper;
using SchoolFeeManagementAPI.DTOs.BusService;
using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Interfaces.Services;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Services
{
    public class BusServiceService : IBusServiceService
    {
        private readonly IBusServiceRequestRepository _busServiceRequestRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly INotificationService _notificationService;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly IFeeStructureRepository _feeStructureRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IMapper _mapper;

        public BusServiceService(IBusServiceRequestRepository busServiceRequestRepository,
                               IStudentRepository studentRepository, INotificationService notificationService,
                               IEmailService emailService, ISmsService smsService, IFeeStructureRepository feeStructureRepository,
                               IPaymentRepository paymentRepository, IMapper mapper)
        {
            _busServiceRequestRepository = busServiceRequestRepository;
            _studentRepository = studentRepository;
            _notificationService = notificationService;
            _emailService = emailService;
            _smsService = smsService;
            _feeStructureRepository = feeStructureRepository;
            _paymentRepository = paymentRepository;
            _mapper = mapper;
        }

        public async Task<ApiResponseDto<string>> CreateBusServiceRequestAsync(CreateBusServiceRequestDto request, int userId)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId);
            if (student == null)
                return ApiResponseDto<string>.ErrorResponse("Student not found");

            // Validate request type
            if (request.RequestType == BusServiceRequestType.Add && student.UsesBusService)
                return ApiResponseDto<string>.ErrorResponse("Student already uses bus service");

            if (request.RequestType == BusServiceRequestType.Remove && !student.UsesBusService)
                return ApiResponseDto<string>.ErrorResponse("Student does not use bus service");

            if ((request.RequestType == BusServiceRequestType.Add || request.RequestType == BusServiceRequestType.Change) 
                && (!request.NewDistanceFromSchool.HasValue || request.NewDistanceFromSchool <= 0))
                return ApiResponseDto<string>.ErrorResponse("Valid distance from school is required for add/change requests");

            var busServiceRequest = _mapper.Map<BusServiceRequest>(request);
            await _busServiceRequestRepository.AddAsync(busServiceRequest);

            return ApiResponseDto<string>.SuccessResponse("", "Bus service request submitted successfully");
        }

        public async Task<ApiResponseDto<string>> ProcessBusServiceRequestAsync(ProcessBusServiceRequestDto request, int adminUserId)
        {
            var busServiceRequest = await _busServiceRequestRepository.GetByIdAsync(request.RequestId);
            if (busServiceRequest == null)
                return ApiResponseDto<string>.ErrorResponse("Bus service request not found");

            busServiceRequest.Status = request.Status;
            busServiceRequest.AdminNotes = request.AdminNotes;
            busServiceRequest.ProcessedDate = DateTime.UtcNow;
            busServiceRequest.ProcessedByUserId = adminUserId;

            await _busServiceRequestRepository.UpdateAsync(busServiceRequest);

            // Update student record if approved
            if (request.Status == BusServiceRequestStatus.Approved)
            {
                var student = await _studentRepository.GetByIdAsync(busServiceRequest.StudentId);
                if (student != null)
                {
                    switch (busServiceRequest.RequestType)
                    {
                        case BusServiceRequestType.Add:
                            student.UsesBusService = true;
                            student.DistanceFromSchool = busServiceRequest.NewDistanceFromSchool;
                            break;
                        case BusServiceRequestType.Remove:
                            student.UsesBusService = false;
                            student.DistanceFromSchool = null;
                            // Cancel any pending bus fee payments (no refund for paid fees)
                            await CancelPendingBusFeesAsync(student.Id);
                            break;
                        case BusServiceRequestType.Change:
                            student.DistanceFromSchool = busServiceRequest.NewDistanceFromSchool;
                            // Generate one-time distance change fee
                            await GenerateDistanceChangeFeeAsync(student);
                            break;
                    }
                    await _studentRepository.UpdateAsync(student);
                    
                    // Generate bus fee payments for approved Add requests
                    if (busServiceRequest.RequestType == BusServiceRequestType.Add)
                    {
                        await GenerateBusFeesAsync(student);
                    }
                }
            }

            var subject = "Bus Service Request Update";
            var message = request.Status == BusServiceRequestStatus.Approved
                ? busServiceRequest.RequestType switch
                {
                    BusServiceRequestType.Remove => $"Bus service for {busServiceRequest.Student.FirstName} {busServiceRequest.Student.LastName} has been discontinued. Note: No refund will be provided for already paid bus fees. {request.AdminNotes}",
                    BusServiceRequestType.Change => $"Bus service distance change for {busServiceRequest.Student.FirstName} {busServiceRequest.Student.LastName} has been approved. A one-time distance change fee of ₹3,000 has been added to your account. {request.AdminNotes}",
                    _ => $"Your bus service request for {busServiceRequest.Student.FirstName} {busServiceRequest.Student.LastName} has been approved. {request.AdminNotes}"
                }
                : $"Your bus service request for {busServiceRequest.Student.FirstName} {busServiceRequest.Student.LastName} has been {request.Status.ToString().ToLower()}. {request.AdminNotes}";
            
            if (busServiceRequest.Student.ParentUserId.HasValue)
            {
                var parentUser = await _studentRepository.GetParentUserAsync(busServiceRequest.Student.ParentUserId.Value);
                if (parentUser != null)
                {
                    await _emailService.SendEmailAsync(parentUser.Email, subject, message);
                    await _smsService.SendSmsAsync(parentUser.PhoneNumber ?? "default", message);
                }
            }
            else
            {
                await _smsService.SendSmsAsync(busServiceRequest.Student.ParentContact ?? "default", message);
            }

            await _notificationService.CreateNotificationAsync(new CreateNotificationDto
            {
                Subject = subject,
                Message = message,
                Type = NotificationType.BusServiceUpdate,
                RecipientUserId = busServiceRequest.Student.ParentUserId ?? 0,
                StudentId = busServiceRequest.StudentId
            });

            return ApiResponseDto<string>.SuccessResponse("", $"Bus service request {request.Status.ToString().ToLower()} successfully");
        }

        public async Task<ApiResponseDto<IEnumerable<BusServiceRequestDto>>> GetBusServiceRequestsAsync()
        {
            var requests = await _busServiceRequestRepository.GetAllAsync();
            var requestDtos = _mapper.Map<List<BusServiceRequestDto>>(requests);
            return ApiResponseDto<IEnumerable<BusServiceRequestDto>>.SuccessResponse(requestDtos);
        }

        public async Task<ApiResponseDto<IEnumerable<BusServiceRequestDto>>> GetBusServiceRequestsByRoleAsync(int userId, string userRole)
        {
            IEnumerable<BusServiceRequest> requests;
            
            switch (userRole)
            {
                case "Admin":
                    requests = await _busServiceRequestRepository.GetAllAsync();
                    break;
                case "Staff":
                    requests = await _busServiceRequestRepository.GetByStaffClassAsync(userId);
                    break;
                case "Parent":
                    requests = await _busServiceRequestRepository.GetByParentUserIdAsync(userId);
                    break;
                default:
                    return ApiResponseDto<IEnumerable<BusServiceRequestDto>>.ErrorResponse("Invalid user role");
            }
            
            var requestDtos = _mapper.Map<List<BusServiceRequestDto>>(requests);
            return ApiResponseDto<IEnumerable<BusServiceRequestDto>>.SuccessResponse(requestDtos);
        }

        public async Task<ApiResponseDto<IEnumerable<BusServiceRequestDto>>> GetRequestsByStudentAsync(int studentId)
        {
            var requests = await _busServiceRequestRepository.GetByStudentIdAsync(studentId);
            var requestDtos = _mapper.Map<List<BusServiceRequestDto>>(requests);
            return ApiResponseDto<IEnumerable<BusServiceRequestDto>>.SuccessResponse(requestDtos);
        }

        public async Task<ApiResponseDto<IEnumerable<BusServiceRequestDto>>> GetPendingRequestsAsync()
        {
            var pendingRequests = await _busServiceRequestRepository.GetPendingRequestsAsync();
            var requestDtos = _mapper.Map<List<BusServiceRequestDto>>(pendingRequests);
            return ApiResponseDto<IEnumerable<BusServiceRequestDto>>.SuccessResponse(requestDtos);
        }

        private async Task GenerateBusFeesAsync(Student student)
        {
            var busFeeStructure = await _feeStructureRepository.GetByClassAndTypeAsync(student.ClassSectionId, "Bus Fee");
            if (busFeeStructure == null) return;

            var currentDate = DateTime.Now;
            var currentMonth = currentDate.Month;
            var currentYear = currentDate.Year;
            

            var remainingMonths = 0;
            if (currentMonth >= 4) 
            {
                remainingMonths = (12 - currentMonth + 1) + 3; 
            }
            else 
            {
                remainingMonths = 3 - currentMonth + 1; // Remaining months till March
            }

            var totalBusFee = busFeeStructure.Amount * remainingMonths;
            var dueDate = currentDate.AddDays(30); // Due in 30 days

            // Create single payment for entire remaining academic year
            var payment = new Payment
            {
                StudentId = student.Id,
                TuitionFee = 0,
                LibraryFee = 0,
                BusFee = totalBusFee,
                TotalAmount = totalBusFee,
                Balance = totalBusFee,
                DueDate = dueDate,
                Status = PaymentStatus.Pending,
                Notes = $"Bus Service Fee - {remainingMonths} months",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            await _paymentRepository.AddAsync(payment);
        }

        private async Task CancelPendingBusFeesAsync(int studentId)
        {
            var pendingBusPayments = await _paymentRepository.GetByStudentIdAsync(studentId);
            var busFeePayments = pendingBusPayments.Where(p => 
                p.Status == PaymentStatus.Pending && 
                p.FeeStructure?.FeeType == "Bus");

            var currentDate = DateTime.Now;
            var currentMonth = currentDate.Month;
            var currentYear = currentDate.Year;

            foreach (var payment in busFeePayments)
            {
                var monthsUsed = 0;
                if (currentMonth >= 4) 
                {
                    monthsUsed = currentMonth - 3;
                }
                else 
                {
                    monthsUsed = 9 + currentMonth; 
                }

                // Get monthly bus fee amount
                var busFeeStructure = await _feeStructureRepository.GetByClassAndTypeAsync(payment.Student.ClassSectionId, "Bus Fee");
                if (busFeeStructure == null) continue;

                var monthlyBusFee = busFeeStructure.Amount;
                var usedAmount = monthlyBusFee * monthsUsed;
                var adjustedAmount = Math.Max(0, payment.TotalAmount - usedAmount);

                if (adjustedAmount > 0)
                {
                    // Reduce the payment amount by deducting used months
                    payment.TotalAmount = adjustedAmount;
                    payment.Balance = adjustedAmount;
                    payment.UpdatedAt = DateTime.Now;
                    await _paymentRepository.UpdateAsync(payment);
                }
                else
                {
                    // If used amount equals or exceeds total, cancel the payment
                    payment.Status = PaymentStatus.Cancelled;
                    payment.UpdatedAt = DateTime.Now;
                    await _paymentRepository.UpdateAsync(payment);
                }
            }
        }

        private async Task GenerateDistanceChangeFeeAsync(Student student)
        {
            const decimal DISTANCE_CHANGE_FEE = 3000m;
            var currentDate = DateTime.Now;
            var dueDate = currentDate.AddDays(30);

            // Create one-time distance change fee payment
            var payment = new Payment
            {
                StudentId = student.Id,
                TuitionFee = 0,
                LibraryFee = 0,
                BusFee = DISTANCE_CHANGE_FEE,
                TotalAmount = DISTANCE_CHANGE_FEE,
                Balance = DISTANCE_CHANGE_FEE,
                DueDate = dueDate,
                Status = PaymentStatus.Pending,
                Notes = "Bus Service Distance Change Fee",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            await _paymentRepository.AddAsync(payment);
        }
    }
}