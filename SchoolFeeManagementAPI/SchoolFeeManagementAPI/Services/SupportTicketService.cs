using AutoMapper;
using SchoolFeeManagementAPI.DTOs.Support;
using SchoolFeeManagementAPI.DTOs.Common;
using SchoolFeeManagementAPI.Interfaces.Repositories;
using SchoolFeeManagementAPI.Interfaces.Services;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Services
{
    public class SupportTicketService : ISupportTicketService
    {
        private readonly ISupportTicketRepository _supportTicketRepository;
        private readonly IUserRepository _userRepository;
        private readonly INotificationService _notificationService;
        private readonly IMapper _mapper;

        public SupportTicketService(ISupportTicketRepository supportTicketRepository,
                                  IUserRepository userRepository, INotificationService notificationService,
                                  IMapper mapper)
        {
            _supportTicketRepository = supportTicketRepository;
            _userRepository = userRepository;
            _notificationService = notificationService;
            _mapper = mapper;
        }

        public async Task<ApiResponseDto<string>> CreateTicketAsync(CreateSupportTicketDto request, int userId)
        {
            var ticket = _mapper.Map<SupportTicket>(request);
            ticket.CreatedByUserId = userId;
            
            if (request.StudentId == 0)
                ticket.StudentId = null;

            await _supportTicketRepository.AddAsync(ticket);

            if (request.StudentId.HasValue)
            {
                // Logic to assign to appropriate staff member based on class section

            }

            // Send notification to admins about new ticket
            var admins = await _userRepository.GetByRoleAsync(UserRole.Admin);
            foreach (var admin in admins)
            {
                await _notificationService.CreateNotificationAsync(new CreateNotificationDto
                {
                    Subject = "New Support Ticket Created",
                    Message = $"New support ticket #{ticket.Id}: {ticket.Subject} has been created by user.",
                    Type = NotificationType.TicketUpdate,
                    RecipientUserId = admin.Id,
                    StudentId = ticket.StudentId,
                    SendEmail = true
                });
            }

            return ApiResponseDto<string>.SuccessResponse("", "Support ticket created successfully");
        }

        public async Task<ApiResponseDto<string>> UpdateTicketAsync(UpdateSupportTicketDto request, int userId)
        {
            var ticket = await _supportTicketRepository.GetByIdAsync(request.TicketId);
            if (ticket == null)
                return ApiResponseDto<string>.ErrorResponse("Ticket not found");

            if (request.Status.HasValue)
                ticket.Status = request.Status.Value;

            if (request.Priority.HasValue)
                ticket.Priority = request.Priority.Value;

            if (request.AssignedToUserId.HasValue && request.AssignedToUserId.Value > 0)
                ticket.AssignedToUserId = request.AssignedToUserId.Value;
            else if (request.AssignedToUserId == 0)
                ticket.AssignedToUserId = null;

            if (!string.IsNullOrEmpty(request.Resolution))
            {
                ticket.Resolution = request.Resolution;
                if (ticket.Status == TicketStatus.Resolved)
                    ticket.ResolvedAt = DateTime.Now;
            }

            ticket.UpdatedAt = DateTime.Now;
            await _supportTicketRepository.UpdateAsync(ticket);

            // Send specific notification for resolved tickets
            if (ticket.Status == TicketStatus.Resolved)
            {
                await _notificationService.CreateNotificationAsync(new CreateNotificationDto
                {
                    Subject = "Support Ticket Resolved",
                    Message = $"Great news! Your support ticket #{ticket.Id} '{ticket.Subject}' has been resolved. Resolution: {ticket.Resolution}",
                    Type = NotificationType.TicketUpdate,
                    RecipientUserId = ticket.CreatedByUserId,
                    StudentId = ticket.StudentId,
                    SendEmail = true,
                    SendSms = false
                });
            }
            else
            {
                // Send general update notification for other status changes
                await _notificationService.CreateNotificationAsync(new CreateNotificationDto
                {
                    Subject = "Support Ticket Update",
                    Message = $"Your support ticket #{ticket.Id} has been updated. Status: {ticket.Status}. {(!string.IsNullOrEmpty(request.Resolution) ? "Resolution: " + request.Resolution : "")}",
                    Type = NotificationType.TicketUpdate,
                    RecipientUserId = ticket.CreatedByUserId,
                    StudentId = ticket.StudentId,
                    SendEmail = true
                });
            }

            // Send notification to assigned staff if different from creator
            if (ticket.AssignedToUserId.HasValue && ticket.AssignedToUserId != ticket.CreatedByUserId)
            {
                var staffMessage = ticket.Status == TicketStatus.Resolved 
                    ? $"Support ticket #{ticket.Id} assigned to you has been resolved."
                    : $"Support ticket #{ticket.Id} assigned to you has been updated. Status: {ticket.Status}";
                    
                await _notificationService.CreateNotificationAsync(new CreateNotificationDto
                {
                    Subject = "Assigned Ticket Update",
                    Message = staffMessage,
                    Type = NotificationType.TicketUpdate,
                    RecipientUserId = ticket.AssignedToUserId.Value,
                    StudentId = ticket.StudentId,
                    SendEmail = true
                });
            }

            return ApiResponseDto<string>.SuccessResponse("", "Ticket updated successfully");
        }

        public async Task<ApiResponseDto<IEnumerable<SupportTicketDto>>> GetTicketsAsync()
        {
            var tickets = await _supportTicketRepository.GetAllAsync();
            var ticketDtos = _mapper.Map<List<SupportTicketDto>>(tickets);
            return ApiResponseDto<IEnumerable<SupportTicketDto>>.SuccessResponse(ticketDtos);
        }

        public async Task<ApiResponseDto<IEnumerable<SupportTicketDto>>> GetTicketsByUserAsync(int userId)
        {
            var tickets = await _supportTicketRepository.GetByCreatedUserIdAsync(userId);
            var ticketDtos = _mapper.Map<List<SupportTicketDto>>(tickets);
            return ApiResponseDto<IEnumerable<SupportTicketDto>>.SuccessResponse(ticketDtos);
        }

        public async Task<ApiResponseDto<IEnumerable<SupportTicketDto>>> GetAssignedTicketsAsync(int staffUserId)
        {
            var tickets = await _supportTicketRepository.GetByAssignedUserIdAsync(staffUserId);
            var ticketDtos = _mapper.Map<List<SupportTicketDto>>(tickets);
            return ApiResponseDto<IEnumerable<SupportTicketDto>>.SuccessResponse(ticketDtos);
        }

        public async Task<ApiResponseDto<SupportTicketDto>> GetTicketByIdAsync(int ticketId)
        {
            var ticket = await _supportTicketRepository.GetByIdAsync(ticketId);
            if (ticket == null)
                return ApiResponseDto<SupportTicketDto>.ErrorResponse("Ticket not found");

            var ticketDto = _mapper.Map<SupportTicketDto>(ticket);
            return ApiResponseDto<SupportTicketDto>.SuccessResponse(ticketDto);
        }

        public async Task<ApiResponseDto<IEnumerable<SupportTicketDto>>> GetOpenTicketsAsync()
        {
            var openTickets = await _supportTicketRepository.GetOpenTicketsAsync();
            var ticketDtos = _mapper.Map<List<SupportTicketDto>>(openTickets);
            return ApiResponseDto<IEnumerable<SupportTicketDto>>.SuccessResponse(ticketDtos);
        }

        public async Task<ApiResponseDto<string>> NotifyTicketResolutionAsync(int ticketId)
        {
            var ticket = await _supportTicketRepository.GetByIdAsync(ticketId);
            if (ticket == null)
                return ApiResponseDto<string>.ErrorResponse("Ticket not found");

            if (ticket.Status != TicketStatus.Resolved)
                return ApiResponseDto<string>.ErrorResponse("Ticket is not resolved");

            // Send resolution notification
            await _notificationService.CreateNotificationAsync(new CreateNotificationDto
            {
                Subject = "Support Ticket Resolved - Action Required",
                Message = $"Your support ticket #{ticket.Id} '{ticket.Subject}' has been resolved. Please review the resolution: {ticket.Resolution}. If you're satisfied, no further action is needed.",
                Type = NotificationType.TicketUpdate,
                RecipientUserId = ticket.CreatedByUserId,
                StudentId = ticket.StudentId,
                SendEmail = true,
                SendSms = true
            });

            return ApiResponseDto<string>.SuccessResponse("", "Resolution notification sent successfully");
        }
    }
}