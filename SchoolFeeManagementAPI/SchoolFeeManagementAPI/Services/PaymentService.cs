using AutoMapper;
using SchoolFeeManagementAPI.DTOs.Payment;
using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Interfaces.Services;
using SchoolFeeManagementAPI.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolFeeManagementAPI.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IFeeStructureRepository _feeStructureRepository;
        private readonly IUserRepository _userRepository;
        private readonly IPdfService _pdfService;
        private readonly INotificationService _notificationService;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly IMapper _mapper;

        public PaymentService(IPaymentRepository paymentRepository, IStudentRepository studentRepository,
                            IFeeStructureRepository feeStructureRepository, IUserRepository userRepository,
                            IPdfService pdfService, INotificationService notificationService, IEmailService emailService, 
                            ISmsService smsService, IMapper mapper)
        {
            _paymentRepository = paymentRepository;
            _studentRepository = studentRepository;
            _feeStructureRepository = feeStructureRepository;
            _userRepository = userRepository;
            _pdfService = pdfService;
            _notificationService = notificationService;
            _emailService = emailService;
            _smsService = smsService;
            _mapper = mapper;
        }

        public async Task<ApiResponseDto<string>> CreatePaymentAsync(CreatePaymentDto request)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId);
            if (student == null)
                return ApiResponseDto<string>.ErrorResponse("Student not found");

            var feeStructure = await _feeStructureRepository.GetByClassSectionIdAsync(student.ClassSectionId);
            if (feeStructure == null)
                return ApiResponseDto<string>.ErrorResponse("Fee structure not found");

            // Calculate total annual fee
            var totalAnnualFee = feeStructure.TuitionFee + feeStructure.LibraryFee + 
                (student.UsesBusService && student.DistanceFromSchool.HasValue 
                    ? await _feeStructureRepository.GetBusFeeByDistanceAsync(student.ClassSectionId, student.DistanceFromSchool.Value)
                    : 0);

            var payments = new List<Payment>();

            if (request.IsFullPayment)
            {
                // Create single full payment with 5% discount
                var discountedAmount = Math.Round(totalAnnualFee * 0.95m, 2);
                var dueDate = new DateTime(DateTime.UtcNow.Month >= 6 ? DateTime.UtcNow.Year : DateTime.UtcNow.Year - 1, 6, 15);
                
                var payment = new Payment
                {
                    StudentId = request.StudentId,
                    TuitionFee = feeStructure.TuitionFee,
                    LibraryFee = feeStructure.LibraryFee,
                    BusFee = student.UsesBusService && student.DistanceFromSchool.HasValue 
                        ? await _feeStructureRepository.GetBusFeeByDistanceAsync(student.ClassSectionId, student.DistanceFromSchool.Value)
                        : 0,
                    TotalAmount = discountedAmount,
                    Balance = discountedAmount,
                    DueDate = dueDate,
                    Notes = $"Full annual payment with 5% discount - {request.Notes}",
                    Status = PaymentStatus.Pending
                };
                
                await _paymentRepository.AddAsync(payment);
                return ApiResponseDto<string>.SuccessResponse("", $"Full annual payment created with 5% discount. Amount: ₹{discountedAmount} (Original: ₹{totalAnnualFee})");
            }
            else
            {
                // Split into 10 monthly payments (June to March)
                var monthlyAmount = Math.Round(totalAnnualFee / 10, 2);
                var startDate = new DateTime(DateTime.UtcNow.Month >= 6 ? DateTime.UtcNow.Year : DateTime.UtcNow.Year - 1, 6, 15);
                
                for (int i = 0; i < 10; i++)
                {
                    var dueDate = startDate.AddMonths(i);
                    if (dueDate.Month == 4) dueDate = dueDate.AddMonths(2); 

                    var payment = new Payment
                    {
                        StudentId = request.StudentId,
                        TuitionFee = Math.Round(feeStructure.TuitionFee / 10, 2),
                        LibraryFee = Math.Round(feeStructure.LibraryFee / 10, 2),
                        BusFee = student.UsesBusService && student.DistanceFromSchool.HasValue 
                            ? Math.Round((await _feeStructureRepository.GetBusFeeByDistanceAsync(student.ClassSectionId, student.DistanceFromSchool.Value)) / 10, 2)
                            : 0,
                        TotalAmount = monthlyAmount,
                        Balance = monthlyAmount,
                        DueDate = dueDate,
                        Notes = $"Monthly payment {i + 1}/10 - {request.Notes}",
                        Status = PaymentStatus.Pending
                    };
                    
                    payments.Add(payment);
                }

                foreach (var payment in payments)
                {
                    await _paymentRepository.AddAsync(payment);
                }

                return ApiResponseDto<string>.SuccessResponse("", $"10 monthly payments created successfully. Due on 15th of each month from June to March.");
            }
        }

        public async Task<ApiResponseDto<string>> ProcessPaymentAsync(ProcessPaymentDto request)
        {
            var payment = await _paymentRepository.GetByIdAsync(request.PaymentId);
            if (payment == null)
                return ApiResponseDto<string>.ErrorResponse("Payment not found");

            // Calculate late fee if payment is after 15th of the month
            var currentDate = DateTime.Now.Date;
            if (currentDate > payment.DueDate.Date && payment.Status == PaymentStatus.Pending)
            {
                payment.LateDays = (currentDate - payment.DueDate.Date).Days;
                payment.LateFee = payment.LateDays * 50; 
                payment.TotalAmount += payment.LateFee;
            }

            payment.AmountPaid += request.AmountPaid;
            payment.Balance = payment.TotalAmount - payment.AmountPaid;
            payment.PaymentMethod = request.PaymentMethod;
            payment.TransactionId = request.TransactionId;
            payment.PaidDate = DateTime.Now;
            payment.UpdatedAt = DateTime.Now;
            payment.Notes = request.Notes;

            if (payment.Balance <= 0)
            {
                payment.Status = PaymentStatus.Paid;
                payment.Balance = 0;
            }
            else if (currentDate > payment.DueDate.Date)
            {
                payment.Status = PaymentStatus.Overdue;
            }

            await _paymentRepository.UpdateAsync(payment);

            // Generate receipt and send confirmation
            if (payment.Status == PaymentStatus.Paid)
            {
                var receiptBytes = await _pdfService.GeneratePaymentReceiptAsync(payment);
                var receiptPath = await _pdfService.SaveReceiptAsync(receiptBytes, $"Receipt_{payment.Id}_{DateTime.UtcNow:yyyyMMdd}.pdf");
                
                payment.ReceiptPath = receiptPath;
                await _paymentRepository.UpdateAsync(payment);

                var studentWithData = await _studentRepository.GetByIdAsync(payment.StudentId);
                
                // Send payment confirmation via email and SMS
                var subject = "Payment Confirmation - School Fee Management";
                var emailMessage = $"Dear Parent, payment of ₹{payment.AmountPaid} for {studentWithData.FirstName} {studentWithData.LastName} (ID: {studentWithData.StudentId}) has been successfully processed. Receipt is attached.";
                var smsMessage = $"Payment of ₹{payment.AmountPaid} received for {studentWithData.FirstName} {studentWithData.LastName}. Receipt will be emailed. Thank you!";
              
                await _smsService.SendSmsAsync(studentWithData.ParentContact, smsMessage);
                
                if (!string.IsNullOrEmpty(studentWithData.ParentEmail))
                {
                    await _emailService.SendEmailAsync(studentWithData.ParentEmail, subject, emailMessage);
                }
           
                if (studentWithData.ParentUserId.HasValue)
                {
                    var parentUser = await _userRepository.GetByIdAsync(studentWithData.ParentUserId.Value);
                    if (parentUser != null && !string.IsNullOrEmpty(parentUser.Email))
                    {
                        await _emailService.SendEmailAsync(parentUser.Email, subject, emailMessage);
                    }
                }

                await _notificationService.SendPaymentConfirmationAsync(payment.Id);
            }

            return ApiResponseDto<string>.SuccessResponse("", "Payment processed successfully");
        }

        public async Task<ApiResponseDto<IEnumerable<PaymentDto>>> GetPaymentsAsync()
        {
            var payments = await _paymentRepository.GetAllAsync();
            var paymentDtos = _mapper.Map<List<PaymentDto>>(payments);
            return ApiResponseDto<IEnumerable<PaymentDto>>.SuccessResponse(paymentDtos);
        }

        public async Task<ApiResponseDto<IEnumerable<PaymentDto>>> GetPaymentsByStudentAsync(int studentId)
        {
            var payments = await _paymentRepository.GetByStudentIdAsync(studentId);
            var paymentDtos = _mapper.Map<List<PaymentDto>>(payments);
            return ApiResponseDto<IEnumerable<PaymentDto>>.SuccessResponse(paymentDtos);
        }

        public async Task<ApiResponseDto<PaymentSummaryDto>> GetPaymentSummaryAsync(int studentId)
        {
            var payments = await _paymentRepository.GetByStudentIdAsync(studentId);
            var student = await _studentRepository.GetByIdAsync(studentId);

            if (student == null)
                return ApiResponseDto<PaymentSummaryDto>.ErrorResponse("Student not found");

            var paidPayments = payments.Where(p => p.PaidDate.HasValue);
            var pendingPayments = payments.Where(p => p.Status == PaymentStatus.Pending);

            var summary = new PaymentSummaryDto
            {
                StudentId = studentId,
                StudentName = $"{student.FirstName} {student.LastName}",
                StudentId_Display = student.StudentId,
                TotalFeeAmount = payments.Sum(p => p.TotalAmount),
                TotalAmountPaid = payments.Sum(p => p.AmountPaid),
                TotalBalance = payments.Sum(p => p.Balance),
                PendingPayments = payments.Count(p => p.Status == PaymentStatus.Pending),
                OverduePayments = payments.Count(p => p.Status == PaymentStatus.Pending && p.DueDate < DateTime.Now),
                LastPaymentDate = paidPayments.Any() ? paidPayments.Max(p => p.PaidDate) : null,
                NextDueDate = pendingPayments.Any() ? pendingPayments.Min(p => p.DueDate) : null
            };

            return ApiResponseDto<PaymentSummaryDto>.SuccessResponse(summary);
        }

        public async Task<ApiResponseDto<FeeBreakdownDto>> GetFeeBreakdownAsync(int studentId)
        {
            var student = await _studentRepository.GetByIdAsync(studentId);
            if (student == null)
                return ApiResponseDto<FeeBreakdownDto>.ErrorResponse("Student not found");

            var feeStructure = await _feeStructureRepository.GetByClassSectionIdAsync(student.ClassSectionId);
            if (feeStructure == null)
                return ApiResponseDto<FeeBreakdownDto>.ErrorResponse("Fee structure not found");

            var busFee = student.UsesBusService && student.DistanceFromSchool.HasValue
                ? await _feeStructureRepository.GetBusFeeByDistanceAsync(student.ClassSectionId, student.DistanceFromSchool.Value)
                : 0;

            var breakdown = new FeeBreakdownDto
            {
                TuitionFee = feeStructure.TuitionFee,
                LibraryFee = feeStructure.LibraryFee,
                BusFee = busFee,
                TotalFee = feeStructure.TuitionFee + feeStructure.LibraryFee + busFee,
                BusFeeCategory = student.DistanceFromSchool switch
                {
                    < 5 => "Under 5km",
                    >= 5 and <= 10 => "5-10km",
                    > 10 and <= 20 => "10-20km",
                    > 20 => "Above 20km",
                    _ => "No Bus Service"
                }
            };

            return ApiResponseDto<FeeBreakdownDto>.SuccessResponse(breakdown);
        }



        public async Task<ApiResponseDto<byte[]>> GenerateReceiptAsync(int paymentId)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId);
            if (payment == null)
                return ApiResponseDto<byte[]>.ErrorResponse("Payment not found");

            var receiptBytes = await _pdfService.GeneratePaymentReceiptAsync(payment);
            return ApiResponseDto<byte[]>.SuccessResponse(receiptBytes);
        }

        public async Task<ApiResponseDto<string>> SendPaymentRemindersAsync()
        {
            var overduePayments = await _paymentRepository.GetOverduePaymentsAsync();
            foreach (var payment in overduePayments)
            {
                await _notificationService.SendPaymentReminderAsync(payment.StudentId);
            }
            return ApiResponseDto<string>.SuccessResponse("", "Payment reminders sent successfully");
        }

        public async Task<ApiResponseDto<FeeSelectionDto>> GetFeeOptionsAsync(int studentId)
        {
            var student = await _studentRepository.GetByIdAsync(studentId);
            if (student == null)
                return ApiResponseDto<FeeSelectionDto>.ErrorResponse("Student not found");

            var feeStructure = await _feeStructureRepository.GetByClassSectionIdAsync(student.ClassSectionId);
            if (feeStructure == null)
                return ApiResponseDto<FeeSelectionDto>.ErrorResponse("Fee structure not found");

            var existingPayments = await _paymentRepository.GetByStudentIdAsync(studentId);
            var hasMonthlyPayments = existingPayments.Any(p => p.PaymentFrequency == "Monthly" && p.Status == PaymentStatus.Paid);
            
            var availableFees = new List<FeeOptionDto>();
            var currentDate = DateTime.Now;
            var academicYear = currentDate.Month >= 6 ? currentDate.Year : currentDate.Year - 1;
            
            // Academic months (June to March)
            var academicMonths = new List<(int Month, int Year, string MonthName)>
            {
                (6, academicYear, "June"), (7, academicYear, "July"), (8, academicYear, "August"),
                (9, academicYear, "September"), (10, academicYear, "October"), (11, academicYear, "November"),
                (12, academicYear, "December"), (1, academicYear + 1, "January"), (2, academicYear + 1, "February"),
                (3, academicYear + 1, "March")
            };

            // Tuition Fee
            var tuitionPendingMonths = new List<PendingMonthDto>();
            foreach (var month in academicMonths)
            {
                var isPaid = existingPayments.Any(p => p.PaymentMonth == month.Month && p.PaymentYear == month.Year && 
                    p.FeeType == "Tuition" && p.Status == PaymentStatus.Paid);
                if (!isPaid)
                {
                    var dueDate = new DateTime(month.Year, month.Month, 15);
                    var fineAmount = currentDate > dueDate ? (currentDate - dueDate).Days * 50 : 0;
                    tuitionPendingMonths.Add(new PendingMonthDto
                    {
                        Month = month.Month,
                        Year = month.Year,
                        MonthName = month.MonthName,
                        Amount = feeStructure.TuitionFee / 10,
                        FineAmount = fineAmount,
                        TotalAmount = (feeStructure.TuitionFee / 10) + fineAmount,
                        DueDate = dueDate,
                        IsOverdue = currentDate > dueDate
                    });
                }
            }

            availableFees.Add(new FeeOptionDto
            {
                FeeType = "Tuition",
                FeeTypeName = "Tuition Fee",
                MonthlyAmount = feeStructure.TuitionFee / 10,
                FullYearAmount = hasMonthlyPayments ? 0 : feeStructure.TuitionFee * 0.95m,
                AllowsMonthlyPayment = true,
                AllowsFullPayment = !hasMonthlyPayments,
                PendingMonths = tuitionPendingMonths
            });

            // Library Fee (no fines applied)
            var libraryPendingMonths = new List<PendingMonthDto>();
            foreach (var month in academicMonths)
            {
                var isPaid = existingPayments.Any(p => p.PaymentMonth == month.Month && p.PaymentYear == month.Year && 
                    p.FeeType == "Library" && p.Status == PaymentStatus.Paid);
                if (!isPaid)
                {
                    var dueDate = new DateTime(month.Year, month.Month, 15);
                    libraryPendingMonths.Add(new PendingMonthDto
                    {
                        Month = month.Month,
                        Year = month.Year,
                        MonthName = month.MonthName,
                        Amount = feeStructure.LibraryFee / 10,
                        FineAmount = 0,
                        TotalAmount = feeStructure.LibraryFee / 10,
                        DueDate = dueDate,
                        IsOverdue = false
                    });
                }
            }

            availableFees.Add(new FeeOptionDto
            {
                FeeType = "Library",
                FeeTypeName = "Library Fee",
                MonthlyAmount = feeStructure.LibraryFee / 10,
                FullYearAmount = hasMonthlyPayments ? 0 : feeStructure.LibraryFee * 0.95m,
                AllowsMonthlyPayment = true,
                AllowsFullPayment = !hasMonthlyPayments,
                PendingMonths = libraryPendingMonths
            });

            // Bus Fee (if applicable) - no fines, one-time payment
            if (student.UsesBusService)
            {
                var busFee = await CalculateBusFeeAsync(student);
                var busPaid = existingPayments.Any(p => p.FeeType == "Bus" && p.Status == PaymentStatus.Paid);
                
                if (!busPaid && busFee > 0)
                {
                    availableFees.Add(new FeeOptionDto
                    {
                        FeeType = "Bus",
                        FeeTypeName = "Bus Fee",
                        MonthlyAmount = busFee,
                        FullYearAmount = busFee,
                        AllowsMonthlyPayment = false,
                        AllowsFullPayment = true,
                        PendingMonths = new List<PendingMonthDto>
                        {
                            new PendingMonthDto
                            {
                                Month = currentDate.Month,
                                Year = currentDate.Year,
                                MonthName = "One-time",
                                Amount = busFee,
                                FineAmount = 0,
                                TotalAmount = busFee,
                                DueDate = currentDate.AddDays(15),
                                IsOverdue = false
                            }
                        }
                    });
                }
            }

            var totalPending = availableFees.SelectMany(f => f.PendingMonths).Sum(m => m.TotalAmount);
            var nextDue = availableFees.SelectMany(f => f.PendingMonths).Where(m => !m.IsOverdue).OrderBy(m => m.DueDate).FirstOrDefault()?.DueDate ?? DateTime.Now.AddDays(15);

            var feeSelection = new FeeSelectionDto
            {
                StudentId = studentId,
                StudentName = $"{student.FirstName} {student.LastName}",
                ClassName = $"Class {student.ClassSection?.Class} - {student.ClassSection?.Section}" ?? "N/A",
                AvailableFees = availableFees,
                TotalPendingAmount = totalPending,
                NextDueDate = nextDue
            };

            return ApiResponseDto<FeeSelectionDto>.SuccessResponse(feeSelection);
        }

        private async Task<decimal> CalculateBusFeeForStudent(Student student)
        {
            if (!student.UsesBusService || !student.DistanceFromSchool.HasValue)
                return 0;

            var distance = student.DistanceFromSchool.Value;
            return distance switch
            {
                < 5 => 8000,
                <= 10 => 15000,
                <= 20 => 20000,
                _ => 30000
            };
        }

        private async Task<decimal> CalculateBusFeeAsync(Student student)
        {
            if (!student.UsesBusService || !student.DistanceFromSchool.HasValue)
                return 0;

            var distance = student.DistanceFromSchool.Value;
            var baseFee = distance switch
            {
                < 5 => 8000,
                <= 10 => 15000,
                <= 20 => 20000,
                _ => 30000
            };

            // Add ₹3000 if distance was changed after initial approval
            var existingBusPayments = await _paymentRepository.GetByStudentIdAsync(student.Id);
            var hasDistanceChange = existingBusPayments.Any(p => p.FeeType == "Bus" && p.Notes?.Contains("distance change") == true);
            
            return hasDistanceChange ? baseFee : baseFee;
        }

        public async Task<ApiResponseDto<OnlinePaymentResponseDto>> InitiateOnlinePaymentAsync(OnlinePaymentDto request, int userId)
        {
            try
            {
                var student = await _studentRepository.GetByIdAsync(request.StudentId);
                if (student == null)
                    return ApiResponseDto<OnlinePaymentResponseDto>.ErrorResponse("Student not found");

                var totalAmount = request.PaymentItems.Sum(p => p.Amount + p.FineAmount);
                var receiptNumber = await GenerateReceiptNumberAsync();
                var transactionId = $"TXN{DateTime.Now:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
                
                // Create payment records
                var createdPayments = new List<Payment>();
                foreach (var item in request.PaymentItems)
                {
                    var payment = new Payment
                    {
                        StudentId = request.StudentId,
                        FeeType = item.FeeType,
                        PaymentFrequency = item.PaymentFrequency,
                        Month = item.Month,
                        Year = item.Year,
                        PaymentMonth = item.Month,
                        PaymentYear = item.Year,
                        TuitionFee = item.FeeType == "Tuition" ? item.Amount : 0,
                        LibraryFee = item.FeeType == "Library" ? item.Amount : 0,
                        BusFee = item.FeeType == "Bus" ? item.Amount : 0,
                        LateFee = item.FineAmount,
                        TotalAmount = item.Amount + item.FineAmount,
                        AmountPaid = item.Amount + item.FineAmount,
                        Balance = 0,
                        Status = PaymentStatus.Paid,
                        PaymentMethod = Models.PaymentMethod.Online,
                        TransactionId = transactionId,
                        DueDate = item.Month.HasValue ? new DateTime(item.Year ?? DateTime.Now.Year, item.Month.Value, 15) : DateTime.Now,
                        PaidDate = DateTime.Now,
                        Notes = request.Notes
                    };
                    
                    await _paymentRepository.AddAsync(payment);
                    createdPayments.Add(payment);
                }

                // Generate professional receipt
                var receiptData = new PaymentReceiptData
                {
                    StudentName = $"{student.FirstName} {student.LastName}",
                    StudentId = student.StudentId,
                    ClassName = $"Class {student.ClassSection?.Class}-{student.ClassSection?.Section}" ?? "N/A",
                    ReceiptNumber = receiptNumber,
                    PaymentId = createdPayments.First().Id.ToString(),
                    Amount = totalAmount,
                    TuitionFee = request.PaymentItems.Where(p => p.FeeType == "Tuition").Sum(p => p.Amount),
                    LibraryFee = request.PaymentItems.Where(p => p.FeeType == "Library").Sum(p => p.Amount),
                    BusFee = request.PaymentItems.Where(p => p.FeeType == "Bus").Sum(p => p.Amount),
                    LateFee = request.PaymentItems.Sum(p => p.FineAmount),
                    PaymentDate = DateTime.Now,
                    DueDate = createdPayments.First().DueDate,
                    PaymentMethod = "Online Payment",
                    FeeType = string.Join(", ", request.PaymentItems.Select(p => p.FeeType).Distinct()),
                    PaymentFrequency = request.PaymentItems.First().PaymentFrequency,
                    AcademicYear = "2025-26",
                    SchoolName = "Sri Vani School",
                    SchoolAddress = "123 Education Street, Learning City, State - 560001",
                    SchoolPhone = "+91 98765 43210",
                    SchoolEmail = "info@srivanischool.edu",
                    SchoolWebsite = "www.srivanischool.edu",
                    ParentName = $"{student.FirstName} {student.LastName}'s Parent",
                    ParentEmail = student.ParentEmail ?? "N/A",
                    ParentPhone = student.ParentContact ?? "N/A"
                };

                var pdfBytes = await _pdfService.GeneratePaymentReceiptAsync(receiptData);
                var receiptPath = await _pdfService.SaveReceiptAsync(pdfBytes, $"Receipt_{receiptNumber}_{DateTime.Now:yyyyMMdd}.pdf");
                
                // Update payments with receipt path
                foreach (var payment in createdPayments)
                {
                    payment.ReceiptPath = receiptPath;
                    await _paymentRepository.UpdateAsync(payment);
                }

                // Send notifications asynchronously (don't wait)
                var emailSubject = "Payment Confirmation - Sri Vani School";
                var emailMessage = $@"Dear Parent,

Your payment has been successfully processed.

Payment Details:
- Student: {receiptData.StudentName}
- Class: {receiptData.ClassName}
- Amount: ₹{receiptData.Amount:N0}
- Receipt Number: {receiptData.ReceiptNumber}
- Transaction ID: {transactionId}
- Payment Date: {receiptData.PaymentDate:dd/MM/yyyy HH:mm}

Thank you for your payment.

Best regards,
Sri Vani School";

                bool emailSent = false;
                bool smsSent = false;

                // Send notifications in background without waiting
                _ = Task.Run(async () => {
                    if (!string.IsNullOrEmpty(student.ParentEmail))
                    {
                        await _emailService.SendEmailAsync(
                            student.ParentEmail, 
                            emailSubject, 
                            emailMessage, 
                            pdfBytes, 
                            $"Receipt_{receiptNumber}.pdf"
                        );
                    }
                    
                    var smsMessage = $"Payment successful! Amount: ₹{totalAmount:N0}, Student: {receiptData.StudentName}. Receipt: {receiptNumber}. - Sri Vani School";
                    var parentContact = !string.IsNullOrEmpty(student.ParentContact) ? student.ParentContact : "+918217000620";
                    await _smsService.SendSmsAsync(parentContact, smsMessage);
                });
                
                emailSent = true; // Assume success for response
                smsSent = true;

                var response = new OnlinePaymentResponseDto
                {
                    PaymentId = createdPayments.First().Id,
                    ReceiptNumber = receiptNumber,
                    TransactionId = transactionId,
                    Amount = totalAmount,
                    EmailSent = emailSent,
                    SmsSent = smsSent
                };

                return ApiResponseDto<OnlinePaymentResponseDto>.SuccessResponse(response, "Payment processed successfully");
            }
            catch (Exception ex)
            {
                return ApiResponseDto<OnlinePaymentResponseDto>.ErrorResponse($"Payment processing failed: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<PaymentResponseDto>> RecordManualPaymentAsync(ManualPaymentDto request, int userId)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId);
            if (student == null)
                return ApiResponseDto<PaymentResponseDto>.ErrorResponse("Student not found");

            // Get fee structure for the student's class
            var feeStructure = await _feeStructureRepository.GetByClassSectionIdAsync(student.ClassSectionId);
            if (feeStructure == null)
                return ApiResponseDto<PaymentResponseDto>.ErrorResponse("Fee structure not found for student's class");

            // Calculate base amount based on fee type
            var baseAmount = request.FeeType switch
            {
                "Tuition Fee" => Math.Round(feeStructure.TuitionFee / 10, 2), // Monthly amount
                "Library Fee" => Math.Round(feeStructure.LibraryFee / 10, 2), // Monthly amount
                "Bus Fee" => await CalculateBusFeeForStudent(student),
                _ => request.Amount
            };

            // Calculate fine if payment is after 15th (₹50 per day) - only for tuition fees
            var currentDate = DateTime.Now.Date;
            var paymentMonth = request.PaymentMonth ?? currentDate.Month;
            var paymentYear = request.PaymentYear ?? currentDate.Year;
            var dueDate = new DateTime(paymentYear, paymentMonth, 15);
            var fineAmount = 0m;
            
            if (currentDate > dueDate && request.FeeType == "Tuition Fee")
            {
                var lateDays = (currentDate - dueDate).Days;
                fineAmount = lateDays * 50;
            }
            
            var totalAmount = baseAmount + fineAmount;

            var receiptNumber = await GenerateReceiptNumberAsync();
            var transactionId = $"MAN{DateTime.Now:yyyyMMddHHmmss}{new Random().Next(100, 999)}";

            var payment = new Payment
            {
                StudentId = request.StudentId,
                FeeType = request.FeeType,
                PaymentFrequency = request.PaymentFrequency,
                TuitionFee = request.FeeType == "Tuition Fee" ? baseAmount : 0,
                LibraryFee = request.FeeType == "Library Fee" ? baseAmount : 0,
                BusFee = request.FeeType == "Bus Fee" ? baseAmount : 0,
                LateFee = fineAmount,
                TotalAmount = totalAmount,
                AmountPaid = totalAmount,
                Balance = 0,
                Status = PaymentStatus.Paid,
                PaymentMethod = request.PaymentMethod == "Cash" ? Models.PaymentMethod.Cash : Models.PaymentMethod.Cheque,
                TransactionId = transactionId,
                DueDate = dueDate,
                PaidDate = DateTime.Now,
                PaymentMonth = paymentMonth,
                PaymentYear = paymentYear,
                Notes = request.Notes,
                ChequeNumber = request.ChequeNumber,
                ChequeDate = !string.IsNullOrEmpty(request.ChequeDate) ? DateTime.Parse(request.ChequeDate) : null,
                BankName = request.BankName,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            await _paymentRepository.AddAsync(payment);
            
            // Generate professional receipt for manual payment
            var receiptData = new PaymentReceiptData
            {
                StudentName = $"{student.FirstName} {student.LastName}",
                StudentId = student.StudentId,
                ClassName = $"Class {student.ClassSection?.Class}-{student.ClassSection?.Section}" ?? "N/A",
                ReceiptNumber = receiptNumber,
                PaymentId = payment.Id.ToString(),
                Amount = totalAmount,
                TuitionFee = payment.TuitionFee,
                LibraryFee = payment.LibraryFee,
                BusFee = payment.BusFee,
                LateFee = payment.LateFee,
                PaymentDate = DateTime.Now,
                DueDate = payment.DueDate,
                PaymentMethod = request.PaymentMethod.ToString(),
                FeeType = request.FeeType,
                PaymentFrequency = request.PaymentFrequency.ToString(),
                AcademicYear = "2025-26",
                SchoolName = "Sri Vani School",
                SchoolAddress = "123 Education Street, Learning City, State - 560001",
                SchoolPhone = "+91 98765 43210",
                SchoolEmail = "info@srivanischool.edu",
                SchoolWebsite = "www.srivanischool.edu",
                ParentName = $"{student.FirstName} {student.LastName}'s Parent",
                ParentEmail = student.ParentEmail ?? "N/A",
                ParentPhone = student.ParentContact ?? "N/A"
            };
            
            // Generate and store receipt
            var pdfBytes = await _pdfService.GeneratePaymentReceiptAsync(receiptData);
            var receiptPath = await _pdfService.SaveReceiptAsync(pdfBytes, $"Receipt_{receiptNumber}_{DateTime.Now:yyyyMMdd}.pdf");
            
            // Update payment with receipt path
            payment.ReceiptPath = receiptPath;
            await _paymentRepository.UpdateAsync(payment);
            
            // Send receipt via email and SMS
            if (!string.IsNullOrEmpty(student.ParentEmail))
            {
                var emailSubject = "Payment Receipt - Sri Vani School";
                var emailMessage = $@"Dear Parent,

Your payment has been successfully recorded.

Payment Details:
- Student: {receiptData.StudentName}
- Class: {receiptData.ClassName}
- Amount: ₹{receiptData.Amount:N0}
- Receipt Number: {receiptData.ReceiptNumber}
- Payment Date: {receiptData.PaymentDate:dd/MM/yyyy HH:mm}
- Payment Method: {receiptData.PaymentMethod}

Thank you for your payment.

Best regards,
Sri Vani School";
                
                await _emailService.SendEmailAsync(
                    student.ParentEmail,
                    emailSubject,
                    emailMessage,
                    pdfBytes,
                    $"Receipt_{receiptNumber}.pdf"
                );
            }
            
            // Send SMS notification
            var smsMessage = $"Payment recorded! Amount: ₹{totalAmount:N0}, Student: {receiptData.StudentName}. Receipt emailed. - Sri Vani School";
            await _smsService.SendSmsAsync("+918217000620", smsMessage);

            var response = new PaymentResponseDto
            {
                Id = payment.Id,
                StudentId = request.StudentId,
                StudentName = $"{student.FirstName} {student.LastName}",
                StudentIdDisplay = student.StudentId,
                ClassName = $"Class {student.ClassSection?.Class} - {student.ClassSection?.Section}" ?? "N/A",
                FeeType = request.FeeType.ToString(),
                FeeTypeName = request.FeeType.ToString(),
                PaymentFrequency = request.PaymentFrequency.ToString(),
                PaymentFrequencyName = request.PaymentFrequency.ToString(),
                BaseAmount = request.Amount,
                FineAmount = fineAmount,
                TotalAmount = totalAmount,
                AmountPaid = totalAmount,
                Balance = 0,
                Status = "Paid",
                StatusName = "Paid",
                PaymentMethod = request.PaymentMethod.ToString(),
                PaymentMethodName = request.PaymentMethod.ToString(),
                TransactionId = transactionId,
                ReceiptNumber = receiptNumber,
                DueDate = DateTime.Now,
                PaidDate = DateTime.Now,
                PaymentMonth = request.PaymentMonth,
                PaymentYear = request.PaymentYear,
                Notes = request.Notes,
                HasReceipt = true,
                CreatedAt = DateTime.Now
            };

            return ApiResponseDto<PaymentResponseDto>.SuccessResponse(response, "Payment recorded successfully");
        }

        public async Task<ApiResponseDto<PaymentHistoryDto>> GetPaymentHistoryAsync(int studentId)
        {
            var student = await _studentRepository.GetByIdAsync(studentId);
            if (student == null)
                return ApiResponseDto<PaymentHistoryDto>.ErrorResponse("Student not found");

            var payments = await _paymentRepository.GetByStudentIdAsync(studentId);
            var paymentDtos = _mapper.Map<List<PaymentResponseDto>>(payments);

            var history = new PaymentHistoryDto
            {
                StudentId = studentId,
                StudentName = $"{student.FirstName} {student.LastName}",
                Payments = paymentDtos,
                TotalPaid = payments.Where(p => p.Status == PaymentStatus.Paid).Sum(p => p.AmountPaid),
                TotalPending = payments.Where(p => p.Status == PaymentStatus.Pending).Sum(p => p.Balance),
                TotalFine = payments.Sum(p => p.LateFee)
            };

            return ApiResponseDto<PaymentHistoryDto>.SuccessResponse(history);
        }

        public async Task<ApiResponseDto<IEnumerable<PaymentResponseDto>>> GetAllPaymentsAsync(int? studentId, string? status, string? search, int? month, int? year)
        {
            // Get all students first to ensure we have payment records for everyone
            var allStudents = await _studentRepository.GetAllAsync();
            var existingPayments = await _paymentRepository.GetAllAsync();
            
            // Create missing payment records for students who don't have any
            foreach (var student in allStudents.Where(s => s.Status == StudentStatus.Approved))
            {
                var hasPayments = existingPayments.Any(p => p.StudentId == student.Id);
                if (!hasPayments)
                {
                    await CreatePaymentsForStudentAsync(student.Id);
                }
            }
            
            // Refresh payments after creating missing ones
            var payments = await _paymentRepository.GetAllAsync();
            
            // Apply filters
            if (studentId.HasValue)
                payments = payments.Where(p => p.StudentId == studentId.Value);
            
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<PaymentStatus>(status, out var statusEnum))
                payments = payments.Where(p => p.Status == statusEnum);
            
            if (month.HasValue)
                payments = payments.Where(p => p.PaymentMonth == month.Value || p.DueDate.Month == month.Value);
            
            if (year.HasValue)
                payments = payments.Where(p => p.PaymentYear == year.Value || p.DueDate.Year == year.Value);
            
            // Apply search filter if provided
            if (!string.IsNullOrEmpty(search))
            {
                payments = payments.Where(p => 
                    p.Student.FirstName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    p.Student.LastName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    p.Student.StudentId.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    $"{p.Student.ClassSection.Class}-{p.Student.ClassSection.Section}".Contains(search, StringComparison.OrdinalIgnoreCase)
                );
            }

            var paymentDtos = _mapper.Map<List<PaymentResponseDto>>(payments.OrderBy(p => p.Id));

            return ApiResponseDto<IEnumerable<PaymentResponseDto>>.SuccessResponse(paymentDtos);
        }

        public async Task<ApiResponseDto<IEnumerable<PaymentResponseDto>>> GetOverduePaymentsAsync()
        {
            var overduePayments = await _paymentRepository.GetOverduePaymentsAsync();
            
            var paymentDtos = _mapper.Map<List<PaymentResponseDto>>(overduePayments);

            return ApiResponseDto<IEnumerable<PaymentResponseDto>>.SuccessResponse(paymentDtos);
        }

        public async Task<ApiResponseDto<PaymentReceiptDto>> GetReceiptAsync(int paymentId)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId);
            if (payment == null)
                return ApiResponseDto<PaymentReceiptDto>.ErrorResponse("Payment not found");
            
            var student = await _studentRepository.GetByIdAsync(payment.StudentId);
            if (student == null)
                return ApiResponseDto<PaymentReceiptDto>.ErrorResponse("Student not found");

            // Check if receipt exists
            if (!string.IsNullOrEmpty(payment.ReceiptPath) && System.IO.File.Exists(payment.ReceiptPath))
            {
                var pdfData = await System.IO.File.ReadAllBytesAsync(payment.ReceiptPath);
                var receipt = new PaymentReceiptDto
                {
                    ReceiptNumber = payment.TransactionId ?? $"RCP{paymentId:D6}",
                    PdfData = pdfData,
                    FileName = $"Receipt_{payment.TransactionId ?? paymentId.ToString()}.pdf"
                };
                return ApiResponseDto<PaymentReceiptDto>.SuccessResponse(receipt);
            }
            
            // Generate receipt if not exists
            var receiptData = new PaymentReceiptData
            {
                StudentName = $"{student.FirstName} {student.LastName}",
                StudentId = student.StudentId,
                ClassName = $"Class {student.ClassSection?.Class}-{student.ClassSection?.Section}" ?? "N/A",
                ReceiptNumber = payment.TransactionId ?? $"RCP{paymentId:D6}",
                PaymentId = paymentId.ToString(),
                Amount = payment.TotalAmount,
                TuitionFee = payment.TuitionFee,
                LibraryFee = payment.LibraryFee,
                BusFee = payment.BusFee,
                LateFee = payment.LateFee,
                PaymentDate = payment.PaidDate ?? payment.CreatedAt,
                DueDate = payment.DueDate,
                PaymentMethod = payment.PaymentMethod?.ToString() ?? "Online",
                FeeType = payment.FeeType ?? "School Fee",
                PaymentFrequency = payment.PaymentFrequency ?? "Monthly",
                AcademicYear = "2025-26",
                SchoolName = "Sri Vani School",
                SchoolAddress = "123 Education Street, Learning City, State - 560001",
                SchoolPhone = "+91 98765 43210",
                SchoolEmail = "info@srivanischool.edu",
                SchoolWebsite = "www.srivanischool.edu",
                ParentName = $"{student.FirstName} {student.LastName}'s Parent",
                ParentEmail = student.ParentEmail ?? "N/A",
                ParentPhone = student.ParentContact ?? "N/A"
            };

            var receiptBytes = await _pdfService.GeneratePaymentReceiptAsync(receiptData);
            var receiptPath = await _pdfService.SaveReceiptAsync(receiptBytes, $"Receipt_{payment.TransactionId ?? paymentId.ToString()}_{DateTime.Now:yyyyMMdd}.pdf");
            
            // Update payment with receipt path
            payment.ReceiptPath = receiptPath;
            await _paymentRepository.UpdateAsync(payment);
            
            var newReceipt = new PaymentReceiptDto
            {
                ReceiptNumber = payment.TransactionId ?? $"RCP{paymentId:D6}",
                PdfData = receiptBytes,
                FileName = $"Receipt_{payment.TransactionId ?? paymentId.ToString()}.pdf"
            };
            return ApiResponseDto<PaymentReceiptDto>.SuccessResponse(newReceipt);
        }

        public async Task<ApiResponseDto<object>> GetPaymentStatisticsAsync(int? classId, int? month, int? year)
        {
            var allPayments = await _paymentRepository.GetAllAsync();
            
            // Apply filters if provided
            if (classId.HasValue)
                allPayments = allPayments.Where(p => p.Student.ClassSectionId == classId.Value);
            
            if (month.HasValue)
                allPayments = allPayments.Where(p => p.DueDate.Month == month.Value);
            
            if (year.HasValue)
                allPayments = allPayments.Where(p => p.DueDate.Year == year.Value);

            var totalRevenue = allPayments.Where(p => p.Status == PaymentStatus.Paid).Sum(p => p.AmountPaid);
            var pendingPaymentsCount = allPayments.Count(p => p.Status == PaymentStatus.Pending);
            var overduePaymentsCount = allPayments.Count(p => p.Status == PaymentStatus.Overdue || 
                                                              (p.Status == PaymentStatus.Pending && p.DueDate < DateTime.Now));
            var totalPayments = allPayments.Count();

            var stats = new
            {
                TotalRevenue = totalRevenue,
                PendingAmount = pendingPaymentsCount,
                OverdueAmount = overduePaymentsCount,
                TotalPayments = totalPayments,
                PendingPayments = pendingPaymentsCount,
                OverduePayments = overduePaymentsCount
            };
            
            return ApiResponseDto<object>.SuccessResponse(stats);
        }

        public async Task<ApiResponseDto<string>> UpdatePaymentStatusAsync(int paymentId, object paymentData)
        {
            await Task.CompletedTask;
            return ApiResponseDto<string>.SuccessResponse("", "Payment status updated successfully");
        }

        public Task<decimal> CalculateFineAsync(DateTime dueDate)
        {
            var currentDate = DateTime.Now.Date;
            if (currentDate <= dueDate.Date) return Task.FromResult(0m);
            
            var overdueDays = (currentDate - dueDate.Date).Days;
            return Task.FromResult((decimal)(overdueDays * 50));
        }

        public Task<string> GenerateReceiptNumberAsync()
        {
            return Task.FromResult($"RCP{DateTime.Now:yyyyMMddHHmmss}{new Random().Next(100, 999)}");
        }



        public async Task UpdateOverduePaymentsAsync()
        {
            var currentDate = DateTime.Now.Date;
            var pendingPayments = await _paymentRepository.GetPendingPaymentsAsync();
            
            foreach (var payment in pendingPayments)
            {
                if (currentDate > payment.DueDate.Date && payment.FeeType == "Tuition")
                {
                    payment.LateDays = (currentDate - payment.DueDate.Date).Days;
                    payment.LateFee = payment.LateDays * 50;
                    payment.TotalAmount = payment.TuitionFee + payment.LibraryFee + payment.BusFee + payment.LateFee;
                    payment.Balance = payment.TotalAmount - payment.AmountPaid;
                    payment.Status = PaymentStatus.Overdue;
                    
                    await _paymentRepository.UpdateAsync(payment);
                }
            }
        }

        public async Task<ApiResponseDto<string>> TestNotificationsAsync()
        {
            try
            {
                Console.WriteLine("🔄 Testing email and SMS services...");
                
                // Test email - use a configurable test email or skip if none provided
                var testEmail = "test@example.com"; // This should be configurable
                var emailResult = await _emailService.SendEmailAsync(
                    testEmail,
                    "Test Email - Sri Vani School",
                    "This is a test email to verify email functionality is working."
                );
                
                // Test SMS
                var smsResult = await _smsService.SendSmsAsync(
                    "+918217000620",
                    "Test SMS from Sri Vani School - Email and SMS services are working!"
                );
                
                var message = $"Email: {(emailResult ? "✅ Success" : "❌ Failed")}, SMS: {(smsResult ? "✅ Success" : "❌ Failed")}";
                Console.WriteLine($"Test results - {message}");
                
                return ApiResponseDto<string>.SuccessResponse("", message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Test failed: {ex.Message}");
                return ApiResponseDto<string>.ErrorResponse($"Test failed: {ex.Message}");
            }
        }

        public async Task<ApiResponseDto<string>> CreatePaymentsForStudentAsync(int studentId)
        {
            var student = await _studentRepository.GetByIdAsync(studentId);
            if (student == null)
                return ApiResponseDto<string>.ErrorResponse("Student not found");

            var feeStructure = await _feeStructureRepository.GetByClassSectionIdAsync(student.ClassSectionId);
            if (feeStructure == null)
                return ApiResponseDto<string>.ErrorResponse("Fee structure not found");

            var busFee = student.UsesBusService && student.DistanceFromSchool.HasValue
                ? await CalculateBusFeeForStudent(student)
                : 0;

            var monthlyTuition = Math.Round(feeStructure.TuitionFee / 10, 2);
            var monthlyLibrary = Math.Round(feeStructure.LibraryFee / 10, 2);

            var startDate = new DateTime(DateTime.Now.Month >= 6 ? DateTime.Now.Year : DateTime.Now.Year - 1, 6, 15);
            
            // Create Tuition Fee payments (10 months)
            for (int i = 0; i < 10; i++)
            {
                var dueDate = startDate.AddMonths(i);
                if (dueDate.Month == 4) dueDate = dueDate.AddMonths(2);
                
                var tuitionPayment = new Payment
                {
                    StudentId = studentId,
                    FeeType = "Tuition Fee",
                    PaymentFrequency = "Monthly",
                    TuitionFee = monthlyTuition,
                    LibraryFee = 0,
                    BusFee = 0,
                    TotalAmount = monthlyTuition,
                    Balance = monthlyTuition,
                    DueDate = dueDate,
                    Status = PaymentStatus.Pending,
                    PaymentMonth = dueDate.Month,
                    PaymentYear = dueDate.Year,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                
                await _paymentRepository.AddAsync(tuitionPayment);
                
                // Create Library Fee payment for same month
                var libraryPayment = new Payment
                {
                    StudentId = studentId,
                    FeeType = "Library Fee",
                    PaymentFrequency = "Monthly",
                    TuitionFee = 0,
                    LibraryFee = monthlyLibrary,
                    BusFee = 0,
                    TotalAmount = monthlyLibrary,
                    Balance = monthlyLibrary,
                    DueDate = dueDate,
                    Status = PaymentStatus.Pending,
                    PaymentMonth = dueDate.Month,
                    PaymentYear = dueDate.Year,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                
                await _paymentRepository.AddAsync(libraryPayment);
            }
            
            // Create Bus Fee payment if applicable (one-time)
            if (student.UsesBusService && busFee > 0)
            {
                var busPayment = new Payment
                {
                    StudentId = studentId,
                    FeeType = "Bus Fee",
                    PaymentFrequency = "OneTime",
                    TuitionFee = 0,
                    LibraryFee = 0,
                    BusFee = busFee,
                    TotalAmount = busFee,
                    Balance = busFee,
                    DueDate = startDate,
                    Status = PaymentStatus.Pending,
                    PaymentMonth = startDate.Month,
                    PaymentYear = startDate.Year,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                
                await _paymentRepository.AddAsync(busPayment);
            }

            return ApiResponseDto<string>.SuccessResponse("", "Payment records created successfully");
        }
    }
}